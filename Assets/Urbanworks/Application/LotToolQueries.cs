using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public readonly struct LotAnchorInterval
    {
        public Point Start { get; }
        public Point End { get; }
        public double StartStation { get; }
        public double EndStation { get; }
        public double Length { get; }
        public double MinimumLength => LotNetworkGeometry.MinimumFrontage;
        public bool Exists => Length > 0;
        public bool LongEnough => Length >= MinimumLength;

        internal LotAnchorInterval(Point start, Point end, double startStation, double endStation, double length)
        {
            Start=start; End=end; StartStation=startStation; EndStation=endStation; Length=length;
        }
    }

    public sealed partial class Sketchbook
    {
        private readonly Dictionary<(long Road,bool Left),LotAnchorInterval> lotAnchorIntervals =
            new Dictionary<(long Road,bool Left),LotAnchorInterval>();
        private readonly List<(Point left,Point right,double distance)> lotSnapRows =
            new List<(Point left,Point right,double distance)>();
        private long lotAnchorRevision=-1;

        public bool TrySnapLotVertex(Point cursor, double reach, out Point point, out long roadId, out double station)
            => TrySnapLotVertex(cursor,reach,out point,out roadId,out station,out _,anchors:false);

        public bool TrySnapLotVertex(Point cursor, double reach, out Point point, out long roadId, out double station,
            out LotAnchorInterval interval)
            => TrySnapLotVertex(cursor,reach,out point,out roadId,out station,out interval,anchors:true);

        private bool TrySnapLotVertex(Point cursor, double reach, out Point point, out long roadId, out double station,
            out LotAnchorInterval interval,bool anchors)
        {
            point = cursor;
            roadId = 0;
            station = 0;
            interval=default;
            if (!cursor.Finite || !Point.IsFinite(reach) || reach <= 0) return false;
            var bestPoint = cursor;
            long bestRoad = 0;
            double bestStation = 0;
            bool bestSide=true;

            var area = new NetworkEnvelope(cursor, cursor).Expand(reach + LotNetworkGeometry.SamplingAllowance);
            var rows = lotSnapRows;
            double nearest = reach * reach;
            foreach (var road in roads)
            {
                if (!NetworkEnvelope.Of(road).Intersects(area)) continue;
                rows.Clear();
                Layout.Sections(road, rows);
                FindEdge(road.Id, true);
                FindEdge(road.Id, false);
            }
            point = bestPoint;
            roadId = bestRoad;
            station = bestStation;
            if(anchors && bestRoad!=0)interval=FindLotAnchorInterval(bestRoad,bestSide);
            return roadId != 0;

            void FindEdge(long id, bool left)
            {
                for (int i = 1; i < rows.Count; i++)
                {
                    var before = rows[i - 1];
                    var after = rows[i];
                    var start = left ? before.left : before.right;
                    var end = left ? after.left : after.right;
                    var line = end - start;
                    double squared = line.Dot(line);
                    if (squared == 0) continue;
                    double fraction = Math.Max(0, Math.Min(1, (cursor - start).Dot(line) / squared));
                    var hit = start + line * fraction;
                    var offset = cursor - hit;
                    double distance = offset.Dot(offset);
                    if (distance >= nearest) continue;
                    nearest = distance;
                    bestPoint = hit;
                    bestRoad = id;
                    bestSide = left;
                    bestStation = before.distance + (after.distance - before.distance) * fraction;
                }
            }
        }

        private LotAnchorInterval FindLotAnchorInterval(long id,bool left)
        {
            if(lotAnchorRevision!=Revision)
            {
                lotAnchorIntervals.Clear();
                lotAnchorRevision=Revision;
            }
            var key=(id,left);
            if(lotAnchorIntervals.TryGetValue(key,out var cached))return cached;
            if(!Layout.HasOuterSidewalk(id,left))return lotAnchorIntervals[key]=default;
            var road=Road(id);
            var network=new LotNetworkGeometry(new[]{road},Layout);
            var rows=new List<(Point left,Point right,double distance)>();
            Layout.Sections(road,rows);
            if(rows.Count<2)return lotAnchorIntervals[key]=default;
            var start=rows[0];
            var end=rows[rows.Count-1];
            double length=0;
            for(int i=1;i<rows.Count;i++)
            {
                var a=left?rows[i-1].left:rows[i-1].right;
                var b=left?rows[i].left:rows[i].right;
                double segment=(b-a).Length;
                if(segment==0)continue;
                foreach(var span in network.ContactIntervals(id,a,(b-a)*(1/segment),0,segment,left,i))
                    length+=span.End-span.Start;
            }
            return lotAnchorIntervals[key]=new LotAnchorInterval(left?start.left:start.right,left?end.left:end.right,
                start.distance,end.distance,length);
        }

        public Lot PickLot(Point point)
            => PickLot(point,0);

        public bool LotAnchorOccupied(Point point,long editingLot)
            => PickLot(point,editingLot)!=null;

        private Lot PickLot(Point point,long excludedLot)
        {
            if (point.Finite)
                foreach (var lot in Lots.All)
                    if (lot.Id!=excludedLot && lot.Boundary.Contains(point)) return lot;
            return null;
        }

        // Two vertices deliberately snapped to the same road designate that edge as
        // intended frontage. The measured intervals still come from the Core.
        public LotChange PreviewDrawnLot(LotPolygon boundary, IReadOnlyDictionary<Point, long> snapped,
            out LotDiagnostic diagnostic) => PreviewDrawnLot(boundary,snapped,false,out diagnostic);

        public LotChange PreviewDrawnLot(LotPolygon boundary, IReadOnlyDictionary<Point, long> snapped,
            bool followRoad,out LotDiagnostic diagnostic)
        {
            var ring=boundary.Vertices;
            if(followRoad)
            {
                var expanded=new List<Point>();
                var anchors=new Dictionary<Point,long>();
                for(int i=0;i<ring.Count;i++)
                {
                    var a=ring[i];
                    var b=ring[(i+1)%ring.Count];
                    expanded.Add(a);
                    if(!snapped.TryGetValue(a,out var road))continue;
                    anchors[a]=road;
                    if(!snapped.TryGetValue(b,out var other) || road!=other)continue;
                    var fit=PreviewSidewalkEdge(road,a,b);
                    for(int j=1;j<fit.Count-1;j++)
                    {
                        expanded.Add(fit[j]);
                        anchors[fit[j]]=road;
                    }
                }
                if(expanded.Count!=ring.Count)
                {
                    if(!LotPolygon.TryCreate(expanded,out boundary,out var fault,out _))
                    {
                        diagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,fault:fault);
                        return null;
                    }
                    ring=boundary.Vertices;
                    snapped=anchors;
                }
            }
            if (Overlaps(boundary, null, out diagnostic)) return null;
            var network = new LotNetworkGeometry(roads, Layout);
            var references = new List<LotFrontage>();
            for (int edge = 0; edge < ring.Count; edge++)
            {
                var a = ring[edge];
                var b = ring[(edge + 1) % ring.Count];
                if (!snapped.TryGetValue(a, out long road) || !snapped.TryGetValue(b, out long other) || road != other)
                    continue;
                double length = boundary.EdgeLength(edge);
                foreach (var interval in network.ContactIntervals(road, a, (b-a)*(1/length), 0, length))
                    if (interval.End - interval.Start >= LotNetworkGeometry.MinimumFrontage)
                        references.Add(new LotFrontage(edge, interval.Start, interval.End, road));
            }
            var lot = new Lot(Lots.NextLotId, boundary);
            return AssessLots(LotChangeKind.Create, Array.Empty<Lot>(), new[]{lot}, lot.Id+1,
                out diagnostic, references, network: network);
        }
    }
}
