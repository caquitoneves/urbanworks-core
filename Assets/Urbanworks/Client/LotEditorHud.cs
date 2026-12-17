using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private enum LotOperation { None, Row, Split, Merge, Paint }
        private LotOperation lotOperation;
        private Point? lotOperationStart;
        private readonly List<long> lotMergeSelection=new List<long>();
        private LotType activeLotType=LotType.SingleFamily;
        private LotUse lotCatalogFilter;
        private bool lotCatalogOpen,lotDefinitionOpen;
        private bool lotShowBuilding;
        private VisualElement lotTools,lotCatalog,lotTypeCards,lotDefinitionPanel,lotRowFields;
        private Label lotOperationHint,lotDefinitionSummary;
        private FloatField lotRowFrontage,lotRowDepth;
        private IntegerField lotRowCount;
        private float lotMaxHeight,lotMaxCoverage;
        private LotParking lotParking;
        private long lotDefinitionRevision;
        private LotChange lotDefinitionProposal;

        private void BuildLotEditorHud()
        {
            foreach(var id in new[]{"lot-tools","lot-catalog","lot-definition"})hud.Q(id)?.RemoveFromHierarchy();
            lotTools=LotGlass("lot-tools");
            lotTools.style.bottom=73;
            lotTools.style.alignSelf=Align.Center;
            var bar=new VisualElement();
            bar.AddToClassList("row");
            lotTools.Add(bar);

            LotGlyph(bar,"plus","+",()=>{lotCatalogOpen=!lotCatalogOpen;RebuildLotCards();},()=>lotCatalogOpen,
                hint:"Lot catalog");
            AddShortcut(LotType.SingleFamily);
            AddShortcut(LotType.LocalRetail);
            AddShortcut(LotType.LightIndustry);
            LotGlyph(bar,null,"Draw lot",()=>StartLotDrawing(false),()=>drawingLot && !lotRectangle,
                ()=>!LotBusy,"Draw lot · Esc to cancel");
            LotGlyph(bar,null,"Rectangle",()=>StartLotDrawing(true),()=>drawingLot && lotRectangle,
                ()=>!LotBusy,"Rectangle · Esc to cancel");
            LotGlyph(bar,null,"Row along road",()=>SetLotOperation(LotOperation.Row),()=>lotOperation==LotOperation.Row);
            LotGlyph(bar,null,"Split",()=>SetLotOperation(LotOperation.Split),()=>lotOperation==LotOperation.Split,()=>selectedLot!=0);
            LotGlyph(bar,null,"Merge",()=>{
                if(lotOperation==LotOperation.Merge && lotMergeSelection.Count>=2)
                    SetLotProposal(book.PreviewLotMerge(lotMergeSelection,out lotDiagnostic));
                else SetLotOperation(LotOperation.Merge);
            },()=>lotOperation==LotOperation.Merge);
            LotGlyph(bar,"remove","Delete",()=>{
                var id=selectedLot;
                ClearLotDraft();
                SetLotProposal(book.DeleteLot(id,out lotDiagnostic));
            },available:()=>selectedLot!=0 && !LotBusy);
            LotGlyph(bar,"snap","Snap to road edge",()=>magnet=!magnet,()=>magnet);
            LotGlyph(bar,null,"Show setbacks",()=>showLotSetbacks=!showLotSetbacks,()=>showLotSetbacks);
            LotGlyph(bar,"curve","Follow road",()=>followLotRoad=!followLotRoad,()=>followLotRoad);
            LotGlyph(bar,null,"Paint",()=>SetLotOperation(LotOperation.Paint),()=>lotOperation==LotOperation.Paint);
            LotGlyph(bar,"operations","Define lot",OpenLotDefinition,available:()=>selectedLot!=0 && !LotBusy);
            lotOperationHint=Text(lotTools,"");
            lotRowFields=new VisualElement();
            lotRowFields.AddToClassList("row");
            lotTools.Add(lotRowFields);
            lotRowFrontage=new FloatField("Frontage (m)"){value=12};
            lotRowDepth=new FloatField("Depth (m)"){value=24};
            lotRowCount=new IntegerField("Lots"){value=3};
            foreach(var field in new VisualElement[]{lotRowFrontage,lotRowDepth,lotRowCount})
            {field.style.width=145;lotRowFields.Add(field);}

            lotCatalog=LotGlass("lot-catalog");
            lotCatalog.style.bottom=143;
            lotCatalog.style.alignSelf=Align.Center;
            lotCatalog.style.maxWidth=Length.Percent(96);
            var tabs=new VisualElement();
            tabs.AddToClassList("row");
            lotCatalog.Add(tabs);
            AddTab("All",LotUse.Unassigned);
            AddTab("Residential",LotUse.Residential);
            AddTab("Commercial",LotUse.Commercial);
            AddTab("Industrial",LotUse.Industrial);
            AddTab("Civic & green",LotUse.Civic);
            lotTypeCards=new VisualElement();
            lotTypeCards.AddToClassList("row");
            lotTypeCards.style.flexWrap=Wrap.Wrap;
            lotCatalog.Add(lotTypeCards);
            RebuildLotCards();

            lotDefinitionPanel=LotGlass("lot-definition");
            lotDefinitionPanel.style.right=18;
            lotDefinitionPanel.style.top=82;
            lotDefinitionPanel.style.width=340;
            Visible(lotDefinitionPanel,false);

            void AddShortcut(LotType type)
            {
                var button=Command(bar,null,"",()=>{activeLotType=type;RebuildLotCards();},()=>activeLotType==type);
                button.tooltip=LotTypeTitle(type);
                button.AddToClassList("shortcut");
                button.RegisterCallback<PointerEnterEvent>(_=>ShowPopup(button,LotTypeTitle(type)));
                button.Add(LotThumbnail(type,26));
            }
            void AddTab(string label,LotUse use) =>
                Command(tabs,null,label,()=>{lotCatalogFilter=use;RebuildLotCards();},()=>lotCatalogFilter==use);
        }


        private void StartLotDrawing(bool rectangle)
        {
            ClearLotDraft();
            selectedLot=0;
            drawingLot=true;
            lotRectangle=rectangle;
        }

        private void LotGlyph(VisualElement bar,string icon,string title,Action run,Func<bool> active=null,
            Func<bool> available=null,string hint=null)
        {
            var button=Command(bar,icon,hint??title,run,active,available);
            button.name=title;
            if(available!=null)
                refresh.Add(()=>button.style.opacity=available() || (active?.Invoke()??false) ? 1f : .35f);
            if(icon!=null)return;
            button.Q<Label>().RemoveFromHierarchy();
            var glyph=new VisualElement{pickingMode=PickingMode.Ignore};
            glyph.AddToClassList("glyph");
            glyph.generateVisualContent+=context=>PaintLotGlyph(context.painter2D,title,
                (active?.Invoke()??false)?new Color32(34,211,238,255):new Color(1,1,1,.8f));
            if(active!=null)refresh.Add(glyph.MarkDirtyRepaint);
            button.Add(glyph);
            button.RegisterCallback<PointerEnterEvent>(_=>ShowPopup(button,hint??title));
        }

        private static void PaintLotGlyph(Painter2D ink,string title,Color color)
        {
            ink.strokeColor=color;
            ink.lineWidth=1.55f;
            switch(title)
            {
                case "Draw lot":
                    Trace(4,19,5,14,16,3,20,7,9,18,4,19);
                    Trace(14,5,18,9);
                    break;
                case "Rectangle":
                    Trace(4,5,20,5,20,19,4,19,4,5);
                    break;
                case "Show setbacks":
                    Trace(9,4,4,4,4,9); Trace(15,4,20,4,20,9);
                    Trace(20,15,20,20,15,20); Trace(9,20,4,20,4,15);
                    break;
                case "Paint":
                    Trace(7,4,18,4,18,12,7,12,7,4); Trace(7,8,18,8);
                    Trace(10,12,10,19,12,21,15,21,16,19,16,12);
                    break;
                case "Split":
                    Trace(8,15,19,4); Trace(16,15,5,4);
                    Loop(6,18); Loop(18,18);
                    break;
                case "Merge":
                    Trace(3,7,9,7,9,17,3,17,3,7); Trace(15,7,21,7,21,17,15,17,15,7);
                    Trace(8,12,13,12,11,10); Trace(13,12,11,14);
                    break;
                case "Row along road":
                    Trace(3,18,21,18); Trace(4,15,4,9,8,9,8,15);
                    Trace(10,15,10,9,14,9,14,15); Trace(17,14,17,4,20,7);
                    Trace(17,4,14,7);
                    break;
            }
            void Loop(float x,float y)
            {
                ink.BeginPath();
                ink.Arc(new Vector2(x,y),2.6f,Angle.Degrees(0),Angle.Degrees(360));
                ink.Stroke();
            }
            void Trace(params float[] points)
            {
                ink.BeginPath();
                ink.MoveTo(new Vector2(points[0],points[1]));
                for(int i=2;i<points.Length;i+=2)ink.LineTo(new Vector2(points[i],points[i+1]));
                ink.Stroke();
            }
        }

        private VisualElement LotGlass(string name)
        {
            var panel=new VisualElement{name=name};
            panel.AddToClassList("glass");
            panel.style.position=UnityEngine.UIElements.Position.Absolute;
            panel.style.paddingTop=panel.style.paddingBottom=8;
            panel.style.paddingLeft=panel.style.paddingRight=9;
            hud.Add(panel);
            return panel;
        }

        private void SyncLotEditorHud()
        {
            if(lotTools==null)return;
            Visible(lotTools,lotMode && !frozen);
            Visible(lotCatalog,lotMode && lotCatalogOpen && !frozen);
            Visible(lotDefinitionPanel,lotMode && lotDefinitionOpen && !frozen);
            float shift=0;
            if(lotDefinitionOpen)
            {
                var bar=lotTools.layout;
                var panel=lotDefinitionPanel.layout;
                const float gap=12;
                if(panel.yMax+gap>bar.yMin && bar.yMax>panel.yMin &&
                    bar.xMax+gap>panel.xMin && bar.xMin>gap)
                    shift=Mathf.Min(bar.xMax+gap-panel.xMin,bar.xMin-gap);
            }
            lotTools.style.translate=new Translate(-shift,0);
            Visible(lotRowFields,lotOperation==LotOperation.Row && !reviewingLot);
            string hint=reviewingLot?"":lotOperation switch
            {
                LotOperation.Row => "Click the sidewalk where the row should start.",
                LotOperation.Split => "Drag a cut across the selected lot.",
                LotOperation.Merge => "Select adjoining lots, then click Merge again.",
                LotOperation.Paint => "Click a lot or drag a rectangle. Review before applying.",
                _ => ""
            };
            lotOperationHint.text=hint;
            Visible(lotOperationHint,hint.Length!=0);
        }

        private void RebuildLotCards()
        {
            if(lotTypeCards==null)return;
            lotTypeCards.Clear();
            for(var id=LotType.SingleFamily;id<=LotType.Park;id++)
            {
                var type=id;
                var use=LotDefinition.UseOf(type);
                bool shown=lotCatalogFilter==LotUse.Unassigned || lotCatalogFilter==use ||
                    lotCatalogFilter==LotUse.Civic && use==LotUse.Green ||
                    lotCatalogFilter==LotUse.Commercial && use==LotUse.MixedUse;
                if(!shown)continue;
                var card=new Button(()=>{activeLotType=type;RebuildLotCards();});
                card.style.width=94;
                card.style.height=84;
                card.style.alignItems=Align.Center;
                card.style.justifyContent=Justify.Center;
                card.AddToClassList("glass");
                if(activeLotType==type)
                {
                    Color border=new Color32(34,211,238,255);
                    card.style.borderLeftColor=card.style.borderRightColor=card.style.borderTopColor=card.style.borderBottomColor=border;
                    card.style.borderLeftWidth=card.style.borderRightWidth=card.style.borderTopWidth=card.style.borderBottomWidth=1;
                }
                card.Add(LotThumbnail(type,48));
                Text(card,LotTypeTitle(type));
                lotTypeCards.Add(card);
            }
        }

        private static string LotTypeTitle(LotType type) => type switch
        {
            LotType.SingleFamily=>"Single-family", LotType.Duplex=>"Duplex", LotType.Multifamily=>"Multifamily",
            LotType.MixedUse=>"Mixed use", LotType.LocalRetail=>"Local retail", LotType.GeneralRetail=>"General retail",
            LotType.LightIndustry=>"Light industry", LotType.Civic=>"Civic", LotType.Park=>"Park", _=>"Unassigned"
        };

        private static Color LotTypeColor(LotType type) => LotDefinition.UseOf(type) switch
        {
            LotUse.Residential=>new Color32(255,193,50,255),LotUse.MixedUse=>new Color32(255,131,75,255),
            LotUse.Commercial=>new Color32(242,77,82,255),LotUse.Industrial=>new Color32(166,120,251,255),
            LotUse.Civic=>new Color32(83,172,237,255),LotUse.Green=>new Color32(74,174,83,255),_=>Color.gray
        };

        private static VisualElement LotThumbnail(LotType type,int size)
        {
            var image=new VisualElement{pickingMode=PickingMode.Ignore};
            image.style.width=size;
            image.style.height=size*.75f;
            image.generateVisualContent+=context=>{
                var painter=context.painter2D;
                var color=LotTypeColor(type);
                float x=size*.50f,y=size*.50f;
                Block(x,y,size*.45f,size*.20f,size*.09f,color*.72f);
                if(type==LotType.Park)
                {
                    Block(x-size*.12f,y-size*.13f,size*.12f,size*.08f,size*.11f,color);
                    Block(x+size*.12f,y-size*.09f,size*.12f,size*.08f,size*.16f,color);
                }
                else
                {
                    float rise=type==LotType.Multifamily || type==LotType.MixedUse?.30f:
                        type==LotType.LightIndustry || type==LotType.GeneralRetail?.13f:.20f;
                    Block(x,y-size*.11f,size*(type==LotType.LightIndustry?.34f:.25f),size*.13f,size*rise,color);
                }
                void Block(float cx,float cy,float w,float d,float h,Color tone)
                {
                    var top=new Vector2(cx,cy-d-h);
                    var left=new Vector2(cx-w,cy-h);
                    var right=new Vector2(cx+w,cy-h);
                    var front=new Vector2(cx,cy+d-h);
                    var down=new Vector2(0,h);
                    Face(left,front,front+down,left+down,tone*.72f);
                    Face(front,right,right+down,front+down,tone*.53f);
                    Face(top,right,front,left,tone);
                }
                void Face(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint)
                {
                    tint.a=1;
                    painter.fillColor=tint;
                    painter.BeginPath();
                    painter.MoveTo(a);painter.LineTo(b);painter.LineTo(c);painter.LineTo(d);
                    painter.ClosePath();
                    painter.Fill();
                }
            };
            return image;
        }

        private void OpenLotDefinition()
        {
            if(!book.Lots.TryGet(selectedLot,out var lot))return;
            lotDefinitionOpen=true;
            lotShowBuilding=false;
            lotDefinitionProposal=null;
            lotDiagnostic=default;
            lotCatalogOpen=false;
            lotDefinitionRevision=book.Revision;
            var state=lot.Definition;
            if(state.Type!=LotType.Unassigned)activeLotType=state.Type;
            lotMaxHeight=state.Type==LotType.Unassigned?12:(float)state.MaxHeight;
            lotMaxCoverage=state.Type==LotType.Unassigned?40:(float)(state.MaxCoverage*100);
            lotParking=state.Type==LotType.Unassigned?LotParking.Side:state.Parking;
            BuildDefinitionPanel(lot);
        }

        private void BuildDefinitionPanel(Lot lot)
        {
            lotDefinitionPanel.Clear();
            var accent=new Color(.13f,.83f,.93f);
            var state=lot.Definition;
            var result=book.Lots.Assessment(lot.Id);
            bool locked=state.IsLocked;
            var titleRow=new VisualElement();
            titleRow.AddToClassList("row");
            lotDefinitionPanel.Add(titleRow);
            var swatch=new VisualElement();
            swatch.style.width=14;
            swatch.style.height=14;
            swatch.style.marginRight=8;
            swatch.style.backgroundColor=LotTypeColor(activeLotType);
            titleRow.Add(swatch);
            var header=Text(titleRow,"Define lot");
            header.style.fontSize=18;
            header.style.unityFontStyleAndWeight=FontStyle.Bold;
            if(locked)
            {
                var padlock=new VisualElement{name="lot-parameters-lock",pickingMode=PickingMode.Ignore};
                padlock.style.width=14;
                padlock.style.height=14;
                padlock.style.marginLeft=8;
                padlock.style.alignSelf=Align.Center;
                padlock.generateVisualContent+=context=>{
                    var ink=context.painter2D;
                    ink.strokeColor=accent;
                    ink.lineWidth=1.3f;
                    ink.BeginPath();
                    ink.MoveTo(new Vector2(4,7));
                    ink.LineTo(new Vector2(4,5));
                    ink.BezierCurveTo(new Vector2(4,1),new Vector2(10,1),new Vector2(10,5));
                    ink.LineTo(new Vector2(10,7));
                    ink.Stroke();
                    ink.BeginPath();
                    ink.MoveTo(new Vector2(2.5f,7));
                    ink.LineTo(new Vector2(11.5f,7));
                    ink.LineTo(new Vector2(11.5f,12));
                    ink.LineTo(new Vector2(2.5f,12));
                    ink.ClosePath();
                    ink.Stroke();
                };
                titleRow.Add(padlock);
            }
            var status=Text(titleRow,locked?"Parameters locked":"Pre-construction · parameters pending");
            status.style.color=accent;
            status.style.marginLeft=12;
            status.style.whiteSpace=WhiteSpace.Normal;
            status.style.flexShrink=1;
            Text(lotDefinitionPanel,locked?"Confirmed construction parameters":"Before construction · initial parameters");
            Section("Lot");
            DefinitionRow("Type",LotTypeTitle(activeLotType));
            DefinitionRow("Shape","Polygon ("+lot.Boundary.Count+" vertices)");
            DefinitionRow("Area",LotNumber(lot.Boundary.Area,"#,0")+" m²");
            DefinitionRow("Frontage",LotMeters(result.ConfirmedFrontageLength));
            DefinitionRow("Setbacks F · L · T",LotNumber(result.Setbacks.For(LotEdgeKind.Front),"0.0")+" · "+
                LotNumber(result.Setbacks.For(LotEdgeKind.Side),"0.0")+" · "+
                LotNumber(result.Setbacks.For(LotEdgeKind.Back),"0.0")+" m");
            lotDefinitionSummary=Text(lotDefinitionPanel,result.State==LotAssessmentState.Valid?"Valid frontage":
                result.State==LotAssessmentState.ValidWithLostFrontages?"Partial frontage loss":
                result.State==LotAssessmentState.Inconclusive?"Inconclusive support":"No valid frontage");
            lotDefinitionSummary.style.color=result.State==LotAssessmentState.Valid?accent:new Color(1,.72f,.30f);
            lotDefinitionSummary.style.whiteSpace=WhiteSpace.Normal;
            Section("Construction");
            AddSlider("Max height",1,120,lotMaxHeight," m",value=>lotMaxHeight=value);
            AddSlider("Max coverage",0,100,lotMaxCoverage,"%",value=>lotMaxCoverage=value);
            Text(lotDefinitionPanel,"Parking");
            var chips=new VisualElement();
            chips.AddToClassList("row");
            lotDefinitionPanel.Add(chips);
            foreach(LotParking key in Enum.GetValues(typeof(LotParking)))
                Command(chips,null,key.ToString(),()=>lotParking=key,()=>lotParking==key,()=>!locked);
            var actionsRow=new VisualElement();
            actionsRow.AddToClassList("row");
            if(!locked)
            {
                var note=Text(lotDefinitionPanel,"After confirming, parameters are locked.");
                note.style.fontSize=11;
                lotDefinitionPanel.Add(actionsRow);
                var feedback=Text(lotDefinitionPanel,"");
                feedback.style.whiteSpace=WhiteSpace.Normal;
                feedback.style.color=new Color(1,.72f,.30f);
                VisualElement recalculate=null;
                VisualElement confirm=null;
                confirm=Command(actionsRow,null,"Confirm parameters",()=>ReviewParameters(false),()=>true,
                    ()=>lotDiagnostic.Refusal!=LotRefusal.StaleProposal);
                confirm.style.backgroundColor=accent;
                confirm.Q<Label>().style.color=new Color(.06f,.12f,.15f);
                recalculate=Command(actionsRow,null,"Recalculate preview",()=>ReviewParameters(true));
                recalculate.name="lot-definition-recalculate";
                Visible(recalculate,false);

                void ReviewParameters(bool refreshRevision)
                {
                    if(refreshRevision)lotDefinitionRevision=book.Revision;
                    if(!LotDefinition.TryCreate(activeLotType,LotLifecycle.BuiltLocked,lotMaxHeight,
                        lotMaxCoverage/100.0,lotParking,out var value))
                        lotDiagnostic=new LotDiagnostic(LotRefusal.InvalidDefinition,lot.Id);
                    else
                    {
                        var change=!refreshRevision && lotDefinitionProposal!=null &&
                            lotDefinitionProposal.Added[0].Definition.Equals(value)?
                            lotDefinitionProposal:book.DefineLot(lot.Id,value,lotDefinitionRevision,out lotDiagnostic);
                        if(change!=null)
                        {
                            lotDefinitionProposal=change;
                            lotDiagnostic=default;
                            if(!refreshRevision)
                            {
                                if(book.Commit(change))
                                {
                                    ClearLotDraft();
                                    return;
                                }
                                lotDiagnostic=new LotDiagnostic(LotRefusal.StaleProposal,lot.Id);
                            }
                        }
                        else lotDefinitionProposal=null;
                    }
                    feedback.text=lotDiagnostic.Refusal==LotRefusal.None?
                        "Preview recalculated. Review before confirming.":DescribeLotRefusal();
                    bool outdated=lotDiagnostic.Refusal==LotRefusal.StaleProposal;
                    Visible(confirm,!outdated);
                    Visible(recalculate,outdated);
                }
            }
            else
            {
                var show=new Toggle("Show building"){name="Show building"};
                show.RegisterValueChangedCallback(e=>lotShowBuilding=e.newValue);
                lotDefinitionPanel.Add(show);
                lotDefinitionPanel.Add(actionsRow);
            }
            Command(actionsRow,null,locked?"Close":"Cancel",()=>{
                lotShowBuilding=false;
                lotDefinitionOpen=false;
                lotDefinitionProposal=null;
                lotDiagnostic=default;
            });

            void Section(string text)
            {
                var heading=Text(lotDefinitionPanel,text);
                heading.style.marginTop=8;
                heading.style.color=accent;
                heading.style.unityFontStyleAndWeight=FontStyle.Bold;
            }

            Label DefinitionRow(string label,string value)
            {
                var row=new VisualElement();
                row.AddToClassList("row");
                row.style.justifyContent=Justify.SpaceBetween;
                row.style.borderBottomWidth=1;
                row.style.borderBottomColor=new Color(1,1,1,.12f);
                row.style.minHeight=22;
                lotDefinitionPanel.Add(row);
                Text(row,label);
                return Text(row,value);
            }

            void AddSlider(string label,float min,float max,float initial,string suffix,Action<float> change)
            {
                var value=DefinitionRow(label,LotNumber(initial,"#,0.#")+suffix);
                var slider=new Slider(min,max){value=initial};
                var tracker=slider.Q("unity-tracker");
                if(tracker!=null)tracker.style.backgroundColor=new Color(1,1,1,.24f);
                var dragger=slider.Q("unity-dragger");
                if(dragger!=null)dragger.style.backgroundColor=accent;
                slider.RegisterValueChangedCallback(e=>{
                    change(e.newValue);
                    value.text=LotNumber(e.newValue,"#,0.#")+suffix;
                });
                slider.SetEnabled(!locked);
                lotDefinitionPanel.Add(slider);
            }
        }

        private void SetLotOperation(LotOperation operation)
        {
            ClearLotDraft();
            lotCatalogOpen=false;
            lotOperation=operation;
            if(operation==LotOperation.Merge && selectedLot!=0)lotMergeSelection.Add(selectedLot);
        }

        private void SetLotProposal(LotChange change)
        {
            lotProposal=change;
            reviewingLot=true;
        }

        private void LotOperationInput(WorldEvent ev,Vector2 pixel,bool blocked)
        {
            if(ev.button!=0 || cameraButton>=0)return;
            if(ev.type==EventType.MouseDown && !blocked)
            {
                lotOperationStart=Project(pixel);
                return;
            }
            if(ev.type!=EventType.MouseUp || !lotOperationStart.HasValue)return;
            var start=lotOperationStart.Value;
            lotOperationStart=null;
            if(blocked)return;
            var end=Project(pixel);
            var target=book.PickLot(end)?.Id ?? 0;
            switch(lotOperation)
            {
                case LotOperation.Row:
                    var edge=LotPointer(pixel,out long road,out _);
                    SetLotProposal(book.PreviewLotRow(road,edge,lotRowFrontage.value,lotRowDepth.value,lotRowCount.value,out lotDiagnostic));
                    break;
                case LotOperation.Split:
                    SetLotProposal(book.PreviewLotCut(selectedLot,start,end,out lotDiagnostic));
                    break;
                case LotOperation.Merge:
                    if(target!=0 && !lotMergeSelection.Remove(target))lotMergeSelection.Add(target);
                    lotOperationHint.text="Lots selected: "+lotMergeSelection.Count;
                    break;
                case LotOperation.Paint:
                    LotPolygon mask=null;
                    if((start-end).Length>.10 && !LotPolygon.TryCreate(LotRectangle(start,end),out mask,out var fault,out _))
                    {
                        lotDiagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,fault:fault);
                        SetLotProposal(null);
                        break;
                    }
                    if(LotDefinition.TryCreate(activeLotType,LotLifecycle.PreConstruction,12,.40,LotParking.Side,out var definition))
                        SetLotProposal(book.PreviewPaintLots(definition,mask,target,out lotDiagnostic));
                    break;
            }
        }
    }
}
