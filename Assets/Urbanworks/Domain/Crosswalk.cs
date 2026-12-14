using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Dimensões de desenho em metros. Sem semântica de prioridade ou permissão de trânsito.
    public sealed class CrosswalkProfile
    {
        public static readonly CrosswalkProfile Default=new CrosswalkProfile();
        public readonly double Depth,Setback,Stripe,Gap,Margin,Separation;
        public CrosswalkProfile(double depth=3,double setback=.65,double stripe=.45,double gap=.45,
            double margin=.25,double separation=1)
        {
            if(!Point.IsFinite(depth+setback+stripe+gap+margin+separation) ||
                depth<=0 || setback<0 || stripe<=0 || gap<=0 || margin<0 || separation<0)
                throw new ArgumentOutOfRangeException(nameof(depth));
            Depth=depth;Setback=setback;Stripe=stripe;Gap=gap;Margin=margin;Separation=separation;
        }
    }

    public enum CrossingStatus { NotJunction, NoSidewalk, Barrier, TooShort, TooNarrow, Ready }

    public sealed class Crosswalk
    {
        public readonly long NodeId,RoadId;
        public readonly double From,To;
        public readonly Point LeftLanding,RightLanding,Along;
        // Distâncias laterais a partir da borda esquerda, no sentido do eixo.
        public readonly IReadOnlyList<(double From,double To)> Stripes;
        public readonly IReadOnlyList<(double From,double To)> Landings;

        internal Crosswalk(PhysicalRoad road,bool start,double from,double to,Band[] bands,
            List<(double,double)> stripes,List<(double,double)> landings)
        {
            RoadId=road.Id;NodeId=start?road.StartId:road.EndId;
            From=from;To=to;
            var axis=road.Path;
            double t=axis.ParameterAtDistance((from+to)*.5);
            Along=axis.TangentAt(t);
            LeftLanding=axis.At(t)+Along.Left*(axis.Width*.5-bands[0].width);
            RightLanding=axis.At(t)-Along.Left*(axis.Width*.5-bands[bands.Length-1].width);
            Stripes=stripes.AsReadOnly();Landings=landings.AsReadOnly();
        }
    }

    public sealed partial class JunctionLayout
    {
        private readonly Dictionary<(long,bool),(CrossingStatus status,Crosswalk walk)> walks=
            new Dictionary<(long,bool),(CrossingStatus,Crosswalk)>();
        public IReadOnlyList<Arm> ArmsAt(long node)=>groups.TryGetValue(node,out var arms)?arms:null;
        public Crosswalk Crossing(long road,bool start)=>walks.TryGetValue((road,start),out var w)?w.walk:null;
        public CrossingStatus Status(long road,bool start)=>walks.TryGetValue((road,start),out var w)?w.status:CrossingStatus.NotJunction;
        public CrosswalkProfile Rules {get;private set;}=CrosswalkProfile.Default;

        private void PlanCrossings(PhysicalRoad road,JunctionLayout previous)
        {
            var a=ends[(road.Id,true)];var b=ends[(road.Id,false)];
            if(previous!=null && Rules==previous.Rules &&
                previous.ends.TryGetValue((road.Id,true),out var oldA) && oldA==a &&
                previous.ends.TryGetValue((road.Id,false),out var oldB) && oldB==b)
            {
                foreach(bool side in Sides)
                    if(previous.walks.TryGetValue((road.Id,side),out var w))walks.Add((road.Id,side),w);
                return;
            }
            bool first=groups[road.StartId].Count>=3,last=groups[road.EndId].Count>=3;
            if(!first && !last)return;
            var bands=a.Bands;
            var state=CrossingStatus.Ready;
            double space=b.Station-a.Station;
            double required=Rules.Setback+Rules.Depth;
            if(bands[0].kind!="Sidewalk" || bands[bands.Length-1].kind!="Sidewalk")state=CrossingStatus.NoSidewalk;
            else if(Array.Exists(bands,x=>x.kind=="Barrier"))state=CrossingStatus.Barrier;
            else if(space<(first && last?2*required+Rules.Separation:required+Rules.Separation))state=CrossingStatus.TooShort;
            var paint=new List<(double,double)>();
            var islands=new List<(double,double)>();
            if(state==CrossingStatus.Ready)
            {
                double begin=0;
                var slice=a.Section.Scan();
                while(slice.MoveNext())
                {
                    var band=slice.Element;
                    double x=slice.From,next=slice.To;
                    if(band.kind=="Sidewalk" || band.kind=="Median" || band.kind=="Verge")
                    {
                        if(x>begin)
                        {
                            double count=Math.Floor((x-begin-2*Rules.Margin+Rules.Gap)/(Rules.Stripe+Rules.Gap));
                            if(count<2 || count>4096){state=CrossingStatus.TooNarrow;break;}
                            double offset=begin+(x-begin-count*Rules.Stripe-(count-1)*Rules.Gap)*.5;
                            for(int i=0;i<(int)count;i++)
                            {
                                double left=offset+i*(Rules.Stripe+Rules.Gap);
                                paint.Add((left,left+Rules.Stripe));
                            }
                        }
                        islands.Add((x,next));begin=next;
                    }
                }
                if(paint.Count==0)state=CrossingStatus.TooNarrow;
            }
            void Register(bool start,double from)
            {
                var walk=state==CrossingStatus.Ready?
                    new Crosswalk(road,start,from,from+Rules.Depth,bands,paint,islands):null;
                walks.Add((road.Id,start),(state,walk));
            }
            if(first)Register(true,a.Station+Rules.Setback);
            if(last)Register(false,b.Station-required);
        }
        private static readonly bool[] Sides={true,false};

        // Mesmas seções para a envoltória e a tesselação do cliente.
        public void Sections(PhysicalRoad road,List<(Point left,Point right,double distance)> rows)
        {
            FillSections(road.Path,Trim(road.Id,true),Trim(road.Id,false),rows);
            foreach(bool side in Sides)
            {
                var walk=Crossing(road.Id,side);
                if(walk==null)continue;
                Insert(walk.From);Insert((walk.From+walk.To)*.5);Insert(walk.To);
            }
            void Insert(double distance)
            {
                int i=0;
                while(i<rows.Count && rows[i].distance<distance-1e-5)i++;
                if(i<rows.Count && Math.Abs(rows[i].distance-distance)<1e-5)return;
                rows.Insert(i,Section(road.Path,distance));
            }
        }
    }
}
