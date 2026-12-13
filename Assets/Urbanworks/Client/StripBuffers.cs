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
                case "Sidewalk":return new Color(.76f,.74f,.67f);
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

            if(draft)
            {
                Ribbon(path,0,1,.16f,new Color(.04f,.67f,1),0);
                return;
            }
            double total=0;
            if(bands!=null)foreach(var b in bands)total+=b.width;
            if(total<=0 || Math.Abs(total-path.Width)>.001)
            {
                Ribbon(path,0,1,0,Tint("TravelLane"),0);
                return;
            }
            double x=0;
            Band prior=null;
            foreach(var band in bands)
            {
                double end=x+band.width/total;
                bool hard=band.kind=="Sidewalk" || band.kind=="Barrier";
                Ribbon(path,x,end,0,Tint(band.kind),hard?3:0);
                if(prior!=null)
                {
                    bool lanes=prior.kind=="TravelLane" && band.kind=="TravelLane";
                    bool opposed=lanes && prior.direction!=band.direction;
                    var line=opposed?new Color(1,.78f,.30f):new Color(.93f,.92f,.84f);
                    double half=(opposed ? .14 : .095)/total;
                    Ribbon(path,x-half,x+half,.035f,line,lanes && !opposed?1:2);
                }
                prior=band;
                x=end;
            }
        }

        private void Ribbon(Alignment path,double from,double to,float height,Color tint,int style)
        {
            for(int i=0;i<rows.Count;i++)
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
                if(i==0)continue;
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
        }
    }
}
