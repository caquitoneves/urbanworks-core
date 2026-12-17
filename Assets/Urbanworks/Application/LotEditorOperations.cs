using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public LotChange DefineLot(long id,LotDefinition definition,long revision,out LotDiagnostic diagnostic)
        {
            if(revision!=Revision){diagnostic=new LotDiagnostic(LotRefusal.StaleProposal,id);return null;}
            if(!Lots.TryGet(id,out var lot)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,id);return null;}
            if(lot.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,id);return null;}
            var assessment=Lots.Assessment(id);
            if(definition.Lifecycle==LotLifecycle.Unassigned ||
                (definition.IsLocked && assessment.BuildableRegion?.IsEmpty!=false))
            {
                diagnostic=new LotDiagnostic(LotRefusal.InvalidDefinition,id);
                return null;
            }
            return AssessLots(LotChangeKind.Define,new[]{lot},new[]{new Lot(id,lot.Boundary,definition)},
                Lots.NextLotId,out diagnostic,approved:assessment.Frontages);
        }

        public LotChange PreviewLotMerge(IReadOnlyList<long> ids,out LotDiagnostic diagnostic)
        {
            var region=PlanarRegion.Empty;
            foreach(var id in ids)
            {
                if(!Lots.TryGet(id,out var lot)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,id);return null;}
                region=PolygonOps.Union(region,PlanarRegion.Of(lot.Boundary));
            }
            if(region.PartCount!=1 || region[0].HoleCount!=0 ||
                !LotPolygon.TryCreate(region[0].Outer,out var polygon,out _,out _))
            {
                diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch);
                return null;
            }
            return MergeLots(ids,polygon,out diagnostic);
        }

        public LotChange PreviewLotCut(long id,Point a,Point b,out LotDiagnostic diagnostic)
        {
            if(!Lots.TryGet(id,out var lot)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,id);return null;}
            var vector=b-a;
            double length=vector.Length;
            if(length<LotPolygon.MinEdgeLength || !Point.IsFinite(length))
            {diagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,id);return null;}
            var direction=vector*(1/length);
            double extent=1;
            foreach(var vertex in lot.Boundary.Vertices)extent=Math.Max(extent,(vertex-a).Length+1);
            var reach=direction*extent;
            var side=reach.Left*2;
            if(!LotPolygon.TryCreate(new[]{a-reach,a+reach,a+reach+side,a-reach+side},out var mask,out _,out _)
                || !TryPartition(lot,mask,out var pieces,out int inside) || inside==0 || inside==pieces.Count)
            {diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,id);return null;}
            return SplitLot(id,pieces,out diagnostic);
        }

        public LotChange PreviewPaintLots(LotDefinition definition,LotPolygon mask,long target,out LotDiagnostic diagnostic)
        {
            diagnostic=new LotDiagnostic(LotRefusal.InvalidDefinition,target);
            if(definition.Lifecycle!=LotLifecycle.PreConstruction)return null;
            long next=Lots.NextLotId;
            var removed=new List<Lot>();
            var added=new List<Lot>();
            var results=new List<LotAssessmentChange>();
            foreach(var lot in Lots.All)
            {
                if(mask==null && lot.Id!=target)continue;
                List<LotPolygon> pieces=null;
                int inside=0;
                if(mask!=null)
                {
                    if(!TryPartition(lot,mask,out pieces,out inside))
                    {diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,lot.Id);return null;}
                    if(inside==0)continue;
                }
                if(lot.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lot.Id);return null;}
                LotChange plan;
                if(pieces==null || inside==pieces.Count)
                {
                    plan=AssessLots(LotChangeKind.Paint,new[]{lot},new[]{new Lot(lot.Id,lot.Boundary,definition)},
                        next,out diagnostic,approved:Lots.Assessment(lot.Id).Frontages);
                }
                else
                {
                    if(SplitLot(lot.Id,pieces,out diagnostic)==null)return null;
                    var successors=new Lot[pieces.Count];
                    for(int i=0;i<pieces.Count;i++)
                        successors[i]=new Lot(next++,pieces[i],i<inside?definition:lot.Definition);
                    plan=AssessLots(LotChangeKind.Paint,new[]{lot},successors,next,out diagnostic);
                }
                if(plan==null)return null;
                removed.Add(lot);
                added.AddRange(plan.Added);
                results.AddRange(plan.Assessments);
            }
            if(removed.Count==0){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,target);return null;}
            return new LotChange(this,LotChangeKind.Paint,removed.ToArray(),added.ToArray(),next,results.AsReadOnly());
        }

        private static bool TryPartition(Lot lot,LotPolygon mask,out List<LotPolygon> pieces,out int inside)
        {
            pieces=new List<LotPolygon>();
            inside=0;
            var region=PlanarRegion.Of(lot.Boundary);
            var stencil=PlanarRegion.Of(mask);
            var painted=PolygonOps.Intersection(region,stencil);
            if(painted.IsEmpty)return true;
            if(!Append(painted,pieces))return false;
            inside=pieces.Count;
            return Append(PolygonOps.Difference(region,stencil),pieces);

            static bool Append(PlanarRegion source,List<LotPolygon> result)
            {
                for(int i=0;i<source.PartCount;i++)
                {
                    var piece=source[i];
                    if(piece.HoleCount!=0 || !LotPolygon.TryCreate(piece.Outer,out var boundary,out _,out _))return false;
                    result.Add(boundary);
                }
                return true;
            }
        }
    }
}
