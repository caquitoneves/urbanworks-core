using System;
using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Domain;

namespace Urbanworks.Client
{


    internal sealed partial class StripBuffers
    {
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

        private readonly List<(Point left,Point right,double distance)> rows=new List<(Point,Point,double)>();

        public void Append(Alignment path,Band[] bands,bool draft=false,double startTrim=0,double endTrim=0)
        {
            JunctionLayout.FillSections(path,startTrim,endTrim,rows);

            PaintSection(path,bands,draft,0,rows.Count-1);
        }

        private int firstRow,lastRow;

        public void AppendRoad(PhysicalRoad road,Band[] bands,JunctionLayout layout,bool draft)
        {
            layout.Sections(road,rows);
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
                if(prior!=null && !mouth)
                {
                    if(SectionBoundary(prior,band,out var line,out double width,out int style))
                    {
                        double half=Math.Min(width*.5,Math.Min(prior.width,band.width))/section.Width;
                        Ribbon(path,x-half,x+half,.035f,line,style);
                    }
                }
                prior=band;
            }
        }

        // Only paved neighbours share a painted divider. Concrete edging
        // stays entirely within its sidewalk and never becomes lane paint.
        private static bool SectionBoundary(Band a,Band b,out Color color,out double width,out int style)
        {
            bool Lane(string kind)=>kind=="TravelLane" || kind=="BusLane" || kind=="TurnLane";
            bool Pavement(string kind)=>Lane(kind) || kind=="BikeLane" || kind=="Parking" || kind=="Shoulder";
            bool lanes=Lane(a.kind) && Lane(b.kind);
            bool opposed=lanes && !string.IsNullOrEmpty(a.direction) && !string.IsNullOrEmpty(b.direction) &&
                a.direction!=b.direction;
            color=opposed?new Color(1,.78f,.30f):Tint("LaneMark");
            width=opposed?.28:.19;
            style=lanes && a.kind=="TravelLane" && b.kind=="TravelLane" && !opposed?1:2;
            return Pavement(a.kind) && Pavement(b.kind);
        }

        private void Ribbon(Alignment path,double from,double to,float height,Color tint,int style)
        {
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
                    uv.Add(new Vector2(side,(float)rows[i].distance));
                    paint.Add(new Vector2(style,(float)path.Width));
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
