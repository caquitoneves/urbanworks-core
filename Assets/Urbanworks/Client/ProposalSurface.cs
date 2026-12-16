using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private readonly HashSet<(bool,long)> masked=new HashSet<(bool,long)>();
        private Mesh approaches;
        private int ready,unsupported,shortArms;

        private void RenderProposal()
        {
            preview.Clear();masked.Clear();
            ready=unsupported=shortArms=0;
            if(proposal==null)return;
            var layout=proposal.PreviewLayout;
            var draft=new StripBuffers();
            var surrounding=new StripBuffers();
            MarkingArcPlan plan=null;
            foreach(var removed in proposal.RemovedRoads)masked.Add((false,removed.Id));
            foreach(var r in proposal.After)
            {
                masked.Add((false,r.Id));
                draft.AppendRoad(r,sections[r.ProfileId],layout,true);
            }
            void Visit(long node)
            {
                if(!masked.Add((true,node)))return;
                var arms=layout.ArmsAt(node);
                if(arms==null)return;
                if(arms[0].Patch!=null)draft.AppendPatch(arms[0].Patch,true);
                foreach(var arm in arms)
                {
                    var r=arm.Road;
                    if(masked.Add((false,r.Id)))
                    {
                        plan??=new MarkingArcPlan(layout,id=>sections[id],markings,arcPlan);
                        surrounding.AppendRoad(r,sections[r.ProfileId],layout,false,plan.Chains,plan.At((false,r.Id)));
                    }
                    switch(layout.Status(r.Id,arm.Start))
                    {
                        case CrossingStatus.NotJunction:break;
                        case CrossingStatus.Ready:ready++;break;
                        case CrossingStatus.TooShort:shortArms++;break;
                        default:unsupported++;break;
                    }
                }
            }
            foreach(var r in proposal.After){Visit(r.StartId);Visit(r.EndId);}
            foreach(var removed in proposal.RemovedRoads){Visit(removed.StartId);Visit(removed.EndId);}
            foreach(var pair in book.Layout.Isolated)
                if(layout.CircleAt(pair.Key)!=book.Layout.CircleAt(pair.Key) || !layout.Isolated.ContainsKey(pair.Key))
                    masked.Add((true,pair.Key));
            foreach(var pair in layout.Isolated)
                if(layout.CircleAt(pair.Key)!=book.Layout.CircleAt(pair.Key) || !book.Layout.Isolated.ContainsKey(pair.Key))
                {
                    masked.Add((true,pair.Key));
                    draft.AppendPatch(pair.Value,true);
                }
            draft.Apply(preview);
            if(!approaches)approaches=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            surrounding.Apply(approaches);
        }

        private void CrossingFeedback()
        {
            if(proposal==null || ready+shortArms+unsupported==0)return;
            var color=GUI.contentColor;
            string label=L("Crosswalks ","Travessias ")+ready;
            if(shortArms+unsupported>0)
            {
                GUI.contentColor=RelationTint;
                if(shortArms>0)label+=L(" · short approach "," · sem espaço ")+shortArms;
                if(unsupported>0)label+=L(" · incompatible "," · incompatíveis ")+unsupported;
            }
            DimensionPill(new Vector2(Screen.width*.5f,92),label,Vector2.zero);
            GUI.contentColor=color;
        }
    }
}
