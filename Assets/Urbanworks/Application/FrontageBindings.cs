using System;
using System.Collections.Generic;

namespace Urbanworks.Application
{
    // A frontage is partitioned into bands. An ambiguous band may have several
    // mutually exclusive road IDs, with identical limits and deterministic order.
    internal static class FrontageBindings
    {
        internal static bool Compatible(FrontageSupport a,FrontageSupport b)=>
            a.RoadId==b.RoadId && a.HasContact==b.HasContact && a.Ambiguous==b.Ambiguous;

        internal static IReadOnlyList<FrontageSupport> Normalize(List<FrontageSupport> input)
        {
            var cuts=new SortedSet<double>();
            foreach(var span in input){cuts.Add(span.Start);cuts.Add(span.End);}
            input.Sort((a,b)=>a.Start.CompareTo(b.Start));
            var active=new List<FrontageSupport>();
            var result=new List<FrontageSupport>();
            var ids=new SortedSet<long>();
            double start=0;
            int next=0,previousBand=0,previousCount=0;
            foreach(double end in cuts)
            {
                if(end>start)
                {
                    active.RemoveAll(span=>span.End<=start);
                    while(next<input.Count && input[next].Start<=start)active.Add(input[next++]);
                    if(active.Count>0)
                    {
                        ids.Clear();
                        var first=active[0];
                        bool ambiguous=first.Ambiguous;
                        foreach(var span in active)
                        {
                            ids.Add(span.RoadId);
                            ambiguous|=!Compatible(first,span);
                        }
                        bool extend=previousCount==ids.Count && result[previousBand].End==start;
                        int i=previousBand;
                        if(extend)foreach(long id in ids)
                        {
                            var prior=result[i++];
                            if(prior.RoadId!=id || prior.Ambiguous!=ambiguous){extend=false;break;}
                        }
                        if(extend)
                        {
                            i=previousBand;
                            foreach(long id in ids)
                            {
                                var prior=result[i];
                                result[i++]=new FrontageSupport(prior.Start,end,id,ambiguous:ambiguous);
                            }
                        }
                        else
                        {
                            previousBand=result.Count;previousCount=ids.Count;
                            foreach(long id in ids)result.Add(new FrontageSupport(start,end,id,ambiguous:ambiguous));
                        }
                    }
                }
                start=end;
            }
            return result.AsReadOnly();
        }

        internal static bool IsCanonical(IReadOnlyList<FrontageSupport> spans,double start,double end)
        {
            int previous=0,previousCount=0;
            for(int i=0;i<spans.Count;)
            {
                var first=spans[i];
                if(first.Start!=start || first.End<=start || first.End>end)return false;
                int next=i+1;
                while(next<spans.Count && spans[next].Start==start)
                {
                    var span=spans[next];
                    if(!first.Ambiguous || !span.Ambiguous || span.End!=first.End ||
                        span.RoadId<=spans[next-1].RoadId)return false;
                    next++;
                }
                int count=next-i;
                if(count==previousCount && first.Ambiguous==spans[previous].Ambiguous)
                {
                    bool equal=true;
                    for(int j=0;j<count && equal;j++)equal=spans[previous+j].RoadId==spans[i+j].RoadId;
                    if(equal)return false;
                }
                start=first.End;
                previous=i;previousCount=count;i=next;
            }
            return start==end;
        }
    }
}
