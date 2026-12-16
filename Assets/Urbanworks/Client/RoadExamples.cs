#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private void LoadRoadExamples()
        {
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-uw-road-examples")<0)return;
            var demo=new Sketchbook(sections);
            void Road(string id,Point start,Point control,Point end)
            {
                double width=Array.Find(profiles,p=>p.id==id).width;
                if(!Alignment.TryCreate(start,control,end,width,out var path,out var reason) ||
                    !demo.Commit(demo.Propose(id,path,out reason)))
                    throw new InvalidDataException($"Cenário viário {id}: {reason}");
            }
            void Pair(string left,string right,double z,double rise=0)
            {
                Road(left,new Point(-120,z),new Point(-60,z),new Point(0,z));
                Road(right,new Point(0,z),new Point(60,z),new Point(120,z+rise));
            }
            Pair("local-mao-dupla","avenida-canteiro",48);
            Pair("four-lane-arterial","avenida-canteiro",0);
            Pair("bike-collector","local-mao-dupla",-48,16);
            book=demo;
            Bake();
            savedRevision=book.Revision;
            view.orthographic=true;
            view.orthographicSize=100;
            PositionCamera();
        }
    }
}
#endif
