using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Lots of the city, ordered by LotId. Read-only to callers: every change goes through a lot
    // command of the Sketchbook, which records it in the shared history (ADR 0010 §1 and §6).
    public sealed class LotBook
    {
        private readonly SortedDictionary<long,Lot> lots=new SortedDictionary<long,Lot>();
        private readonly SortedDictionary<long,LotAssessment> assessments=new SortedDictionary<long,LotAssessment>();
        internal readonly LotCandidates CandidateLookup=new LotCandidates();

        internal LotBook(){}

        public int Count=>lots.Count;
        // Next identifier to be issued. Only a commit advances it; Undo never returns identifiers.
        public long NextLotId {get;internal set;}=1;
        public bool TryGet(long id,out Lot lot)=>lots.TryGetValue(id,out lot);
        public IEnumerable<Lot> All=>lots.Values;
        public LotAssessment Assessment(long lotId)=>assessments.TryGetValue(lotId,out var value)?value:null;

        internal void Restore(Lot lot,LotAssessment assessment)
        {
            lots.Add(lot.Id,lot);
            Apply(new[]{new LotAssessmentChange(null,assessment)},true);
        }

        internal void Apply(IReadOnlyList<LotAssessmentChange> changes,bool forward)
        {
            foreach(var change in changes)
            {
                var before=forward?change.Before:change.After;
                var after=forward?change.After:change.Before;
                var boundary=after==null?null:lots[after.LotId].Boundary;
                if(after==null)assessments.Remove(change.LotId);
                else assessments[change.LotId]=after;
                CandidateLookup.Update(change.LotId,boundary,before?.Roads??Array.Empty<long>(),
                    before?.Junctions??Array.Empty<long>(),after?.Roads??Array.Empty<long>(),
                    after?.Junctions??Array.Empty<long>());
            }
        }

        internal void Apply(LotChange change,bool forward)
        {
            var leaving=forward?change.Removed:change.Added;
            var arriving=forward?change.Added:change.Removed;
            foreach(var lot in leaving)
                if(!lots.Remove(lot.Id))throw new InvalidOperationException("Lot history out of step: missing lot "+lot.Id);
            foreach(var lot in arriving)lots.Add(lot.Id,lot);
        }
    }

    public enum LotChangeKind {Create,Reshape,Delete,Split,Merge,AcceptFrontage,Define,Paint}

    // A proposed or committed lot command. Removed and Added hold whole lots, so Undo and Redo
    // restore them exactly without recomputation. Predecessors and successors give the lineage of
    // the transformation within the session (ADR 0010 §6); it is not persisted yet.
    public sealed class LotChange
    {
        internal readonly Sketchbook Owner;
        internal readonly long Version;
        private readonly Lot[] removed,added;

        internal LotChange(Sketchbook owner,LotChangeKind kind,Lot[] removed,Lot[] added,long nextLotId,
            IReadOnlyList<LotAssessmentChange> assessments)
        {
            Owner=owner;Version=owner.Revision;Kind=kind;
            this.removed=removed;this.added=added;NextLotId=nextLotId;
            Assessments=assessments;
        }

        public LotChangeKind Kind {get;}
        public IReadOnlyList<Lot> Removed=>Array.AsReadOnly(removed);
        public IReadOnlyList<Lot> Added=>Array.AsReadOnly(added);
        internal long NextLotId {get;}
        public IReadOnlyList<LotAssessmentChange> Assessments {get;}

        public IReadOnlyList<long> Predecessors
        {
            get{var ids=new long[removed.Length];for(int i=0;i<ids.Length;i++)ids[i]=removed[i].Id;return ids;}
        }
        public IReadOnlyList<long> Successors
        {
            get{var ids=new long[added.Length];for(int i=0;i<ids.Length;i++)ids[i]=added[i].Id;return ids;}
        }
    }

    public enum LotRefusal {None,UnknownLot,InvalidBoundary,Overlap,TooFewPieces,PiecesDoNotMatch,DuplicateLot,
        RoadIntrusion,InvalidFrontage,StaleFrontage,StaleProposal,LockedLot,InvalidDefinition,IncompatibleDefinitions}

    public readonly struct LotDiagnostic
    {
        public readonly LotRefusal Refusal;
        public readonly long LotId,OtherLotId;
        public readonly LotPolygonFault Fault;
        public readonly double Area;
        public readonly Point? Location;
        public LotDiagnostic(LotRefusal refusal,long lotId=0,long otherLotId=0,LotPolygonFault fault=LotPolygonFault.None,
            double area=0,Point? location=null)
        {Refusal=refusal;LotId=lotId;OtherLotId=otherLotId;Fault=fault;Area=area;Location=location;}
    }
}
