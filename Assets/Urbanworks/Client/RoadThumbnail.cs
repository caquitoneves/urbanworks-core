using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private readonly string[] families={"","Local","Collector","Arterial","Highway"};
        private int family,lastProfile=-1;
        private VisualElement[] cards,quick;
        private Label catalogError;

        private string CardName(Profile p)=>p.id switch
        {
            "alley"=>L("Alley","Beco"),
            "suburban-street"=>L("Suburban","Suburbana"),
            "local-mao-dupla"=>"Local",
            "tree-lined-local"=>L("Tree-lined","Arborizada"),
            "shared-street"=>L("Shared","Partilhada"),
            "bike-collector"=>L("Cycleway","Ciclovia"),
            "main-street"=>L("Main St.","Comercial"),
            "one-way-collector"=>L("One-way","Mão única"),
            "four-lane-arterial"=>L("4 lanes","4 faixas"),
            "five-lane-stroad"=>L("5 lanes","5 faixas"),
            "avenida-canteiro"=>L("Divided","Canteiro"),
            "transit-avenue"=>L("Transit","Corredor"),
            "grand-boulevard"=>L("Boulevard","Bulevar"),
            "one-way-arterial"=>L("One-way art.","Arterial 1→"),
            "urban-expressway"=>L("Express","Expressa"),
            "two-lane-highway"=>L("Highway","Rodovia"),
            "interstate-freeway"=>L("Interstate","Interestadual"),
            _=>NameOf(p)
        };

        private string ProfileInfo(Profile p)
        {
            var counts=new Dictionary<string,int>();
            int forward=0,backward=0;
            foreach(var b in p.elements)
            {
                counts.TryGetValue(b.kind,out int n);counts[b.kind]=n+1;
                if(b.kind=="TravelLane"){if(b.direction=="Backward")backward++;else forward++;}
            }
            string info=NameOf(p)+"   ·   "+Meters(p.width)+"\n"+L("Travel lanes","Faixas")+
                "   "+forward+" →   "+backward+" ←";
            foreach(var item in counts)if(item.Key!="TravelLane")info+="\n"+item.Value+" × "+BandName(item.Key);
            info+="\n"+L("Lot access","Acesso a lotes")+"   "+(!p.lotAccess?L("Restricted","Restrito"):
                L("Not specified","Não especificado"));
            if(ringTool)
            {
                if(Roundabout.TryFromProfile(p.id,p.elements,ringSpec.Radius,out var r,out var reason))
                    info+="\n"+L("Ring","Anel")+"   "+r.Lanes+" × "+Meters(r.LaneWidth);
                else info+="\n"+LocalMessage(reason);
            }
            return info;
        }

        private void ChooseForTool(int index)
        {
            if(ringTool && !Roundabout.TryFromProfile(profiles[index].id,profiles[index].elements,ringSpec.Radius,out _,out var reason))
            {catalogOpen=true;catalogError.text=LocalMessage(reason);return;}
            Choose(index);
            catalogError.text="";
            if(ringTool)ApplyRingProfile(index);
            else if(!drawing && selected.IsEmpty)BeginRoadMode(curve);
        }

        private void BuildCatalog()
        {
            lastProfile=lastFamily=-1;
            tabs=Q("tabs");
            cardGrid=Q("cards");
            indicator=new VisualElement{name="tabIndicator",pickingMode=PickingMode.Ignore};
            tabs.Add(indicator);
            string[] names={L("All","Todas"),L("Local","Locais"),L("Collectors","Coletoras"),
                L("Arterials","Arteriais"),L("Expressways","Expressas")};
            for(int i=0;i<families.Length;i++)
            {
                int k=i;
                var tab=Command(tabs,null,names[i],()=>family=k,()=>family==k);
                tab.name="family-"+k;
                tab.RegisterCallback<GeometryChangedEvent>(_=>{if(family==k)SlideIndicator();});
            }
            catalogError=Q("catalogContent").Q<Label>("catalog-error")??Text(Q("catalogContent"),"");
            catalogError.name="catalog-error";
            Command(Q("recent"),"plus",L("Road catalog","Catálogo de vias"),()=>{catalogOpen=!catalogOpen;catalogError.text="";},()=>catalogOpen);
            VisualElement Thumbnail(VisualElement parent,int index,bool small)
            {
                var p=profiles[index];
                var button=Command(parent,null,null,()=>ChooseForTool(index),()=>profile==index);
                button.name=(small?"quick-":"card-")+p.id;
                button.AddToClassList(small?"shortcut":"card");
                var image=new VisualElement{pickingMode=PickingMode.Ignore};
                image.style.backgroundImage=Background.FromVectorImage(Vector("Profiles/"+p.id));
                image.AddToClassList("thumb");button.Add(image);
                if(!small)
                {
                    Text(button,CardName(p)).AddToClassList("shortname");
                    Text(button,Meters(p.width)).AddToClassList("badge");
                }
                button.RegisterCallback<PointerEnterEvent>(_=>ShowPopup(button,ProfileInfo(p)));
                return button;
            }
            cards=new VisualElement[profiles.Length];quick=new VisualElement[profiles.Length];
            for(int i=0;i<profiles.Length;i++)
            {
                cards[i]=Thumbnail(Q("cards"),i,false);
                quick[i]=Thumbnail(Q("recent"),i,true);
            }
        }

        private VisualElement tabs,indicator,cardGrid;
        private int lastFamily=-1;
        private float fadeStart;

        private void BindDrawerSize()
        {
            var drawer=Q("drawer");
            Vector2 measured=Vector2.zero;
            // Measure the unconstrained grid, never the interpolated outer box.
            Q("catalogContent").RegisterCallback<GeometryChangedEvent>(e=>{
                // Pixel rounding during centering must not restart a transition.
                var size=e.newRect.size;
                if(Mathf.Abs(measured.x-size.x)*settings.scale<=1.1f &&
                   Mathf.Abs(measured.y-size.y)*settings.scale<=1.1f)return;
                measured=size;
                var style=drawer.resolvedStyle;
                drawer.style.width=Mathf.Ceil(e.newRect.width+style.paddingLeft+style.paddingRight+
                    style.borderLeftWidth+style.borderRightWidth);
                drawer.style.height=Mathf.Ceil(e.newRect.height+style.paddingTop+style.paddingBottom+
                    style.borderTopWidth+style.borderBottomWidth);
            });
        }

        private void SlideIndicator()
        {
            var target=tabs[1+family].layout;
            if(!(target.width>0))return;
            indicator.style.left=target.x;
            indicator.style.width=target.width;
        }

        private void SyncCatalog()
        {
            if(lastProfile!=profile)
            {
                lastProfile=profile;
                for(int i=0;i<profiles.Length;i++)Visible(quick[i],shortcuts.Contains(i) || i==profile);
            }
            if(!catalogOpen && lastFamily>=0)return;
            if(lastFamily==family)
            {
                if(fadeStart>=0)
                {
                    float t=Mathf.Clamp01((Time.unscaledTime-fadeStart)/.14f);
                    cardGrid.style.opacity=t*(2-t);
                    if(t>=1)fadeStart=-1;
                }
                Visible(catalogError,!string.IsNullOrEmpty(catalogError.text));
                return;
            }
            lastFamily=family;
            SlideIndicator();
            fadeStart=Time.unscaledTime;
            cardGrid.style.opacity=0;
            Visible(catalogError,!string.IsNullOrEmpty(catalogError.text));
            int count=0;
            for(int i=0;i<profiles.Length;i++)
            {
                bool matchFamily=family==0 || profiles[i].family==families[family];
                Visible(cards[i],matchFamily);
                if(matchFamily)count++;
            }
            cardGrid.style.width=Math.Min(6,count)*128;
        }
    }
}
