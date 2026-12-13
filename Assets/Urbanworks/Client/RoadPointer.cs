using System;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool hideDraft;
        private SpatialDiagnostic? diagnostic;

        private void DrawSpatialDiagnostic()
        {
            if(!diagnostic.HasValue)return;
            var p=diagnostic.Value.Location;
            var pixel=ScreenPoint(p);
            if(pixel.x<0 || pixel.y<0 || pixel.x>Screen.width || pixel.y>Screen.height)return;
            var u=new Vector2(8,8);
            var v=new Vector2(8,-8);
            Marker(p,30,Coral);
            Stroke(pixel-u,pixel+u,Color.black,5);
            Stroke(pixel-v,pixel+v,Color.black,5);
            Stroke(pixel-u,pixel+u,Color.white,2);
            Stroke(pixel-v,pixel+v,Color.white,2);
        }
        private string snapHint;
        private Point snapPoint;
        private ExtensionSnap? extension;

        // Prolongamentos das pontas livres: tracejado da ponta até o ponto encaixado.
        private void DrawExtension(ExtensionSnap snap)
        {
            var tint=new Color(.54f,.87f,1,.85f);
            Stroke(ScreenPoint(snap.First.Origin),ScreenPoint(snap.Point),tint,1.4f,true);
            if(snap.Crossing)Stroke(ScreenPoint(snap.Second.Origin),ScreenPoint(snap.Point),tint,1.4f,true);
            Marker(snap.First.Origin,11,Cyan);
            if(snap.Crossing)Marker(snap.Second.Origin,11,Cyan);
        }

        // A meia distância é uma referência, não um nó persistido.
        private Point PrecisionTarget(PhysicalRoad road,Vector2 pixel,Point foot)
        {
            Point best=foot;
            double limit=12*12;
            void Offer(Point point,string label)
            {
                double distance=(ScreenPoint(point)-pixel).sqrMagnitude;
                if(distance>limit)return;
                limit=distance;
                best=point;
                snapHint=label;
            }
            var path=road.Path;
            if(Math.Abs(path.HeightAt(path.Length*.5))<1e-6)
                Offer(path.At(path.ParameterAtDistance(path.Length*.5)),L("Midpoint","Ponto médio"));
            for(int i=1;i<road.NodeIds.Count-1;i++)
                if(Math.Abs(road.Elevation(i))<1e-6)
                    Offer(road.Position(i),L("Existing node","Nó intermediário"));
            if(snapHint==null && !curve && clicks==1 && JunctionLayout.Straight(path))
            {
                var u=path.TangentAt(0);
                var relative=start-path.Start;
                double along=relative.Dot(u),normal=Math.Abs(relative.Dot(u.Left));
                if(normal>.001)
                {
                    void Angle(double s,string label)
                    {
                        if(s<=0 || s>=path.Length || Math.Abs(path.HeightAt(s))>1e-6)return;
                        Offer(path.Start+u*s,label);
                    }
                    Angle(along,"90°");
                    Angle(along-normal,"45°");
                    Angle(along+normal,"45°");
                }
            }
            return best;
        }

        private void HighlightAxis(PhysicalRoad road,Point pointer)
        {
            var axis=road.Path.Axis;
            var glow=new Color(.02f,.66f,1,.32f);
            for(int i=1;i<axis.Count;i++)
            {
                var a=ScreenPoint(axis[i-1]);
                var b=ScreenPoint(axis[i]);
                Stroke(a,b,glow,6);
                Stroke(a,b,new Color(.46f,.94f,1),1.6f);
            }
            for(int i=0;i<road.NodeIds.Count;i++)
            {
                var point=road.Position(i);
                bool near=(ScreenPoint(point)-ScreenPoint(pointer)).sqrMagnitude<14*14;
                if(near && (drawing || i==0 || i==road.NodeIds.Count-1))continue;
                Marker(point,near?15:i==0 || i==road.NodeIds.Count-1?17:11,Cyan);
            }
        }

        private Point Pointer(Vector2 pixel,bool endpoint,out bool snapped)
        {
            ClearGuideState();
            var raw=Project(pixel);
            var result=raw;
            double radius=ScreenWorldRadius(pixel);
            bool featureTarget=endpoint || drawing && curve && clicks==1;
            snapped=featureTarget && magnet && book.SnapToRoad(raw,radius,out result);
            if(snapped && (ScreenPoint(result)-pixel).sqrMagnitude>16*16)
            {
                result=raw;
                snapped=false;
            }
            snapHint=null;
            extension=null;
            if(!snapped && featureTarget && magnet && drawing &&
                TryGuideIntersection(raw,pixel,AlignmentGuides.Nearby(book,raw,120,3),out var guideHit))
            {
                result=guideHit.Position;
                snapped=true;
                guideIntersection=guideHit;
                guideAxis=guideHit.First.Direction;
                guideFoot=guideHit.First.Origin;
                snapHint=L("Guide intersection","Interseção das guias");
            }
            if(!snapped && endpoint && magnet && book.SnapToExtension(raw,radius,out var ext) &&
                (ScreenPoint(ext.Point)-pixel).sqrMagnitude<=16*16)
            {
                result=ext.Point;
                snapped=true;
                extension=ext;
                snapHint=ext.Crossing?L("Extensions meet","Cruzamento de prolongamentos"):L("Axis extension","Prolongamento do eixo");
            }
            PhysicalRoad road=null;
            Point foot=raw;
            if(snapped && !extension.HasValue && book.NearestEndpoint(result,0,1e-6,out _)==0)
            {
                road=book.FindAxis(raw,radius,false,out foot);
                if(road!=null)result=PrecisionTarget(road,pixel,foot);
            }
            snapPoint=result;
            if(Event.current.type!=EventType.Repaint)return result;
            if(road==null)road=book.FindAxis(raw,radius,true,out foot);
            if(road!=null)HighlightAxis(road,result);
            if(!drawing)return raw;
            if(snapped)
            {
                if(guideIntersection.HasValue && clicks==0)DrawAlignmentGuide(result,Cyan);
                if(extension.HasValue)DrawExtension(extension.Value);
                Stroke(pixel,ScreenPoint(result),Color.white,1,true);
                if(clicks==0)Marker(result,31,Cyan);
                if(clicks==0 || extension.HasValue || guideIntersection.HasValue || curve && clicks==1)
                    PointerLabel(pixel,snapHint ?? (book.NearestEndpoint(result,0,1e-6,out _)!=0?
                        L("Connect to node","Conectar ao nó"):L("On road axis","No eixo da via")));
            }
            else if(road!=null && endpoint && magnet)Marker(foot,10,new Color(.54f,.87f,1,.65f));
            if(clicks==0)
            {
                // O círculo ocupa o diâmetro físico do perfil, inclusive em perspectiva.
                double r=profiles[profile].width*.5;
                var last=ScreenPoint(result+new Point(r,0));
                for(int i=1;i<=40;i++)
                {
                    double angle=i*Math.PI/20;
                    var next=ScreenPoint(result+new Point(Math.Cos(angle)*r,Math.Sin(angle)*r));
                    Stroke(last,next,new Color(.34f,.88f,1,.84f),1.6f);
                    last=next;
                }
                if(!snapped)Marker(result,15,Cyan);
            }
            return result;
        }

        private void PointerLabel(Vector2 pixel,string text)
        {
            DimensionPill(pixel,text,new Vector2(18,16));
        }

        private bool HasJunction(Point p)
        {
            if(proposal!=null)
                foreach(var arms in proposal.Junctions)
                    if((arms[0].Origin-p).Length<1e-6)return true;
            return false;
        }

        private void JunctionMarkers()
        {
            if(proposal==null)return;
            foreach(var arms in proposal.Junctions)
            {
                var p=arms[0].Origin;
                var pixel=ScreenPoint(p);
                if(pixel.x<0 || pixel.x>Screen.width || pixel.y<0 || pixel.y>Screen.height)continue;
                Marker(p,arms.Count>2?29:20,Cyan);
                if(arms.Count<3)continue;
                string shape=arms.Count==3?"T":arms.Count==4?"X":arms.Count+L(" arms"," braços");
                if(arms.Count<=4)
                {
                    double smallest=Math.PI;
                    for(int i=0;i<arms.Count;i++)
                        smallest=Math.Min(smallest,arms[i].GapTo(arms[(i+1)%arms.Count]));
                    shape+="  ·  "+Number(smallest*180/Math.PI)+"°";
                }
                if(drawing && snapHint!=null && (snapPoint-p).Length<1e-6 && !snapHint.EndsWith("°"))
                    shape=snapHint+"  ·  "+shape;
                PointerLabel(pixel,shape);
            }
        }
    }
}
