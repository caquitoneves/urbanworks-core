using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Recortes derivados. O eixo e as estações persistidas continuam inteiros.
    public sealed partial class JunctionLayout
    {
        public sealed class Arm
        {
            internal Band[] Bands;
            internal RoadSection Section;
            public JunctionPatch Patch {get;internal set;}
            public PhysicalRoad Road {get;}
            public bool Start {get;}
            public Point Origin=>Start?Road.Path.Start:Road.Path.End;
            public double Angle {get;}
            public double Trim {get;internal set;}
            public double Station=>Start?Trim:Road.Path.Length-Trim;
            public Arm(PhysicalRoad road,bool start)
            {
                Road=road;Start=start;
                var d=road.Outward(start?road.StartId:road.EndId);
                Angle=Math.Atan2(d.Z,d.X);
            }
            public double GapTo(Arm other)
            {
                double gap=other.Angle-Angle;
                return gap<0?gap+2*Math.PI:gap;
            }
        }

        private readonly Dictionary<long,List<Arm>> groups=new Dictionary<long,List<Arm>>();
        private readonly Dictionary<(long,bool),Arm> ends=new Dictionary<(long,bool),Arm>();
        public IEnumerable<IReadOnlyList<Arm>> Groups=>groups.Values;
        public double Trim(long road,bool start)=>ends[(road,start)].Trim;
        public bool HasOuterSidewalk(long road,bool left)
        {
            var bands=ends[(road,true)].Bands;
            return bands[left?0:bands.Length-1].kind=="Sidewalk";
        }

        public static (Point left,Point right,double distance) Section(Alignment path,double distance)
        {
            double t=path.ParameterAtDistance(distance);
            var p=path.At(t);
            var offset=path.TangentAt(t).Left*(path.Width*.5);
            return (p+offset,p-offset,distance);
        }

        // Compartilhado entre o recorte físico e a malha da Unity.
        public static void FillSections(Alignment path,double startTrim,double endTrim,
            List<(Point left,Point right,double distance)> rows)
        {
            rows.Clear();
            double last=path.Length-endTrim;
            rows.Add(Section(path,startTrim));
            for(int k=1;k<path.Axis.Count-1;k++)
                if(path.Distances[k]>startTrim && path.Distances[k]<last)
                    rows.Add((path.LeftEdge[k],path.RightEdge[k],path.Distances[k]));
            rows.Add(Section(path,last));
        }

        public static bool Straight(Alignment path)=>
            Math.Abs((path.End-path.Start).Dot(path.TangentAt(0).Left))<1e-7;

        public IReadOnlyDictionary<long,Roundabout> Rings {get;private set;}
        private readonly Dictionary<long,JunctionPatch> isolated=new Dictionary<long,JunctionPatch>();
        public IReadOnlyDictionary<long,JunctionPatch> Isolated=>isolated;
        public JunctionPatch RingPatch(long id)=>isolated.TryGetValue(id,out var patch)?patch:groups[id][0].Patch;
        public JunctionPatch PatchAt(long id)=>isolated.TryGetValue(id,out var patch)?patch:
            groups.TryGetValue(id,out var arms)?arms[0].Patch:null;

        public Roundabout CircleAt(long node)=>Rings.TryGetValue(node,out var ring)?ring:null;
        public int Rebuilt {get;private set;}
        public long BuildTicks {get;private set;}
        public IEnumerable<KeyValuePair<long,List<Arm>>> Nodes=>groups;
        // Percurso interno por valor, na ordem dos dicionários. O cursor de nós só entrega a peça.
        internal NodeEnumerable EnumerateNodes()=>new NodeEnumerable(groups);
        internal IsolatedEnumerable EnumerateIsolated()=>new IsolatedEnumerable(isolated);
        internal readonly struct NodeEnumerable
        {
            private readonly Dictionary<long,List<Arm>> source;
            internal NodeEnumerable(Dictionary<long,List<Arm>> source)=>this.source=source;
            public NodeEnumerator GetEnumerator()=>new NodeEnumerator(source.GetEnumerator());
        }
        internal struct NodeEnumerator
        {
            private Dictionary<long,List<Arm>>.Enumerator cursor;
            internal NodeEnumerator(Dictionary<long,List<Arm>>.Enumerator cursor)=>this.cursor=cursor;
            public (long Key,JunctionPatch Patch) Current
            {
                get
                {
                    var entry=cursor.Current;
                    return (entry.Key,entry.Value[0].Patch);
                }
            }
            public bool MoveNext()=>cursor.MoveNext();
        }
        internal readonly struct IsolatedEnumerable
        {
            private readonly Dictionary<long,JunctionPatch> source;
            internal IsolatedEnumerable(Dictionary<long,JunctionPatch> source)=>this.source=source;
            public Dictionary<long,JunctionPatch>.Enumerator GetEnumerator()=>source.GetEnumerator();
        }

        private bool Reuse(long node,List<Arm> arms,JunctionLayout previous)
        {
            if(previous==null || CircleAt(node)!=previous.CircleAt(node) || !previous.groups.TryGetValue(node,out var old) || old.Count!=arms.Count)return false;
            foreach(var a in arms)
                if(!previous.ends.TryGetValue((a.Road.Id,a.Start),out var cached) || cached.Road!=a.Road)return false;
            groups[node]=old;
            foreach(var a in old)ends[(a.Road.Id,a.Start)]=a;
            return true;
        }

        private static bool Compatible(Arm a,Arm b)
        {
            if(a.Bands.Length!=b.Bands.Length)return false;
            bool reversed=a.Start==b.Start;
            for(int i=0;i<a.Bands.Length;i++)
            {
                var x=a.Bands[i];var y=b.Bands[reversed?b.Bands.Length-1-i:i];
                string dir=y.direction;
                if(reversed && dir=="Forward")dir="Backward";
                else if(reversed && dir=="Backward")dir="Forward";
                if(x.kind!=y.kind || Math.Abs(x.width-y.width)>1e-6 || x.direction!=dir)return false;
            }
            return true;
        }

        private void Add(PhysicalRoad road,bool start)
        {
            long id=start?road.StartId:road.EndId;
            if(!groups.TryGetValue(id,out var arms))groups.Add(id,arms=new List<Arm>());
            var arm=new Arm(road,start);
            arms.Add(arm);
            ends.Add((road.Id,start),arm);
        }

        public static bool TryPlan(IReadOnlyList<PhysicalRoad> roads,out JunctionLayout layout,out string error,
            IReadOnlyDictionary<string,Band[]> profiles=null,JunctionLayout previous=null,CrosswalkProfile rules=null,IReadOnlyDictionary<long,Roundabout> rings=null)
            =>TryPlan(roads,out layout,out error,out _,profiles,previous,rules,rings);

        public static bool TryPlan(IReadOnlyList<PhysicalRoad> roads,out JunctionLayout layout,out string error,
            out SpatialDiagnostic? diagnostic,IReadOnlyDictionary<string,Band[]> profiles=null,JunctionLayout previous=null,CrosswalkProfile rules=null,IReadOnlyDictionary<long,Roundabout> rings=null)
        {
            layout=null;error="";diagnostic=null;
            var plan=new JunctionLayout{Rules=rules??previous?.Rules??CrosswalkProfile.Default};
            var specs=new Dictionary<long,Roundabout>(rings??previous?.Rings??new Dictionary<long,Roundabout>());
            plan.Rings=specs;
            foreach(var road in roads){plan.Add(road,true);plan.Add(road,false);}
            foreach(var id in new List<long>(specs.Keys))
            {
                var spec=specs[id];
                if(plan.groups.TryGetValue(id,out var joint))
                {
                    var center=joint[0].Origin;
                    if(!spec.Center.HasValue || (center-spec.Center.Value).Length>0)specs[id]=spec.Located(center);
                    continue;
                }
                if(!spec.Center.HasValue || !spec.Center.Value.Finite){error="Centro inválido";return false;}
                if(previous!=null && previous.CircleAt(id)==spec && previous.isolated.TryGetValue(id,out var cached))
                    plan.isolated[id]=cached;
                else
                {
                    if(!JunctionPatch.Circle(new List<Arm>(),spec,out var disk,out error))return false;
                    plan.isolated[id]=disk;
                }
            }
            var timer=System.Diagnostics.Stopwatch.StartNew();
            foreach(long node in new List<long>(plan.groups.Keys))
            {
                var arms=plan.groups[node];
                if(plan.Reuse(node,arms,previous))continue;
                foreach(var arm in arms)
                {
                    if(profiles==null)arm.Bands=new[]{new Band{kind="TravelLane",width=arm.Road.Path.Width}};
                    else if(!profiles.TryGetValue(arm.Road.ProfileId,out arm.Bands) || arm.Bands==null)
                    {error="Perfil ausente";return false;}
                    if(!RoadSection.TryCreate(arm.Bands,arm.Road.Path.Width,out arm.Section,out error))return false;
                }
                if(arms.Count<2 && plan.CircleAt(node)==null)continue;
                plan.Rebuilt++;
                arms.Sort((a,b)=>a.Angle.CompareTo(b.Angle));
                if(plan.CircleAt(node) is Roundabout circle)
                {
                    if(!JunctionPatch.Circle(arms,circle,out var disk,out error))
                    {
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.InvalidJunction,arms[0].Origin,node);
                        return false;
                    }
                    foreach(var arm in arms)arm.Patch=disk;
                    continue;
                }
                for(int i=0;i<arms.Count;i++)
                {
                    var a=arms[i];var b=arms[(i+1)%arms.Count];
                    double gap=a.GapTo(b);
                    if(gap<1e-7)
                    {
                        error="Saída já ocupada";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,
                            a.Origin,node,a.Road.Id,b.Road.Id);
                        return false;
                    }
                    if(gap>=Math.PI-1e-8)continue;
                    // Interseção das duas bordas externas. A reserva para arredondar
                    // a esquina pertence ao nó e não muda a largura de nenhum braço.
                    double wa=a.Road.Path.Width*.5,wb=b.Road.Path.Width*.5;
                    double cos=Math.Cos(gap),sin=Math.Sin(gap);
                    double reserve=2.5;
                    double reach=Math.Max(wa,wb)/Math.Tan(gap*.5);
                    double cutA=gap>Math.PI*.75?reach:(wb+wa*cos)/sin;
                    double cutB=gap>Math.PI*.75?reach:(wa+wb*cos)/sin;
                    a.Trim=Math.Max(a.Trim,Math.Max(0,cutA)+reserve);
                    b.Trim=Math.Max(b.Trim,Math.Max(0,cutB)+reserve);

                }
                if(arms.Count==2 && arms[0].Trim==0)
                {
                    if(Compatible(arms[0],arms[1]))continue;
                    if(!JunctionPatch.Transition(arms[0],arms[1],out var taper,out var failure))
                    {
                        error=failure==SpatialDiagnosticKind.ProfileDiscontinuity?
                            "Sentidos incompatíveis para transição em linha":
                            failure==SpatialDiagnosticKind.JunctionSpacing?
                            "Espaço insuficiente para transição de perfil":"Transição inválida. Suavize a curva.";
                        diagnostic=new SpatialDiagnostic(failure,arms[0].Origin,node,arms[0].Road.Id,arms[1].Road.Id);
                        return false;
                    }
                    arms[0].Patch=arms[1].Patch=taper;
                    continue;
                }
                foreach(var arm in arms)
                    if(arm.Trim>=arm.Road.Path.Length-.001)
                    {
                        error="Espaço insuficiente entre esquinas";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.JunctionSpacing,
                            arm.Origin,node,arm.Road.Id);
                        return false;
                    }
                if(!JunctionPatch.Build(arms,out var patch))
                {
                    error="Contorno inválido. Afaste a curva ou abra o ângulo.";
                    diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.InvalidJunction,
                        arms[0].Origin,node,arms[0].Road.Id,arms[1].Road.Id);
                    return false;
                }
                foreach(var arm in arms)arm.Patch=patch;
            }
            foreach(var road in roads)
                if(plan.Trim(road.Id,true)+plan.Trim(road.Id,false)>road.Path.Length+1e-6)
                {
                    error="Espaço insuficiente entre esquinas";
                    diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.JunctionSpacing,
                        road.Path.At(.5),0,road.Id);
                    return false;
                }
            foreach(var road in roads)plan.PlanCrossings(road,previous);
            if(new RoadFootprint(plan).PatchConflict(roads,out diagnostic))
            {
                error=plan.CircleAt(diagnostic.Value.NodeId)!=null?
                    "A rotatória invade outra superfície. Reduza o raio ou afaste as vias.":
                    "A transição invade outra superfície. Afaste as vias.";
                return false;
            }
            plan.BuildTicks=timer.ElapsedTicks;
            layout=plan;
            return true;
        }
    }
}
