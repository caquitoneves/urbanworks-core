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

        internal LotBook(){}

        public int Count=>lots.Count;
        // Next identifier to be issued. Only a commit advances it; Undo never returns identifiers.
        public long NextLotId {get;internal set;}=1;
        public bool TryGet(long id,out Lot lot)=>lots.TryGetValue(id,out lot);
        public IEnumerable<Lot> All=>lots.Values;

        internal void Apply(LotChange change,bool forward)
        {
            var leaving=forward?change.Removed:change.Added;
            var arriving=forward?change.Added:change.Removed;
            foreach(var lot in leaving)
                if(!lots.Remove(lot.Id))throw new InvalidOperationException("Lot history out of step: missing lot "+lot.Id);
            foreach(var lot in arriving)lots.Add(lot.Id,lot);
        }
    }

    public enum LotChangeKind {Create,Reshape,Delete,Split,Merge}

    // A proposed or committed lot command. Removed and Added hold whole lots, so Undo and Redo
    // restore them exactly without recomputation. Predecessors and successors give the lineage of
    // the transformation within the session (ADR 0010 §6); it is not persisted yet.
    public sealed class LotChange
    {
        internal readonly Sketchbook Owner;
        internal readonly long Version;
        private readonly Lot[] removed,added;

        internal LotChange(Sketchbook owner,LotChangeKind kind,Lot[] removed,Lot[] added,long nextLotId)
        {
            Owner=owner;Version=owner.Revision;Kind=kind;
            this.removed=removed;this.added=added;NextLotId=nextLotId;
        }

        public LotChangeKind Kind {get;}
        public IReadOnlyList<Lot> Removed=>Array.AsReadOnly(removed);
        public IReadOnlyList<Lot> Added=>Array.AsReadOnly(added);
        internal long NextLotId {get;}

        public IReadOnlyList<long> Predecessors
        {
            get{var ids=new long[removed.Length];for(int i=0;i<ids.Length;i++)ids[i]=removed[i].Id;return ids;}
        }
        public IReadOnlyList<long> Successors
        {
            get{var ids=new long[added.Length];for(int i=0;i<ids.Length;i++)ids[i]=added[i].Id;return ids;}
        }
    }

    public enum LotRefusal {None,UnknownLot,InvalidBoundary,Overlap,TooFewPieces,PiecesDoNotMatch,DuplicateLot}

    public readonly struct LotDiagnostic
    {
        public readonly LotRefusal Refusal;
        public readonly long LotId,OtherLotId;
        public readonly LotPolygonFault Fault;
        public LotDiagnostic(LotRefusal refusal,long lotId=0,long otherLotId=0,LotPolygonFault fault=LotPolygonFault.None)
        {Refusal=refusal;LotId=lotId;OtherLotId=otherLotId;Fault=fault;}
    }
}
