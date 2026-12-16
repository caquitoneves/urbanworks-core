using System;
using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Domain;
using Urbanworks.Application;

namespace Urbanworks.Client
{


    internal sealed partial class StripBuffers
    {
        // O cliente não decide aplicação: só desenha o que o resolvedor devolve (M2).
        private readonly IMarkingResolver resolver;

        private MarkingArcPlan.Piece markingPiece;
        private readonly StrokeArcWork arcWork;

        public StripBuffers(MarkingArcPlan.Piece markingPiece=null,IMarkingResolver resolver=null,StrokeArcWork arcWork=null)
        {
            this.markingPiece=markingPiece;
            this.resolver=resolver;
            this.arcWork=arcWork;
        }

        private readonly List<Vector3> vertices=new List<Vector3>();
        private readonly List<Vector2> uv=new List<Vector2>();
        private readonly List<Vector2> paint=new List<Vector2>();
        private readonly List<Color> colors=new List<Color>();
        private readonly List<int> triangles=new List<int>();

        private static Color Tint(string kind)
        {
            switch(kind)
            {
                case "LaneMark":return new Color(.96f,.96f,.88f);
                case "Sidewalk":return new Color(.76f,.74f,.67f);
                case "Curb":return new Color(.86f,.85f,.79f);
                case "Barrier":return new Color(.59f,.60f,.58f);
                case "Verge":case "Median":return new Color(.40f,.53f,.26f);
                case "BikeLane":return new Color(.23f,.48f,.39f);
                case "BusLane":return new Color(.56f,.29f,.23f);
                case "Shoulder":case "Parking":return new Color(.35f,.36f,.36f);
                default:return new Color(.245f,.26f,.28f);
            }
        }

        // Seções em uso. A malha de uma via usa as seções que o plano já calculou para a mesma via
        // no mesmo layout (M4.5e); sem elas, calcula na lista própria.
        private readonly List<(Point left,Point right,double distance)> ownRows=new List<(Point,Point,double)>();
        private List<(Point left,Point right,double distance)> rows;

        public void Append(Alignment path,Band[] bands,bool draft=false,double startTrim=0,double endTrim=0)
        {
            rows=ownRows;
            JunctionLayout.FillSections(path,startTrim,endTrim,rows);

            PaintSection(path,bands,draft,0,rows.Count-1);
        }

        private int firstRow,lastRow;

        // Coordinate longitudinal da pintura: estaca da via ou, com cadeias, a coordenada
        // contínua da cadeia (U04.3a), para o tracejado não reiniciar em divisões e transições.
        private System.Func<double,double> along;
        private IReadOnlyList<MarkingResult>[] resolved;
        private BoundaryChains links;

        public void AppendRoad(PhysicalRoad road,Band[] bands,JunctionLayout layout,bool draft,MarkingChains chains=null,MarkingArcPlan.Piece roadPaint=null)
        {
            var previous=markingPiece;
            markingPiece=roadPaint??markingPiece;
            along=chains==null?null:(System.Func<double,double>)(s=>chains.Coordinate(road,s));
            resolved=draft || arcWork==null?null:resolver.ResolveRoadMarkings(road,bands);
            links=chains?.Boundaries;
            try{AppendRoadRows(road,bands,layout,draft);}
            finally{along=null;resolved=null;links=null;markingPiece=previous;}
        }

        private void AppendRoadRows(PhysicalRoad road,Band[] bands,JunctionLayout layout,bool draft)
        {
            if(arcWork==null && markingPiece?.Rows!=null)rows=markingPiece.Rows;
            else
            {
                rows=ownRows;
                layout.Sections(road,rows);
                if(arcWork!=null && markingPiece!=null)markingPiece.Rows=ownRows;
            }
            int first=0;
            void Cross(Crosswalk walk)
            {
                if(walk==null)return;
                int i=first;
                while(i<rows.Count-1 && rows[i].distance<walk.From-1e-5)i++;
                if(i>first)PaintSection(road.Path,bands,draft,first,i,first==0 && walk.NodeId==road.StartId);
                firstRow=i;
                while(i<rows.Count-1 && rows[i].distance<walk.To-1e-5)i++;
                lastRow=i;first=i;
                // Partição de uma única superfície. Os passeios e refúgios continuam
                // nivelados e a pintura longitudinal termina antes da travessia.
                double x=0;
                int a=0,b=0;
                void Fill(double end,Color color,int style)
                {
                    if(end-x>1e-7)Ribbon(road.Path,x/road.Path.Width,end/road.Path.Width,draft?.16f:0,color,style);
                    x=end;
                }
                while(a<walk.Landings.Count || b<walk.Stripes.Count)
                {
                    bool landing=b==walk.Stripes.Count ||
                        (a<walk.Landings.Count && walk.Landings[a].From<walk.Stripes[b].From);
                    var run=landing?walk.Landings[a++]:walk.Stripes[b++];
                    Fill(run.From,Tint("TravelLane"),draft?-1:0);
                    Fill(run.To,landing?Tint("Sidewalk"):new Color(.95f,.95f,.90f),draft?(landing?-2:-3):0);
                }
            }
            Cross(layout.Crossing(road.Id,true));Cross(layout.Crossing(road.Id,false));
            if(first<rows.Count-1)PaintSection(road.Path,bands,draft,first,rows.Count-1,layout.Crossing(road.Id,false)!=null);
        }

