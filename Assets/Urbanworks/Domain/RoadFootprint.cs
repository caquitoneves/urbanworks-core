using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    public enum SpatialDiagnosticKind
    {
        FootprintOverlap,
        UnintendedCrossing,
        GradeConflict,
        ConnectionConflict,
        ProfileDiscontinuity,
        JunctionSpacing,
        InvalidJunction,
        LotIntrusion
    }

    public readonly struct SpatialDiagnostic
    {
        public readonly SpatialDiagnosticKind Kind;
        public readonly long NodeId,FirstRoadId,SecondRoadId;
        public readonly Point Location;
        public double Area {get;}
        public long LotId {get;}
        public SpatialDiagnostic(SpatialDiagnosticKind kind,Point location,
            long nodeId=0,long firstRoadId=0,long secondRoadId=0,double area=0,long lotId=0)
        {
            Kind=kind;Location=location;NodeId=nodeId;
            FirstRoadId=firstRoadId;SecondRoadId=secondRoadId;
            Area=area;LotId=lotId;
        }
    }

    // Consulta transitória de uma proposta em planta. As seções são geradas
    // apenas para pares cujas caixas dos polígonos de controle se aproximam.
    public sealed class RoadFootprint
    {
        private const double Epsilon=1e-6;
        private readonly JunctionLayout layout;
        private readonly Dictionary<long,Cell[]> cache=new Dictionary<long,Cell[]>();
        private readonly Point[] input=new Point[12],output=new Point[12];
        public RoadFootprint(JunctionLayout layout){this.layout=layout;}

        private readonly struct Bounds
        {
            private readonly double minX,maxX,minZ,maxZ;
            public Bounds(Point a,Point b,Point c,Point d,double pad=0)
            {
                minX=Math.Min(Math.Min(a.X,b.X),Math.Min(c.X,d.X))-pad;
                maxX=Math.Max(Math.Max(a.X,b.X),Math.Max(c.X,d.X))+pad;
                minZ=Math.Min(Math.Min(a.Z,b.Z),Math.Min(c.Z,d.Z))-pad;
                maxZ=Math.Max(Math.Max(a.Z,b.Z),Math.Max(c.Z,d.Z))+pad;
            }
            public bool Meets(Bounds other)=>maxX>other.minX+Epsilon && minX<other.maxX-Epsilon &&
                maxZ>other.minZ+Epsilon && minZ<other.maxZ-Epsilon;
            public static Bounds Of(Alignment p)=>new Bounds(p.Start,p.Control,p.End,p.End,p.Width*.5);
        }

        private readonly struct Cell
        {
            public readonly Bounds Box;
            private readonly Point a,b,c,d;
            public Cell(Point a,Point b,Point c,Point d)
            {
                this.a=a;this.b=b;this.c=c;this.d=d;
                Box=new Bounds(a,b,c,d);
            }
            public Point this[int i]=>i==0?a:i==1?b:i==2?c:d;
        }

        private Cell[] Cells(PhysicalRoad road)
        {
            if(cache.TryGetValue(road.Id,out var cells))return cells;
            var rows=new List<(Point left,Point right,double distance)>();
            layout.Sections(road,rows);
            cells=new Cell[rows.Count-1];
            for(int i=0;i<cells.Length;i++)
                cells[i]=new Cell(rows[i].left,rows[i].right,rows[i+1].right,rows[i+1].left);
            cache.Add(road.Id,cells);
            return cells;
        }

        // Recorte de Sutherland-Hodgman. O centro dos vértices do polígono
        // convexo dá um ponto dentro da invasão. Contato de borda é permitido.
        private bool Clip(Cell a,Cell b,out Point location)
        {
            location=default;
            var src=input;var dst=output;
            int count=4;
            for(int i=0;i<4;i++)src[i]=a[i];
            for(int i=0;i<4;i++)
            {
                Point origin=b[i],normal=(b[(i+1)%4]-origin).Left;
                int n=0;
                Point prev=src[count-1];
                double prior=(prev-origin).Dot(normal);
                for(int k=0;k<count;k++)
                {
                    Point p=src[k];
                    double distance=(p-origin).Dot(normal);
                    if((distance>0 && prior<0) || (distance<0 && prior>0))
                        dst[n++]=prev+(p-prev)*(prior/(prior-distance));
                    if(distance>=0)dst[n++]=p;
                    prev=p;prior=distance;
                }
                if(n<3)return false;
                count=n;
                var temp=src;src=dst;dst=temp;
            }
            double area2=0,perimeter=0;
            for(int i=0;i<count;i++)
            {
                Point p=src[i],q=src[(i+1)%count];
                area2+=(p-src[0]).Left.Dot(q-src[0]);
                perimeter+=(p-q).Length;
                location+=p;
            }
            location=location*(1d/count);
            return Math.Abs(area2)>Epsilon*perimeter;
        }

        private static Bounds Envelope(JunctionPatch patch,double pad=0)
        {
            var lo=patch.Contour[0];var hi=lo;
            for(int i=0;i<patch.Contour.Count;i++)
            {
                var p=patch.Contour[i];
                lo=new Point(Math.Min(lo.X,p.X),Math.Min(lo.Z,p.Z));
                hi=new Point(Math.Max(hi.X,p.X),Math.Max(hi.Z,p.Z));
            }
            return new Bounds(lo,hi,lo,hi,pad);
        }

        internal bool PatchConflict(IReadOnlyList<PhysicalRoad> roads,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            Candidate[] candidates=null;
            foreach(var id in layout.Rings.Keys)
                if(Conflict(id,layout.RingPatch(id),roads,ref candidates,out diagnostic))return true;
            foreach(var node in layout.EnumerateNodes())
            {
                var patch=node.Patch;
                if(patch!=null && patch.IsTransition && Conflict(node.Key,patch,roads,ref candidates,out diagnostic))return true;
            }
            return false;
        }

        // Candidate pieces of one proposal in a contiguous vector: isolated pieces first, then
        // node pieces, in layout enumeration order, each with its envelope computed once.
        private readonly struct Candidate
        {
            public readonly long Id;
            public readonly JunctionPatch Patch;
            public readonly Bounds Box;
            public Candidate(long id,JunctionPatch patch,Bounds box){Id=id;Patch=patch;Box=box;}
        }

        private Candidate[] Candidates()
        {
            var entries=new List<Candidate>();
            foreach(var entry in layout.EnumerateIsolated())
                entries.Add(new Candidate(entry.Key,entry.Value,Envelope(entry.Value)));
            foreach(var entry in layout.EnumerateNodes())
                if(entry.Patch!=null)entries.Add(new Candidate(entry.Key,entry.Patch,Envelope(entry.Patch)));
            return entries.ToArray();
        }
        private bool Conflict(long id,JunctionPatch patch,IReadOnlyList<PhysicalRoad> roads,ref Candidate[] candidates,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            // Descarte por contorno antes de testar os triângulos do anel.
            var ring=layout.CircleAt(id);
            double finish=ring==null?0:ring.TotalWidth-ring.Width-ring.CurbWidth;
            var extent=Envelope(patch,finish);
            var nearby=new List<PhysicalRoad>();
            foreach(var road in roads)
                if(extent.Meets(Bounds.Of(road.Path)))nearby.Add(road);
            var neighbors=new List<Cell>();
            candidates??=Candidates();
            foreach(var other in candidates)
                if(other.Id!=id && extent.Meets(other.Box))
                    foreach(var tri in other.Patch.Faces)neighbors.Add(new Cell(tri.A.P,tri.B.P,tri.C.P,tri.C.P));
            foreach(var face in patch.Faces)
            {
                var a=new Cell(face.A.P,face.B.P,face.C.P,face.C.P);
                foreach(var road in nearby)
                {
                    // Sections já exclui a boca da junção usando Trim. Uma
                    // curva incidente ainda pode voltar a invadir o anel.
                    foreach(var b in Cells(road))
                        if(a.Box.Meets(b.Box) && Clip(a,b,out var p))
                        {diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.FootprintOverlap,p,id,road.Id);return true;}
                }
                foreach(var b in neighbors)
                    if(a.Box.Meets(b.Box) && Clip(a,b,out var p))
                    {diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.FootprintOverlap,p,id);return true;}
            }
            return false;
        }

        public bool Intersects(PhysicalRoad first,PhysicalRoad second,out SpatialDiagnostic diagnostic)
        {
            diagnostic=default;
            if(!Bounds.Of(first.Path).Meets(Bounds.Of(second.Path)))return false;
            var a=Cells(first);var b=Cells(second);
            foreach(var x in a)
                foreach(var y in b)
                    if(x.Box.Meets(y.Box) && Clip(x,y,out var p))
                    {
                        diagnostic=new SpatialDiagnostic(
                            SpatialDiagnosticKind.FootprintOverlap,p,0,first.Id,second.Id);
                        return true;
                    }
            return false;
        }
    }
}
