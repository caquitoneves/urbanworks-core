using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        // Janela conservadora da sessão. Só filtra candidatos, nunca a validação.
        private long windowRevision=-1;
        private Point windowCenter;
        private readonly List<PhysicalRoad> localRoads=new List<PhysicalRoad>();
        private readonly List<KeyValuePair<long,Junction>> localNodes=new List<KeyValuePair<long,Junction>>();
        private readonly List<KeyValuePair<long,Roundabout>> localRings=new List<KeyValuePair<long,Roundabout>>();
        public IEnumerable<KeyValuePair<long,Roundabout>> RingsNear(Point p,double radius)
        {
            if(radius>Reach || !p.Finite)return Layout.Rings;
            RefreshWindow(p);
            return localRings;
        }
        private const double Reach=200,Margin=48;

        private void RefreshWindow(Point p)
        {
            if(windowRevision==Revision && (windowCenter-p).Length<=Margin)return;
            windowRevision=Revision;windowCenter=p;
            localRoads.Clear();localNodes.Clear();localRings.Clear();
            foreach(var pair in Layout.Rings)
                if((pair.Value.Center.Value-p).Length<=pair.Value.Outer+Reach+Margin)localRings.Add(pair);
            foreach(var road in roads)
                if(AlignmentGuides.MayBeNear(road.Path,p,Reach+Margin+road.Path.Width*.5))
                    localRoads.Add(road);
            foreach(var node in ends)
                if((node.Value.Point-p).Length<=Reach+Margin)localNodes.Add(node);
        }

        public IReadOnlyList<PhysicalRoad> RoadsNear(Point p,double radius)
        {
            if(radius>Reach || !p.Finite)return roads;
            RefreshWindow(p);
            return localRoads;
        }

        private IEnumerable<KeyValuePair<long,Junction>> NodesNear(Point p,double radius)
        {
            if(radius>Reach || !p.Finite)return ends;
            RefreshWindow(p);
            return localNodes;
        }
    }
}