        private void PaintSection(Alignment path,Band[] bands,bool draft,int begin,int finish,bool mouth=false)
        {
            firstRow=begin;lastRow=finish;
            if(draft)
            {
                Ribbon(path,0,1,.16f,new Color(.04f,.67f,1),0);
                return;
            }
            if(!RoadSection.TryCreate(bands,path.Width,out var section,out _))
            {
                Ribbon(path,0,1,0,Tint("TravelLane"),0);
                return;
            }
            var slice=section.Scan();
            Band prior=null;
            while(slice.MoveNext())
            {
                var band=slice.Element;
                double x=slice.From/section.Width,end=slice.To/section.Width;
                bool hard=band.kind=="Sidewalk" || band.kind=="Barrier";
                Ribbon(path,x,end,0,Tint(band.kind),hard?3:0);
                if(band.kind=="Sidewalk")
                {
                    double lip=Math.Min(.15,band.width)/section.Width;
                    bool left=slice.Index==0;
                    Ribbon(path,left?end-lip:x,left?end:x+lip,.035f,Tint("Curb"),2);
                }
                // Recorte geométrico (boca da junção) continua aqui; a decisão de pintar não.
                if(prior!=null && !mouth && markingPiece!=null)
                {
                    var slot=(begin,slice.Index);
                    if(arcWork==null)
                    {
                        foreach(var part in markingPiece.SlicesAt(slot))
                            StrokeRibbon(part,false,path.Width);
                    }
                    else
                    {
                        foreach(var result in resolved[slice.Index])
                        {
                            var group=Drawable(result);
                            if(group==null)continue;
                            markingPiece.Add(slot,StrokeBuilder.OnRoad(path,section,slice.Index,group,result.Target,
                                rows,begin,finish,s=>along==null?s:along(s),links,arcWork:arcWork));
                        }
                    }
                }
                prior=band;
            }
        }

        // Os dois tipos de resultado são tratados em ramos distintos: o semântico desenha só no
        // estado Drawn; o de compatibilidade do esquema 1 desenha sempre. Nada além disso é decidido.
        internal static StrokeGroup Drawable(MarkingResult result)
        {
            switch(result)
            {
                case ResolvedMarking semantic:return semantic.State==MarkingState.Drawn?semantic.Group:null;
                case DrawnLegacy legacy:return legacy.Group;
                default:throw new System.InvalidOperationException("Tipo de resultado de sinalização desconhecido: "+result?.GetType().Name);
            }
        }

        // O cliente só converte o token opaco do traço em cor de material.
        // Token desconhecido fica magenta, visível, em vez de cair numa cor plausível.
        private static Color StrokeColor(string token)
        {
            switch(token)
            {
                case "marking.yellow":return new Color(1,.78f,.30f);
                case "marking.white":return Tint("LaneMark");
                default:return new Color(1,0,1);
            }
        }

        // Cada intervalo tem seus UVs próprios, inclusive nos dois lados da emenda.
        private void StrokeRibbon(StrokePhases.PhaseSlice part,bool transition,double roadWidth=0)
        {
            var stroke=part.Stroke;
            var pattern=stroke.Spec.Pattern;
            bool dashed=pattern.Period>0;
            var tint=StrokeColor(stroke.Spec.ColorToken);
            int previous=-1;
            int from=Math.Min(part.From,part.To),to=Math.Max(part.From,part.To);
            for(int i=from;i<=to;i++)
            {
                if(stroke.Degenerate[i])continue;
                int n=vertices.Count;
                double phase=part.PhaseAt(i);
                float longitudinal=(float)(dashed?phase/pattern.Period:phase);
                void Add(Point p,float side)
                {
                    vertices.Add(new Vector3((float)p.X,.035f+(float)stroke.Heights[i],(float)p.Z));
                    uv.Add(new Vector2(side,longitudinal));
                    paint.Add(new Vector2(dashed?1:2,dashed?(float)(pattern.Segment/pattern.Period):(float)roadWidth));
                    colors.Add(tint);
                }
                Add(stroke.Left[i],0);
                Add(stroke.Right[i],1);
                if(previous>=0)
                {
                    if(transition)
                    {
                        Upward(previous,n,previous+1);
                        Upward(n,n+1,previous+1);
                    }
                    else
                    {
                        triangles.Add(previous);triangles.Add(n);triangles.Add(previous+1);
                        triangles.Add(n);triangles.Add(n+1);triangles.Add(previous+1);
                    }
                }
                previous=n;
            }
        }

        private void Ribbon(Alignment path,double from,double to,float height,Color tint,int style,StrokePattern pattern=default)
        {
            if(arcWork!=null)return;
            for(int i=firstRow;i<=lastRow;i++)
            {
                int n=vertices.Count;
                var left=rows[i].left;
                var across=rows[i].right-left;
                Add(left+across*from,0);
                Add(left+across*to,1);
                void Add(Point p,float side)
                {
                    vertices.Add(new Vector3((float)p.X,height+(float)path.HeightAt(rows[i].distance),(float)p.Z));
                    double coordinate=along==null?rows[i].distance:along(rows[i].distance);
                    bool dashed=pattern.Period>0;
                    uv.Add(new Vector2(side,(float)(dashed?coordinate/pattern.Period:coordinate)));
                    paint.Add(new Vector2(style,dashed?(float)(pattern.Segment/pattern.Period):(float)path.Width));
                    colors.Add(tint);
                }
                if(i==firstRow)continue;
                triangles.Add(n-2); triangles.Add(n); triangles.Add(n-1);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n-1);
            }
        }

        public void Apply(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uv);
            mesh.SetUVs(1,paint);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
        }
    }
}
