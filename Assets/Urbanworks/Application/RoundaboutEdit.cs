using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public Change RemoveArcs(IEnumerable<(long node,long arc)> selection,out string error)
        {
            error="Seleção inválida";
            var rings=new Dictionary<long,Roundabout>(Layout.Rings);
            var roadsById=new SortedDictionary<long,PhysicalRoad>();
            bool changed=false;
            foreach(var (node,arc) in selection)
            {
                if(!rings.TryGetValue(node,out var ring) || !ring.Graph.Arcs.ContainsKey(arc))return null;
                var graph=ring.Graph.Without(arc);
                foreach(var port in graph.Ports)
                    if(graph.Incidence(port.Value)==0 && (ring.Graph.Incidence(port.Value)>0 || graph.Arcs.Count==0))
                    {error="O corte isolaria o acesso da via #"+port.Key+".";return null;}
                if(graph.Arcs.Count==0)rings.Remove(node);
                else rings[node]=ring.WithGraph(graph);
                var arms=Layout.ArmsAt(node);
                if(arms!=null)foreach(var arm in arms)roadsById[arm.Road.Id]=arm.Road;
                changed=true;
            }
            if(!changed)return null;
            var affected=new List<PhysicalRoad>(roadsById.Values).ToArray();
            return CheckedChange(affected,affected,nextNode,out error,0,out _,null,rings);
        }

        public long RimAt(Point cursor,double tolerance,out Point contact)
        {
            long id=0;
            contact=cursor;
            foreach(var pair in RingsNear(cursor,tolerance))
            {
                var ring=pair.Value;
                var center=ring.Center.Value;
                var offset=cursor-center;
                double d=offset.Length,miss=Math.Abs(d-ring.Outer);
                double angle=Math.Atan2(offset.Z,offset.X);
                double radius=ring.Outer;
                if(Math.Abs(d-ring.Radius)<miss && ring.Graph.NodeAt(angle,1e-6/ring.Radius)!=0)
                {radius=ring.Radius;miss=Math.Abs(d-radius);}
                if(!ring.Present(angle) || d<1e-6 || miss>tolerance || (id!=0 && miss==tolerance && pair.Key>id))continue;
                tolerance=miss;id=pair.Key;
                contact=center+offset*(radius/d);
            }
            return id;
        }

        // O prolongamento geométrico usa o centro. A Bézier passa pelo ponto escolhido
        // no anel e o recorte da junção resolve a concordância com o meio-fio.
        public Change FromRim(long id,string profile,Alignment visible,bool atStart,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            if(!ExtendToRing(id,visible,atStart,out var path,out error))return null;
            return Propose(profile,path,out error,out diagnostic);
        }

        private bool ExtendToRing(long id,Alignment visible,bool atStart,out Alignment path,out string error)
        {
            path=null;
            error="Aponte a via para fora da rotatória.";
            var circle=Layout.CircleAt(id);
            if(circle==null || visible==null)return false;
            var center=circle.Center.Value;
            var edge=atStart?visible.Start:visible.End;
            var far=atStart?visible.End:visible.Start;
            var radial=edge-center;
            // Um clique no nó escolhe sua direção. A extensão física atravessa
            // a boca externa nessa direção para preservar o vínculo de acesso.
            double angle=Math.Atan2(radial.Z,radial.X);
            if(Math.Abs(radial.Length-circle.Radius)<=1e-6 && circle.Graph.NodeAt(angle,1e-6/circle.Radius)!=0)
                radial*=circle.Outer/radial.Length;
            if(!circle.Present(angle) || Math.Abs(radial.Length-circle.Outer)>1e-5 || radial.Dot(visible.Control-edge)<=0)return false;
            double t=circle.Outer/(circle.Outer+2*(visible.Control-edge).Length);
            var control=center+(radial-(far-center)*(t*t))*(.5/(t*(1-t)));
            return Alignment.TryCreate(atStart?center:far,control,atStart?far:center,visible.Width,visible.Grade,out path,out error);
        }

        // Pontas livres são substituídas pelo centro apenas na proposta. Os
        // braços já conectados preservam o nó, mesmo ao ajustar o raio.
        public Change EditRing(long node,Point center,Roundabout ring,IEnumerable<long> tips,
            IReadOnlyDictionary<long,double> angles,out string error)
        {
            error="Escolha um nó ou pelo menos três pontas livres.";
            if(!center.Finite || (node!=0 && !ends.ContainsKey(node) && Layout.CircleAt(node)==null))return null;
            long next=nextNode;
            var selected=new SortedDictionary<long,long>();
            if(node==0)
            {
                if(ring==null)return null;
                var axis=FindAxis(center,1e-6,false,out _);
                if(axis!=null)return Split(axis.Id,center,out error,out _,ring);
                node=next++;
            }
            else if(!ends.ContainsKey(node))center=Layout.CircleAt(node).Center.Value;
            else
            {
                center=ends[node].Point;
                foreach(long id in ends[node].Arms)selected.Add(id,node);
            }
            if(tips!=null)foreach(long tip in tips)
            {
                if(!ends.TryGetValue(tip,out var endpoint) || endpoint.Arms.Count!=1 || tip==node)return null;
                foreach(long id in endpoint.Arms)if(!selected.TryAdd(id,tip))return null;
            }
            var before=new List<PhysicalRoad>();var after=new List<PhysicalRoad>();
            foreach(var item in selected)
            {
                var r=Road(item.Key);
                before.Add(r);
                var path=r.Path;
                bool start=r.StartId==item.Value;
                bool rotate=angles!=null && angles.ContainsKey(r.Id);
                if(!rotate && item.Value==node){after.Add(r);continue;}
                if(!rotate)
                {
                    if(!r.MoveEndpoint(item.Value,center,out path,out error))return null;
                }
                else
                {
                    double angle=angles[r.Id];
                    var far=start?path.End:path.Start;
                    var h=center+new Point(Math.Cos(angle),Math.Sin(angle))*((far-center).Length*.5);
                    if(!Alignment.TryCreate(start?center:far,h,start?far:center,path.Width,path.Grade,out path,out error))return null;
                }
                var ids=Allocate(path,start?node:r.StartId,start?r.EndId:node,ref next,r);
                after.Add(new PhysicalRoad(r.Id,r.ProfileId,path,ids));
            }
            error="O acesso criaria outro cruzamento. Reposicione a entrada.";
            for(int i=0;i<after.Count;i++)
            {
                if(after[i]==before[i])continue;
                foreach(var other in roads)
                    if(!selected.ContainsKey(other.Id) && NewContact(after[i],other,out _))return null;
                for(int j=0;j<after.Count;j++)
                    if(j!=i && NewContact(after[i],after[j],out _))return null;
            }
            var rings=new Dictionary<long,Roundabout>(Layout.Rings);
            if(ring==null){if(!rings.Remove(node))return null;}
            else rings[node]=ring.Located(center);
            return CheckedChange(before.ToArray(),after.ToArray(),next,out error,0,out _,null,rings);
        }
    }
}
