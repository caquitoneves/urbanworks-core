using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Text.Json;
using Urbanworks.Application;
using Urbanworks.Domain;

internal static class JunctionChecks
{
    static void Assert(bool ok,string name)
    {
        if(!ok)throw new InvalidOperationException(name);
    }
    // M1: oráculo congelado do antigo DividerMarking.Stroke (removido do Domain), para provar
    // que as primitivas novas reproduzem exatamente as extensões laterais anteriores.
    private static (double From,double To) LegacyStroke(double width,double doubleGap,int placement,int index,double leftWidth,double rightWidth)
    {
        if(placement==1)return (-Math.Min(width,leftWidth),0);
        if(placement==2)return (0,Math.Min(width,rightWidth));
        double half=doubleGap>0?width+doubleGap*.5:width*.5;
        double scale=Math.Min(1,Math.Min(leftWidth,rightWidth)/half);
        if(doubleGap<=0)return (-width*.5*scale,width*.5*scale);
        return index==0?(-half*scale,-doubleGap*.5*scale):(doubleGap*.5*scale,half*scale);
    }

    private static void CheckStrokeGroupParity(RegionalRules rules,Dictionary<string,Band[]> catalog)
    {
        const string token="marking.test";
        double w=.1524,g=.1524;
        var single=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(0,w,token,StrokePattern.Continuous)});
        var dashed=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(0,w,token,StrokePattern.Dashed(3.048,9.144))});
        var pair=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(-(w+g)*.5,w,token,StrokePattern.Continuous),
            new StrokeSpec((w+g)*.5,w,token,StrokePattern.Continuous)});
        var mixed=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(-(w+g)*.5,w,token,StrokePattern.Dashed(3.048,9.144),StrokeSide.Left),
            new StrokeSpec((w+g)*.5,w,token,StrokePattern.Continuous,StrokeSide.Right)});
        var widths=new[]{0.0,.02,.08,.1524,.2286,.5,3.3,4};
        double worst=0;
        foreach(double lw in widths)foreach(double rw in widths)
        {
            void Same((double From,double To) a,(double From,double To) b)
            {
                worst=Math.Max(worst,Math.Max(Math.Abs(a.From-b.From),Math.Abs(a.To-b.To)));
                Assert(Math.Abs(a.From-b.From)<1e-12 && Math.Abs(a.To-b.To)<1e-12,$"M1 paridade lateral {lw}/{rw}: {a} ≠ {b}");
            }
            Same(single.Extent(0,lw,rw),LegacyStroke(w,0,0,0,lw,rw));
            Same(dashed.Extent(0,lw,rw),LegacyStroke(w,0,0,0,lw,rw));
            Same(pair.Extent(0,lw,rw),LegacyStroke(w,g,0,0,lw,rw));
            Same(pair.Extent(1,lw,rw),LegacyStroke(w,g,0,1,lw,rw));
            Same(mixed.Extent(0,lw,rw),LegacyStroke(w,g,0,0,lw,rw));
            Same(mixed.Extent(1,lw,rw),LegacyStroke(w,g,0,1,lw,rw));
            Same(single.WithAnchor(StrokeAnchor.InsideLeft).Extent(0,lw,rw),LegacyStroke(w,0,1,0,lw,rw));
            Same(single.WithAnchor(StrokeAnchor.InsideRight).Extent(0,lw,rw),LegacyStroke(w,0,2,0,lw,rw));
        }
        // Grupo com padrões diferentes: cada traço mantém padrão, lado e posição próprios.
        Assert(mixed.Strokes[0].Pattern.Kind==StrokePatternKind.Dashed && mixed.Strokes[1].Pattern.Kind==StrokePatternKind.Continuous &&
            mixed.Strokes[0].Governs==StrokeSide.Left && mixed.Strokes[1].Governs==StrokeSide.Right &&
            mixed.Extent(0,1,1).To<mixed.Extent(1,1,1).From,"M1 grupo misto com traços independentes");
        Assert(!mixed.Equals(pair) && pair.Equals(new StrokeGroup(StrokeAnchor.Centered,pair.Strokes)) &&
            StrokeGroup.Same(null,null) && !StrokeGroup.Same(pair,null),"M1 igualdade estrutural de grupos");
        // Deslocamento e largura: um traço fora do centro mantém a própria largura.
        var shifted=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(.3,.1,token,StrokePattern.Continuous)});
        var e=shifted.Extent(0,4,4);
        Assert(Math.Abs(e.From-.25)<1e-12 && Math.Abs(e.To-.35)<1e-12,"M1 deslocamento e largura");
        bool refused=false;
        try{new StrokeSpec(0,0,token,StrokePattern.Continuous);}catch(ArgumentOutOfRangeException){refused=true;}
        Assert(refused,"M1 traço de largura zero recusado");
        refused=false;
        try{StrokePattern.Dashed(0,9);}catch(ArgumentOutOfRangeException){refused=true;}
        Assert(refused,"M1 tracejado sem traço recusado");
        // O Domain só conhece tokens opacos: o pacote é quem nomeia as cores.
        int groups=0;
        foreach(var pair2 in catalog)
        {
            var bands=pair2.Value;
            for(int i=0;i+1<bands.Length;i++)
            {
                var group=rules.Resolve(pair2.Key,BoundaryFacts.FromBands(bands[i],bands[i+1]));
                if(group==null)continue;
                groups++;
                foreach(var stroke in group.Strokes)
                    Assert(stroke.ColorToken.StartsWith("marking.") && stroke.Width>0,"M1 token e largura do pacote");
            }
        }
        Console.WriteLine($"M1 · primitivas: paridade lateral com o modelo anterior em {widths.Length*widths.Length} pares de larguras (desvio máx. {worst:E1} m), grupo misto, âncoras, {groups} divisas do catálogo com token opaco");
    }

    // M4.3: arco individual e fase C1, trechos, invariâncias e convergência (referência ≤ 1 mm).
    private static void CheckStrokePhases(string root,Dictionary<string,Band[]> catalog)
    {
        var resolver=(SemanticMarkingResolver)MarkingResolvers.Load(Path.Combine(root,"packs"),"usa",catalog).Resolver;
        var legacy=new MarkingResolver(MarkingCatalog.Load(Path.Combine(root,"packs","usa","markings.json")));
        Alignment PathOf(string id,Point a,Point c,Point b){Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(z=>z.width),out var path,out var why),why);return path;}
        void Add(Sketchbook book,string id,Point a,Point c,Point b)=>Assert(book.Commit(book.Propose(id,PathOf(id,a,c,b),out var e)),id+" "+e);
        void Straight(Sketchbook book,string id,double x0,double z0,double x1,double z1)=>Add(book,id,new Point(x0,z0),new Point((x0+x1)*.5,(z0+z1)*.5),new Point(x1,z1));
        var samples=new Dictionary<ResolvedStroke,List<(long Road,double Station)>>();
        void RecordSample(ResolvedStroke stroke,int index,long road,double station)
        {
            if(index==0)samples.Add(stroke,new List<(long,double)>());
            samples[stroke].Add((road,station));
        }
        // Traços de toda a rede, como o cliente monta (sem travessias nos cenários usados aqui).
        List<ResolvedStroke> Network(Sketchbook book,MarkingChains marks,bool useLegacy=false,StrokeArcWork arcWork=null,bool prepare=true,bool diagnostics=true,bool fourLoopControl=false)
        {
            if(prepare && arcWork==null)arcWork=new StrokeArcWork();
            Action<ResolvedStroke,int,long,double> record=diagnostics?RecordSample:null;
            var layout=book.Layout;var list=new List<ResolvedStroke>();
            StrokeGroup ControlGroup(StrokeGroup group)
            {
                if(!fourLoopControl || group==null)return group;
                if(group.Strokes[0].Pattern.Kind!=StrokePatternKind.Dashed)return null;
                var spec=group.Strokes[0];
                return new StrokeGroup(group.Anchor,new[]{
                    new StrokeSpec(-spec.Width,spec.Width,spec.ColorToken,spec.Pattern),
                    new StrokeSpec(spec.Width,spec.Width,spec.ColorToken,spec.Pattern)});
            }
            for(int r=0;r<book.Count;r++)
            {
                var road=book[r];var bands=catalog[road.ProfileId];
                var rows=new List<(Point left,Point right,double distance)>();layout.Sections(road,rows);
                Assert(RoadSection.TryCreate(bands,road.Path.Width,out var section,out _),"seção");
                var groups=new List<(int k,StrokeGroup g,BoundaryRef t)>();
                if(useLegacy){var res=legacy.ResolveRoad(road,bands);for(int k=1;k<bands.Length;k++)if(res[k]!=null)groups.Add((k,res[k].Group,res[k].Target));}
                else{var res=resolver.ResolveRoad(road,bands);for(int k=1;k<bands.Length;k++)foreach(var m in res[k].Where(x=>x.State==MarkingState.Drawn))groups.Add((k,m.Group,m.Target));}
                foreach(var (k,g,t) in groups)
                {
                    var group=ControlGroup(g);
                    if(group!=null)list.AddRange(StrokeBuilder.OnRoad(road.Path,section,k,group,t,rows,0,rows.Count-1,d=>marks.Coordinate(road,d),marks.Boundaries,record,arcWork));
                }
            }
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                for(int k=1;k<patch.Strips.Count;k++)
                {
                    StrokeGroup keyA,keyB;
                    if(useLegacy){var t=legacy.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);keyA=t.SideA[k]?.Group;keyB=t.SideB[k]?.Group;}
                    else{var t=resolver.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                        keyA=t.SideA[k].FirstOrDefault(x=>x.State==MarkingState.Drawn)?.Group;keyB=t.SideB[k].FirstOrDefault(x=>x.State==MarkingState.Drawn)?.Group;}
                    keyA=ControlGroup(keyA);keyB=ControlGroup(keyB);
                    if(keyA==null && keyB==null)continue;
                    list.AddRange(StrokeBuilder.OnTransition(patch,k,keyA,keyB,BoundaryRef.OnTransition(pair.Key,k),
                        row=>marks.Coordinate(row.RoadId==patch.RoadA?ra:rb,row.Station),marks.Boundaries,record,arcWork));
                }
            }
            return list;
        }
        // ---- Referência fina, independente: geometria real do traço em qualquer estaca ----
        Point Mid(ResolvedStroke st,int i)=>(st.Left[i]+st.Right[i])*.5;
        Func<double,Point> RoadCurve(Sketchbook book,ResolvedStroke st)
        {
            var road=book.Road(st.Boundary.Owner);
            var r0=JunctionLayout.Section(road.Path,samples[st][0].Station);var across=r0.right-r0.left;
            double f=(Mid(st,0)-r0.left).Dot(across)/across.Dot(across);
            return station=>{var r=JunctionLayout.Section(road.Path,station);return r.left+(r.right-r.left)*f;};
        }
        // Reprodução independente de ProfileTransition.Row para um parâmetro τ ∈ [−meia, +meia]
        // (τ < 0 no lado A, τ > 0 no lado B, 0 no nó).
        Func<double,Point> TransitionCurve(Sketchbook book,ResolvedStroke st,out Func<long,double,double> tauOf)
        {
            long node=st.Boundary.Owner;var arms=book.Layout.ArmsAt(node);
            var patch=arms[0].Patch;var a=arms.Single(x=>x.Road.Id==patch.RoadA);var b=arms.Single(x=>x.Road.Id==patch.RoadB);
            var ba=catalog[a.Road.ProfileId];var bb=catalog[b.Road.ProfileId];double half=a.Trim;
            double wa=a.Road.Path.Width,wb=b.Road.Path.Width;int k=st.Boundary.Ordinal;var group=st.Group;int index=st.StrokeIndex;
            tauOf=(roadId,station)=>{var arm=roadId==a.Road.Id?a:b;double d=arm.Start?station:arm.Road.Path.Length-station;return arm==a?-d:d;};
            return tau=>
            {
                var arm=tau<=0?a:b;double d=Math.Abs(tau);var path=arm.Road.Path;
                double station=arm.Start?d:path.Length-d;double t=path.ParameterAtDistance(station);
                var axis=path.At(t);var normal=path.TangentAt(t).Left*((arm==a?arm.Start:!arm.Start)?-1:1);
                double u=.5+(arm==a?-1:1)*d/(2*half);double mix=u*u*(3-2*u);
                double offset=wa*.5*(1-mix)+wb*.5*mix;
                var e=new Point[patch.Strips.Count+1];e[0]=axis+normal*offset;
                for(int i=0;i<patch.Strips.Count;i++)
                {
                    var sp=patch.Strips[i];
                    double w1=sp.BandA>=0?ba[sp.BandA].width:0,w2=sp.BandB>=0?bb[sp.BandB].width:0;
                    offset-=w1*(1-mix)+w2*mix;e[i+1]=axis+normal*offset;
                }
                var across=e[e.Length-1]-e[0];var unit=across*(1/across.Length);
                var ext=group.Extent(index,(e[k]-e[k-1]).Length,(e[k+1]-e[k]).Length);
                return e[k]+unit*((ext.From+ext.To)*.5);
            };
        }
        const double Step=.02; // 2 cm: flecha ≤ ℓ²/(8R) ≪ 1 mm para os raios dos cenários
        double worstSagitta=0,worstSelf=0;
        double Arc(Func<double,Point> curve,double from,double to,double step,bool measure)
        {
            int n=Math.Max(1,(int)Math.Ceiling(Math.Abs(to-from)/step));double sum=0;var prev=curve(from);
            for(int i=1;i<=n;i++)
            {
                var p=curve(from+(to-from)*i/n);sum+=(p-prev).Length;
                if(measure)
                {
                    // Flecha da corda: distância do ponto médio da curva ao ponto médio da corda.
                    var mid=curve(from+(to-from)*(i-.5)/n);
                    worstSagitta=Math.Max(worstSagitta,(mid-(prev+p)*.5).Length);
                }
                prev=p;
            }
            return sum;
        }
        double FineArc(Func<double,Point> curve,double from,double to)
        {
            double coarse=Arc(curve,from,to,Step,true),fine=Arc(curve,from,to,Step*.5,false);
            worstSelf=Math.Max(worstSelf,Math.Abs(coarse-fine));
            return fine;
        }

        double worstCandidateEnd=0,worstCandidateInterior=0;
        var precision=new Dictionary<string,double[]>();
        double[] Metrics(string key)
        {
            if(!precision.TryGetValue(key,out var values))precision.Add(key,values=new double[8]);
            return values;
        }
        void Max(double[] values,int index,double value)=>values[index]=Math.Max(values[index],Math.Abs(value));
        double worstDash=0,worstAccumulated=0,worstNumericSample=0,worstGeometric=0,worstSummation=0;
        string worstChain="";int dashes=0,gaps=0,refinedPatterns=0,referenceSamples=0;
        void Converge(Sketchbook book,StrokePhases.Result result,string scenario)
        {
            var marks=MarkingChains.Build(book.Layout);
            var chord=StrokePhases.Compute(result.Runs.SelectMany(t=>t.Parts).Distinct().ToList(),marks.Boundaries,true);
            foreach(var run in result.Runs)
            {
                var pattern=run.Parts[0].Spec.Pattern;
                var metrics=Metrics(run.Closed?scenario:run.Parts.Any(p=>p.Boundary.Transition)?"com transição":scenario);
                // Amostras orientadas do trecho: fase calculada (Φ) e arco verdadeiro de referência (A).
                var phi=new List<double>();var arc=new List<double>();var candidate=new List<double>();double A=0,B=0;Point? previous=null;
                double startAxis=0,polyline=0,compensation=0,previousAxis=0,unwrap=0;
                double periodAxis=scenario.StartsWith("anel",StringComparison.Ordinal)?
                    Enumerable.Range(0,book.Count).Sum(i=>book[i].Path.Length):0;
                foreach(var slice in run.Slices)
                {
                    var st=slice.Stroke;
                    var chordSlice=chord.SlicesOf(st).Single(x=>x.From==slice.From && x.To==slice.To);
                    Func<double,Point> curve;Func<long,double,double> tauOf=(r,x)=>x;
                    if(st.Boundary.Transition)curve=TransitionCurve(book,st,out tauOf);else curve=RoadCurve(book,st);
                    for(int j=0;j<slice.Count;j++)
                    {
                        int i=slice.Sample(j);
                        double param=st.Boundary.Transition?tauOf(samples[st][i].Road,samples[st][i].Station):samples[st][i].Station;
                        var exact=curve(param);
                        Assert((exact-Mid(st,i)).Length<1e-6,$"M4.3 referência reproduz a amostra ({scenario}): {(exact-Mid(st,i)).Length}");
                        referenceSamples++;
                        if(previous.HasValue)
                        {
                            double increment=(Mid(st,i)-previous.Value).Length;
                            double adjusted=increment-compensation;
                            double sum=polyline+adjusted;
                            compensation=(sum-polyline)-adjusted;
                            polyline=sum;
                            if(j==0){A+=increment;B+=increment;} // emenda entre peças: mesmo ponto
                            else
                            {
                                int ip=slice.Sample(j-1);
                                double p0=st.Boundary.Transition?tauOf(samples[st][ip].Road,samples[st][ip].Station):samples[st][ip].Station;
                                // O jogo ainda usa a polilinha; só o ensaio usa o arco refinado.
                                double middle=(p0+param)*.5;
                                Point edge=Mid(st,i)-previous.Value;
                                double weight=edge.Length>0?
                                    Math.Max(0,Math.Min(1,(curve(middle)-previous.Value).Dot(edge)/edge.Dot(edge))):0;
                                double fineA=FineArc(curve,p0,middle),fineB=FineArc(curve,middle,param);
                                double refined=slice.PhaseAt(i)-slice.PhaseAt(ip);
                                double refMid=A+fineA;
                                double oldMid=(phi[phi.Count-1]-run.Seed)+
                                    (chordSlice.PhaseAt(i)-phi[phi.Count-1])*weight;
                                double candidateMid=B+refined*weight;
                                Max(metrics,1,oldMid-refMid);Max(metrics,5,candidateMid-refMid);
                                worstCandidateInterior=Math.Max(worstCandidateInterior,Math.Abs(candidateMid-refMid));
                                A+=fineA+fineB;B+=refined;
                            }
                        }
                        // Anel fecha com o lado de chegada da estaca total, sem aplicar módulo.
                        double rawAxis=st.Coordinates[i];
                        if(phi.Count>0 && periodAxis>0 && previousAxis-rawAxis>periodAxis*.5)unwrap+=periodAxis;
                        previousAxis=rawAxis;
                        double axis=rawAxis+unwrap;
                        if(phi.Count==0)startAxis=axis;
                        worstSummation=Math.Max(worstSummation,Math.Abs((chordSlice.PhaseAt(i)-run.Seed)-polyline));
                        worstGeometric=Math.Max(worstGeometric,Math.Abs(A-(axis-startAxis)));
                        worstNumericSample=Math.Max(worstNumericSample,Math.Abs((chordSlice.PhaseAt(i)-run.Seed)-A));
                        phi.Add(chordSlice.PhaseAt(i));arc.Add(A);candidate.Add(slice.PhaseAt(i));previous=Mid(st,i);
                        if(j!=slice.Count-1 || !ReferenceEquals(slice,run.Slices[run.Slices.Count-1]))
                        {
                            Max(metrics,1,(chordSlice.PhaseAt(i)-run.Seed)-A);Max(metrics,5,B-A);
                            worstCandidateInterior=Math.Max(worstCandidateInterior,Math.Abs(B-A));
                        }
                    }
                }
                double accumulated=Math.Abs((phi[phi.Count-1]-phi[0])-arc[arc.Count-1]);
                if(accumulated>worstAccumulated)
                {
                    worstAccumulated=accumulated;
                    worstChain=$"{scenario}, {run.Parts[0].Boundary}, polilinha {phi[phi.Count-1]-phi[0]:F9} m, referência {arc[arc.Count-1]:F9} m";
                }
                Max(metrics,0,accumulated);Max(metrics,4,B-A);
                worstCandidateEnd=Math.Max(worstCandidateEnd,Math.Abs(B-A));
                if(pattern.Kind!=StrokePatternKind.Dashed)continue;
                double P=pattern.Period,g=pattern.Segment,h=pattern.Gap;
                double TruePosition(List<double> phase,double target)
                {
                    for(int j=0;j+1<phi.Count;j++)
                        if(phase[j]<=target && target<=phase[j+1] && phase[j+1]>phase[j])
                            return arc[j]+(target-phase[j])/(phase[j+1]-phase[j])*(arc[j+1]-arc[j]);
                    return double.NaN;
                }
                double startPhase=phi[0],endPhase=phi[phi.Count-1];
                for(double m=Math.Ceiling(startPhase/P);m*P+P<=endPhase;m++)
                {
                    double a0=TruePosition(phi,m*P),a1=TruePosition(phi,m*P+g),a2=TruePosition(phi,(m+1)*P);
                    if(double.IsNaN(a0)||double.IsNaN(a1)||double.IsNaN(a2))continue;
                    double dashError=Math.Abs((a1-a0)-g),gapError=Math.Abs((a2-a1)-h);
                    worstDash=Math.Max(worstDash,Math.Max(dashError,gapError));
                    Assert(dashError<=.01 && gapError<=.01,$"M4.3 traço/vão fora de ±1 cm ({scenario}): {dashError:F4} / {gapError:F4}");
                    Max(metrics,2,dashError);Max(metrics,3,gapError);
                    dashes++;gaps++;
                }
                for(double m=Math.Ceiling(candidate[0]/P);(m+1)*P<=candidate[candidate.Count-1];m++)
                {
                    double a0=TruePosition(candidate,m*P),a1=TruePosition(candidate,m*P+g),a2=TruePosition(candidate,(m+1)*P);
                    Assert(!double.IsNaN(a0+a1+a2),"M4.3 padrão refinado fora da referência");
                    Max(metrics,6,(a1-a0)-g);Max(metrics,7,(a2-a1)-h);refinedPatterns++;
                }
            }
        }
        // Verificações gerais de um resultado: continuidade nas emendas e semente no nascimento.
        int seams=0;
        void Continuity(StrokePhases.Result result)
        {
            foreach(var run in result.Runs)
            {
                double? last=null;
                foreach(var slice in run.Slices)
                {
                    double first=slice.PhaseAt(slice.From),end=slice.PhaseAt(slice.To);
                    if(last.HasValue){Assert(Math.Abs(first-last.Value)<1e-6,"M4.3 fase contínua na emenda");seams++;}
                    last=end;
                }
                var head=run.Slices[0];
                Assert(Math.Abs(head.PhaseAt(head.From)-run.Seed)<1e-12 &&
                    (run.Closed?head.OriginNode!=0 && run.Seed==0:
                        Math.Abs(run.Seed-head.Stroke.Coordinates[head.From])<1e-12),"M4.3 semente");
            }
        }
        (StrokePhases.Result result,List<ResolvedStroke> strokes) Phases(Sketchbook book,bool useLegacy=false,bool fourLoopControl=false)
        {
            var marks=MarkingChains.Build(book.Layout);var strokes=Network(book,marks,useLegacy,fourLoopControl:fourLoopControl);
            return (StrokePhases.Compute(strokes,marks.Boundaries),strokes);
        }
        // Mesma posição e grupo. Só a relação de divisa identifica a continuidade.
        var line=new Sketchbook(catalog);
        Straight(line,"four-lane-arterial",0,0,100,0);Straight(line,"four-lane-arterial",100,0,200,0);
        var lineMarks=MarkingChains.Build(line.Layout);
        var lineStrokes=Network(line,lineMarks).Where(x=>x.Spec.Pattern.Kind==StrokePatternKind.Dashed).ToArray();
        var firstLane=lineStrokes.First(x=>x.Boundary.Owner==line[0].Id);
        var continuation=lineStrokes.Single(x=>lineMarks.Boundaries.Next(firstLane.Boundary).Contains(x.Boundary));
        Assert(StrokePhases.Compute(new[]{firstLane,continuation},lineMarks.Boundaries).Runs.Count==1,"M4.3 controle positivo");
        Assert(StrokePhases.Compute(new[]{firstLane,continuation},null).Runs.Count==2,
            "M4.3 pontas coincidentes sem ligação de divisas não se unem");
        var duplicate=Network(line,lineMarks).Single(x=>x.Boundary.Equals(continuation.Boundary) &&
            x.Spec.Equals(continuation.Spec));
        Assert(StrokePhases.Compute(new[]{firstLane,continuation,duplicate},lineMarks.Boundaries).Runs.Count==3,
            "M4.3 dois sucessores indistinguíveis encerram o trecho");
        Console.WriteLine("M4.3 controles · divisa ligada, pontas coincidentes sem ligação e sucessores ambíguos");
        // 1. Laboratório: seis trechos, três transições, curva da arterial e transição em curva.
        var lab=new Sketchbook(catalog);
        Straight(lab,"local-mao-dupla",-120,48,0,48);Straight(lab,"avenida-canteiro",0,48,120,48);
        Straight(lab,"four-lane-arterial",-120,0,0,0);Straight(lab,"avenida-canteiro",0,0,120,0);
        Straight(lab,"bike-collector",-120,-48,0,-48);Add(lab,"local-mao-dupla",new Point(0,-48),new Point(60,-48),new Point(120,-32));
        Add(lab,"four-lane-arterial",new Point(200,0),new Point(280,80),new Point(360,0));
        Add(lab,"one-way-collector",new Point(400,100),new Point(460,160),new Point(520,100));
        Add(lab,"one-way-arterial",new Point(520,100),new Point(580,40),new Point(640,100));
        Straight(lab,"tree-lined-local",1000,0,1120,0);Straight(lab,"grand-boulevard",1120,0,1240,0);
        var labPhases=Phases(lab);
        Continuity(labPhases.result);Converge(lab,labPhases.result,"laboratório");
        // Dois modos: mesmos traços e mesmas fases.
        var legacyPhases=Phases(lab,true);
        Assert(legacyPhases.strokes.Count==labPhases.strokes.Count,"M4.3 dois modos: mesmo número de traços");
        for(int i=0;i<labPhases.strokes.Count;i++)
        {
            var x=labPhases.strokes[i];var y=legacyPhases.strokes[i];
            Assert(x.Group.Equals(y.Group) && labPhases.result.Of(x).SequenceEqual(legacyPhases.result.Of(y)),"M4.3 dois modos: mesmas fases");
        }
        // 2. Curva de 90° e curva em S: defasagem entre as linhas de faixa paralelas = |Δd|·|Δθ|.
        double Drift(Sketchbook book)
        {
            var (result,strokes)=Phases(book);
            var lanes=result.Runs.Where(t=>t.Parts[0].Spec.Pattern.Kind==StrokePatternKind.Dashed).ToList();
            Assert(lanes.Count==2,"M4.3 duas linhas de faixa tracejadas");
            double EndPhase(StrokePhases.Run t){var st=t.Parts[t.Parts.Count-1];var ph=result.Of(st);bool rev=st.Coordinates[st.Count-1]<st.Coordinates[0];return rev?ph[0]:ph[st.Count-1];}
            Assert(Math.Abs(lanes[0].Seed-lanes[1].Seed)<1e-9,"M4.3 linhas paralelas nascidas juntas");
            return Math.Abs(EndPhase(lanes[0])-EndPhase(lanes[1]));
        }
        var turn=new Sketchbook(catalog);Add(turn,"four-lane-arterial",new Point(0,0),new Point(150,0),new Point(150,150));
        var arterial=catalog["four-lane-arterial"];double laneA=arterial.Take(3).Sum(b=>b.width),laneB=arterial.Take(5).Sum(b=>b.width);
        double expected=Math.Abs(laneB-laneA)*Math.PI/2,driftTurn=Drift(turn);
        Assert(Math.Abs(driftTurn-expected)<=.02,$"M4.3 curva de 90°: defasagem {driftTurn:F4} m × prevista {expected:F4} m");
        var sCurve=new Sketchbook(catalog);
        Add(sCurve,"four-lane-arterial",new Point(0,0),new Point(80,0),new Point(120,40));
        Add(sCurve,"four-lane-arterial",new Point(120,40),new Point(160,80),new Point(240,80));
        double driftS=Drift(sCurve);
        Assert(driftS<=.02,$"M4.3 curva em S: defasagem volta a ≈ 0 ({driftS:F4} m)");
        Converge(turn,Phases(turn).result,"curva de 90°");Converge(sCurve,Phases(sCurve).result,"curva em S");
        // 3. Desaparecimento e reaparecimento: a dupla central some no canteiro e volta como trecho novo.
        var again=new Sketchbook(catalog);
        Straight(again,"four-lane-arterial",0,0,150,0);Straight(again,"avenida-canteiro",150,0,300,0);Straight(again,"four-lane-arterial",300,0,450,0);
        var (againResult,_)=Phases(again);Continuity(againResult);
        var doubles=againResult.Runs.Where(t=>t.Parts[0].Group.Strokes.Count==2 && t.Parts[0].Spec.Pattern.Kind==StrokePatternKind.Continuous && t.Parts[0].Group.Anchor==StrokeAnchor.Centered && t.Parts[0].StrokeIndex==0).ToList();
        Assert(doubles.Count==2,"M4.3 dupla central em dois trechos (some no canteiro e reaparece): "+doubles.Count);
        Assert(doubles.All(t=>!t.Closed) && doubles[0].Seed!=doubles[1].Seed,"M4.3 o trecho que reaparece tem semente própria");
        // 4. Invariâncias: inversão do eixo, Undo/Redo e reabertura do UWR1 dão a mesma fase no mesmo ponto.
        Dictionary<string,double> ByPoint((StrokePhases.Result result,List<ResolvedStroke> strokes) x)
        {
            var map=new Dictionary<string,double>();
            foreach(var st in x.strokes)
            {
                if(!x.result.Has(st))continue;var ph=x.result.Of(st);
                for(int i=0;i<st.Count;i++)map[$"{st.Group.GetHashCode()}:{st.StrokeIndex}:{Math.Round(Mid(st,i).X,6)}:{Math.Round(Mid(st,i).Z,6)}"]=ph[i];
            }
            return map;
        }
        bool SamePhases(Dictionary<string,double> p,Dictionary<string,double> q)=>p.Count==q.Count && p.All(kv=>q.TryGetValue(kv.Key,out var v) && Math.Abs(v-kv.Value)<1e-6);
        var inv=new Sketchbook(catalog);
        Straight(inv,"local-mao-dupla",0,0,150,0);Straight(inv,"four-lane-arterial",150,0,300,0);Add(inv,"four-lane-arterial",new Point(300,0),new Point(380,0),new Point(420,60));
        var basePhases=ByPoint(Phases(inv));
        long toReverse=inv[1].Id;
        Assert(inv.Commit(inv.Reverse(toReverse,out var rw)),"inversão "+rw);
        // A tesselação adaptativa do eixo invertido pode criar estacas novas. Exige-se: todo ponto da rede
        // original existe com a mesma fase, e cada amostra nova tem a fase do ponto correspondente na
        // polilinha original (arco a partir da amostra anterior, com erro de corda).
        var reversedPhases=Phases(inv);var afterMap=ByPoint(reversedPhases);
        Assert(basePhases.All(kv=>afterMap.TryGetValue(kv.Key,out var v) && Math.Abs(v-kv.Value)<1e-6),"M4.3 inversão do eixo: mesma fase em todos os pontos originais");
        int extraSamples=afterMap.Count-basePhases.Count;
        foreach(var st in reversedPhases.strokes)
        {
            if(!reversedPhases.result.Has(st))continue;var ph=reversedPhases.result.Of(st);
            for(int i=1;i<st.Count;i++)
            {
                Assert(Math.Abs(ph[i]-ph[i-1])+1e-9>=(Mid(st,i)-Mid(st,i-1)).Length,"M4.3 arco nunca menor que corda na inversão");
            }
        }
        inv.Undo();Assert(SamePhases(basePhases,ByPoint(Phases(inv))),"M4.3 Undo");
        // Redo volta ao estado invertido: mesmas fases do estado invertido; a reabertura reproduz esse estado.
        inv.Redo();Assert(SamePhases(afterMap,ByPoint(Phases(inv))),"M4.3 Redo");
        Assert(SamePhases(afterMap,ByPoint(Phases(Sketchbook.Open(inv.Save(),catalog)))),"M4.3 reabertura do UWR1");
        // 5. Anel fechado: um trecho fechado por traço, uma única emenda na origem, invariante à inversão.
        Sketchbook Ring(bool reverseFirst)
        {
            var ring=new Sketchbook(catalog);double R=150;
            var pts=new[]{new Point(R,0),new Point(0,R),new Point(-R,0),new Point(0,-R)};
            var ctl=new[]{new Point(R,R),new Point(-R,R),new Point(-R,-R),new Point(R,-R)};
            for(int i=0;i<4;i++)Add(ring,"four-lane-arterial",pts[i],ctl[i],pts[(i+1)%4]);
            if(reverseFirst){long lowest=Enumerable.Range(0,ring.Count).Select(i=>ring[i].Id).Min();Assert(ring.Commit(ring.Reverse(lowest,out var e2)),"inversão no anel "+e2);}
            return ring;
        }
        var ringBook=Ring(false);var ringA=Phases(ringBook);var ringB=Phases(Ring(true));
        long originNode=Enumerable.Range(0,ringBook.Count)
            .SelectMany(i=>new[]{ringBook[i].StartId,ringBook[i].EndId}).Min();
        var outgoing=Enumerable.Range(0,ringBook.Count).Select(i=>ringBook[i])
            .Where(r=>r.StartId==originNode || r.EndId==originNode)
            .OrderBy(r=>r.StartId==originNode?r.EndId:r.StartId).ThenBy(r=>r.Id).First();
        void CheckRingOrigin(StrokePhases.Result phases)
        {
            foreach(var loop in phases.Runs)
            {
                var first=loop.Parts[0];var last=loop.Parts[loop.Parts.Count-1];
                int begin=first.Coordinates[0]<first.Coordinates[first.Count-1]?0:first.Count-1;
                int end=last.Coordinates[0]<last.Coordinates[last.Count-1]?last.Count-1:0;
                Assert(!first.Boundary.Transition && first.Boundary.Owner==outgoing.Id &&
                    loop.Seed==0 && (Mid(first,begin)-Mid(last,end)).Length<=StrokePhases.SeamTolerance,
                    "M4.3 emenda no nó de menor ID, saída canônica");
            }
        }
        CheckRingOrigin(ringA.result);CheckRingOrigin(ringB.result);
        var reopenedRing=Phases(Sketchbook.Open(ringBook.Save(),catalog));
        CheckRingOrigin(reopenedRing.result);
        var rebuiltMap=ByPoint(reopenedRing);
        Assert(SamePhases(ByPoint(ringA),rebuiltMap),"M4.3 reconstrução do anel");
        double ringRebuild=ByPoint(ringA).Max(pair=>Math.Abs(pair.Value-rebuiltMap[pair.Key]));
        Assert(ringA.result.Runs.Count>0 && ringA.result.Runs.All(t=>t.Closed) && ringB.result.Runs.All(t=>t.Closed) &&
            ringB.result.Runs.Count==ringA.result.Runs.Count,"M4.3 anel: trechos fechados, também com a via de menor ID invertida");
        Continuity(ringA.result);
        var ringMapA=ByPoint(ringA);var ringMapB=ByPoint(ringB);
        int ringCommon=ringMapA.Keys.Count(k=>ringMapB.ContainsKey(k));
        double ringWorst=ringMapA.Where(kv=>ringMapB.ContainsKey(kv.Key)).Select(kv=>Math.Abs(ringMapB[kv.Key]-kv.Value)).DefaultIfEmpty(0).Max();
        Assert(ringCommon>0 && ringWorst<1e-6,$"M4.3 anel: mesma fase nos pontos comuns após inverter a via de menor ID ({ringCommon}/{ringMapA.Count}, maior diferença {ringWorst})");
        foreach(var st in ringB.strokes)
        {
            if(!ringB.result.Has(st))continue;var ph=ringB.result.Of(st);
            for(int i=1;i<st.Count;i++)Assert(Math.Abs(ph[i]-ph[i-1])+1e-9>=(Mid(st,i)-Mid(st,i-1)).Length,"M4.3 anel invertido: arco nunca menor que corda");
        }
        // Se o nó de origem contém uma transição, a estaca da cadeia dá a volta no
        // interior da peça. Um único valor por amostra não fornece os dois lados da emenda.
        var mixedRing=new Sketchbook(catalog);
        var ringPoints=new[]{new Point(150,0),new Point(0,150),new Point(-150,0),new Point(0,-150)};
        var ringControls=new[]{new Point(150,150),new Point(-150,150),new Point(-150,-150),new Point(150,-150)};
        for(int i=0;i<4;i++)
            Add(mixedRing,i==3?"avenida-canteiro":"four-lane-arterial",ringPoints[i],ringControls[i],ringPoints[(i+1)%4]);
        long mixedOrigin=mixedRing[0].StartId;
        var mixedMarks=MarkingChains.Build(mixedRing.Layout);
        var originPatch=mixedRing.Layout.ArmsAt(mixedOrigin)[0].Patch;
        Assert(originPatch!=null && originPatch.IsTransition,"M4.3 controle com transição sobre o nó de origem");
        var originStrokes=Network(mixedRing,mixedMarks)
            .Where(x=>x.Boundary.Transition && x.Boundary.Owner==mixedOrigin).ToList();
        bool WrapsInside(ResolvedStroke stroke)
        {
            var axes=stroke.Coordinates;
            double whole=Enumerable.Range(0,mixedRing.Count).Sum(i=>mixedRing[i].Path.Length);
            return Enumerable.Range(1,axes.Count-1).Any(i=>Math.Abs(axes[i]-axes[i-1])>whole*.5);
        }

        int InteriorOrigin(Sketchbook book,ResolvedStroke stroke,long node)
        {
            var hits=Enumerable.Range(1,stroke.Count-2).Where(i=>
            {
                var sample=samples[stroke][i];
                var road=book.Road(sample.Road);
                return road.StartId==node && Math.Abs(sample.Station)<1e-6 ||
                    road.EndId==node && Math.Abs(sample.Station-road.Path.Length)<1e-6;
            }).ToList();
            Assert(hits.Count==1,"M4.3 um único corte interior no nó topológico por traço");
            return hits[0];
        }
        List<(Point Center,double Height)> VerifySlices(Sketchbook book)
        {
            long node=Enumerable.Range(0,book.Count).SelectMany(i=>new[]{book[i].StartId,book[i].EndId}).Min();
            Assert(node==mixedOrigin,"M4.3 o ID da origem sobrevive às operações");
            var cuts=new List<(Point,double)>();
            foreach(var stroke in Network(book,MarkingChains.Build(book.Layout)).Where(x=>
                x.Boundary.Transition && x.Boundary.Owner==node && WrapsInside(x)))
            {
                int cut=InteriorOrigin(book,stroke,node);
                // Os dois intervalos referenciam a mesma instância e a mesma amostra do nó.
                var first=(Stroke:stroke,From:0,To:cut);
                var second=(Stroke:stroke,From:cut,To:stroke.Count-1);
                Assert(ReferenceEquals(first.Stroke,second.Stroke) && first.To==second.From,
                    "M4.3 a emenda pertence ao mesmo traço");
                var joined=Enumerable.Range(first.From,first.To-first.From+1)
                    .Concat(Enumerable.Range(second.From+1,second.To-second.From));
                Assert(joined.Select(i=>(stroke.Left[i],stroke.Right[i],stroke.Heights[i]))
                    .SequenceEqual(Enumerable.Range(0,stroke.Count).Select(i=>(stroke.Left[i],stroke.Right[i],stroke.Heights[i]))),
                    "M4.3 dois intervalos preservam a geometria exatamente");
                cuts.Add((Mid(stroke,cut),stroke.Heights[cut]));
            }
            return cuts;
        }
        var originalCuts=VerifySlices(mixedRing);
        bool SameCuts(List<(Point Center,double Height)> a,List<(Point Center,double Height)> b)=>
            a.Count==b.Count && a.All(p=>b.Count(q=>(p.Center-q.Center).Length<1e-6 &&
                Math.Abs(p.Height-q.Height)<1e-6)==1);
        Assert(originalCuts.Count==4 && SameCuts(originalCuts,VerifySlices(Sketchbook.Open(mixedRing.Save(),catalog))),
            "M4.3 posições das quatro emendas preservadas na reabertura");
        var incident=mixedRing[0].Id;
        Assert(mixedRing.Commit(mixedRing.Reverse(incident,out var reverseMessage)),reverseMessage);
        Assert(SameCuts(originalCuts,VerifySlices(mixedRing)),"M4.3 posições das emendas preservadas na inversão");
        Assert(SameCuts(originalCuts,VerifySlices(Sketchbook.Open(mixedRing.Save(),catalog))),
            "M4.3 posições das emendas preservadas na reabertura após inversão");
        mixedRing.Undo();
        Assert(SameCuts(originalCuts,VerifySlices(mixedRing)),"M4.3 posição das emendas preservada na reconstrução");

        int wrapped=originStrokes.Count(WrapsInside);
        Assert(wrapped>0,"M4.3 a origem topológica pode estar no interior do traço de uma transição");
        Console.WriteLine($"M4.3 topologia · nó {mixedOrigin}, {wrapped} cortes internos; mesmos pontos após inversão, Undo e reabertura");

        Dictionary<string,double> CheckMixedPhases(Sketchbook book,bool control=false)
        {
            var (result,strokes)=Phases(book,fourLoopControl:control);
            var split=strokes.Where(stroke=>result.SlicesOf(stroke).Count==2).ToList();
            Assert(split.Count==4,"M4.3 anel misto: quatro traços divididos no Domain");
            var points=new Dictionary<string,double>();int closedCount=0;
            foreach(var stroke in split)
            {
                var slices=result.SlicesOf(stroke);
                var departure=slices.Single(slice=>slice.OriginNode==mixedOrigin);
                var arrival=slices.Single(slice=>slice.OriginNode==0);
                Assert(arrival.To==departure.From &&
                    ReferenceEquals(arrival.Stroke,departure.Stroke),"M4.3 um traço físico nos dois lados da emenda");
                var lap=result.Runs.Single(t=>t.Slices.Contains(departure));
                if(lap.Closed)
                {
                    closedCount++;
                    Assert(lap.Slices[0]==departure && lap.Slices[lap.Slices.Count-1]==arrival &&
                        lap.Slices.Count(s=>s.OriginNode!=0)==1,"M4.3 uma emenda topológica e uma volta fechada");
                    Assert(departure.PhaseAt(departure.From)==0 && arrival.PhaseAt(arrival.To)>0,
                        "M4.3 mesma amostra, fases de chegada e saída distintas");
                }
                else Assert(lap.Slices.Contains(arrival) &&
                    Math.Abs(arrival.PhaseAt(arrival.To)-departure.PhaseAt(departure.From))<1e-6,
                    "M4.3 traço aberto preserva C1 no nó, sem reinício de volta");
                string identity=$"{stroke.Boundary.Ordinal}:{Math.Round(Mid(stroke,departure.From).X,6)}:{Math.Round(Mid(stroke,departure.From).Z,6)}";
                for(int j=0;j<lap.Slices.Count;j++)
                {
                    var slice=lap.Slices[j];
                    if(j>0)
                    {
                        var before=lap.Slices[j-1];
                        Assert(Math.Abs(before.PhaseAt(before.To)-slice.PhaseAt(slice.From))<1e-6,
                            "M4.3 emenda de fase adicional no anel misto");
                    }
                    for(int i=0;i<slice.Count;i++)
                    {
                        int sample=slice.Sample(i);
                        var p=Mid(slice.Stroke,sample);
                        string key=$"{identity}:{Math.Round(p.X,6)}:{Math.Round(p.Z,6)}";
                        if(slice==departure && i==0)key+=":saída";
                        if(slice==arrival && i==slice.Count-1)key+=":chegada";
                        points[key]=slice.PhaseAt(sample);
                    }
                }
            }
            Assert(closedCount==(control?4:2),"M4.3 voltas fechadas conforme a continuidade física");
            return points;
        }
        var mixedBefore=CheckMixedPhases(mixedRing);
        var controlBefore=CheckMixedPhases(mixedRing,true);
        var mixedPhases=Phases(mixedRing);
        var mixedOriginalBytes=mixedRing.Save();

        Assert(mixedRing.Commit(mixedRing.Reverse(incident,out reverseMessage)),reverseMessage);
        var mixedAfter=CheckMixedPhases(mixedRing);
        var controlAfter=CheckMixedPhases(mixedRing,true);
        var sharedMixed=mixedBefore.Keys.Intersect(mixedAfter.Keys).ToList();
        Assert(sharedMixed.Count>4 && sharedMixed.Count(key=>key.EndsWith(":saída") || key.EndsWith(":chegada"))==8,
            "M4.3 comparar os dois lados de todas as quatro emendas após inversão");
        double mixedDrift=sharedMixed.Max(key=>Math.Abs(mixedBefore[key]-mixedAfter[key]));
        Assert(mixedDrift<=1e-6,"M4.3 anel misto: diferença após inversão "+mixedDrift);
        var sharedControl=controlBefore.Keys.Intersect(controlAfter.Keys).ToList();
        Assert(sharedControl.Count(k=>k.EndsWith(":saída") || k.EndsWith(":chegada"))==8,
            "M4.3 controle: duas fases nas quatro voltas");
        double controlDrift=sharedControl.Max(key=>Math.Abs(controlBefore[key]-controlAfter[key]));
        Assert(controlDrift<=1e-6,"M4.3 controle de quatro voltas: invariância");
        mixedRing.Undo();
        Assert(SamePhases(mixedBefore,CheckMixedPhases(mixedRing)) && SamePhases(controlBefore,CheckMixedPhases(mixedRing,true)),"M4.3 anel misto Undo");
        mixedRing.Redo();
        Assert(SamePhases(mixedAfter,CheckMixedPhases(mixedRing)) && SamePhases(controlAfter,CheckMixedPhases(mixedRing,true)),"M4.3 anel misto Redo");
        var mixedReopened=Sketchbook.Open(mixedRing.Save(),catalog);
        Assert(SamePhases(mixedAfter,CheckMixedPhases(mixedReopened)) &&
            SamePhases(controlAfter,CheckMixedPhases(mixedReopened,true)),
            "M4.3 anel misto reconstrução e reabertura");
        Console.WriteLine($"M4.3 anel misto · 2 voltas fechadas e 2 traços abertos; controle de 4 voltas, diferença máxima {controlDrift*1000:F6} mm; {sharedMixed.Count} pontos comparáveis após inversão; máximo {mixedDrift*1000:F6} mm; Undo, Redo e UWR1");
        Converge(ringBook,ringA.result,"anel homogêneo");
        Assert(dashes==403 && gaps==403,"M4.3 preservar a cobertura histórica de 403 traços e 403 vãos");
        Console.WriteLine($"M4.3 cobertura histórica · {dashes} traços e {gaps} vãos nas cordas; {refinedPatterns} pares completos com pontos de fase adaptativos");
        var mixedOriginal=Sketchbook.Open(mixedOriginalBytes,catalog);
        Converge(mixedOriginal,mixedPhases.result,"anel misto");
        Converge(mixedOriginal,Phases(mixedOriginal,fourLoopControl:true).result,"anel misto, controle de quatro voltas");

        // Mesmas redes, resolução, construção e encadeamento, com e sem preparar arcos.
        // A procedência usada pelo oráculo fica desligada durante a medição.
        var fixtures=new[]{lab,turn,sCurve,ringBook,mixedRing};
        (double Ms,long Bytes,long Retained,long Subdivisions,long Evaluations,int Samples) Benchmark(bool adaptive)
        {
            var probe=adaptive?new StrokeArcWork():null;
            long initial=GC.GetAllocatedBytesForCurrentThread();
            long started=Stopwatch.GetTimestamp();
            int count=0;
            foreach(var book in fixtures)
            {
                var marks=MarkingChains.Build(book.Layout);
                var strokes=Network(book,marks,arcWork:probe,prepare:adaptive,diagnostics:false);
                var result=StrokePhases.Compute(strokes,marks.Boundaries,!adaptive);
                Assert(result.Runs.Count>0,"M4.3 rede do ensaio de custo sem fases");
                count+=strokes.Sum(stroke=>stroke.Count);
            }
            return (1000d*(Stopwatch.GetTimestamp()-started)/Stopwatch.Frequency,
                GC.GetAllocatedBytesForCurrentThread()-initial,probe?.RetainedPayloadBytes??0,
                probe?.Subdivisions??0,probe?.Evaluations??0,count);
        }
        Benchmark(false);Benchmark(true);
        var chordBench=new List<(double Ms,long Bytes,long Retained,long Subdivisions,long Evaluations,int Samples)>();
        var arcBench=new List<(double Ms,long Bytes,long Retained,long Subdivisions,long Evaluations,int Samples)>();
        for(int i=0;i<11;i++)
        {
            if(i%2==0){chordBench.Add(Benchmark(false));arcBench.Add(Benchmark(true));}
            else{arcBench.Add(Benchmark(true));chordBench.Add(Benchmark(false));}
        }
        double Median(IEnumerable<double> values)=>values.OrderBy(v=>v).ElementAt(5);
        double P95(IEnumerable<double> values)=>values.OrderBy(v=>v).Last();
        var cb=chordBench[0];var ab=arcBench[0];
        Assert(cb.Samples==ab.Samples,"M4.3 custo: mesma quantidade de amostras da malha");
        Console.WriteLine($"M4.3 custo · {fixtures.Length} redes, {ab.Samples} amostras, 11 repetições; cordas {Median(chordBench.Select(x=>x.Ms)):F3} ms mediana / {P95(chordBench.Select(x=>x.Ms)):F3} ms p95 / {cb.Bytes} B alocados; adaptativo {Median(arcBench.Select(x=>x.Ms)):F3} ms mediana / {P95(arcBench.Select(x=>x.Ms)):F3} ms p95 / {ab.Bytes} B alocados; {ab.Subdivisions} subdivisões, {ab.Evaluations} avaliações, {ab.Retained} B úteis retidos");
        foreach(var entry in precision)
            Console.WriteLine($"M4.3 precisão {entry.Key} · terminal / intermediário / traço / vão (mm): atual {string.Join(" / ",entry.Value.Take(4).Select(x=>(x*1000).ToString("F6")))} | Domain {string.Join(" / ",entry.Value.Skip(4).Select(x=>(x*1000).ToString("F6")))}");
        Console.WriteLine($"M4.3 precisão · máximos do Domain: terminal {worstCandidateEnd*1000:F6} mm; fase intermediária {worstCandidateInterior*1000:F6} mm");

        Console.WriteLine($"M4.3 medidas separadas · desvio geométrico máximo arco-eixo {worstGeometric*1000:F6} mm; erro numérico terminal {worstAccumulated*1000:F6} mm ({worstChain}); erro numérico máximo por amostra {worstNumericSample*1000:F6} mm; soma da polilinha contra soma compensada {worstSummation*1000:E6} mm; inversão do anel {ringWorst*1000:F9} mm; reconstrução do anel {ringRebuild*1000:F9} mm; origem nó {originNode}, saída via {outgoing.Id}");
        Console.WriteLine($"M4.3 · arco e fase C1: {labPhases.result.Runs.Count} trechos no laboratório (inversão com {extraSamples} amostras novas de tesselação, fase igual nos pontos originais), {seams} emendas contínuas, semente no nascimento; dois modos com as mesmas fases; defasagem na curva de 90° {driftTurn:F3} m (prevista {expected:F3} m) e na curva em S {driftS:F3} m; anel: {ringCommon}/{ringMapA.Count} pontos comuns com a mesma fase após a inversão; dupla central que some e reaparece em 2 trechos com sementes próprias; inversão, Undo/Redo, reabertura e anel invariantes; convergência: {dashes} traços e {gaps} vãos dentro de ±1 cm (pior {worstDash*1000:F2} mm), maior erro acumulado {worstAccumulated*1000:F2} mm, {referenceSamples} amostras conferidas; referência fina com flecha máxima medida {worstSagitta*1000:F4} mm e autoconvergência (passo 1 cm × 2 cm) {worstSelf*1000:F4} mm");
        Assert(worstSagitta<=.001,"M4.3 referência com flecha ≤ 1 mm");
        Assert(worstSelf<=.0001,"M4.3 referência convergida");
        // Guarda regressões do experimento. O alvo de 1 mm ainda é proposta de produto.
        Assert(worstCandidateEnd<=.001 && worstCandidateInterior<=.001,
            "M4.3 Domain acima de 1 mm no comprimento acumulado ou fase intermediária");
        Assert(precision.Values.All(values=>values[6]<=.01 && values[7]<=.01),
            "M4.3 Domain acima da tolerância local de traço ou vão");

        // ---- M4.5a/b: preparação incremental idêntica, bit a bit, à preparação do zero ----
        (StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work) Generation(Sketchbook book,
            (StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work)? before=null)
        {
            var marks=MarkingChains.Build(book.Layout);
            var work=new StrokeArcWork(before?.Work);
            var strokes=Network(book,marks,arcWork:work,diagnostics:false);
            return (StrokePhases.Compute(strokes,marks.Boundaries,previous:before?.Result),strokes,work);
        }
        var refinedProperty=typeof(ResolvedStroke).GetProperty("RefinedIntervals",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        double[] Intervals(ResolvedStroke stroke)=>(double[])refinedProperty.GetValue(stroke);
        bool Bits(IEnumerable<double> a,IEnumerable<double> b)=>a.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(b.Select(BitConverter.DoubleToInt64Bits));
        void Identical((StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work) incremental,
            (StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work) fresh,string what)
        {
            Assert(incremental.Strokes.Count==fresh.Strokes.Count && incremental.Result.Runs.Count==fresh.Result.Runs.Count,"M4.5 mesma estrutura: "+what);
            for(int i=0;i<fresh.Strokes.Count;i++)
            {
                var x=incremental.Strokes[i];var y=fresh.Strokes[i];
                Assert(x.Boundary.Equals(y.Boundary) && x.StrokeIndex==y.StrokeIndex && x.Count==y.Count &&
                    Bits(Intervals(x),Intervals(y)),"M4.5 mesmos intervalos de arco: "+what);
                var a=incremental.Result.SlicesOf(x);var b=fresh.Result.SlicesOf(y);
                Assert(a.Count==b.Count,"M4.5 mesmos cortes: "+what);
                for(int j=0;j<a.Count;j++)
                    Assert(a[j].From==b[j].From && a[j].To==b[j].To && a[j].OriginNode==b[j].OriginNode &&
                        Enumerable.Range(Math.Min(a[j].From,a[j].To),a[j].Count).All(k=>BitConverter.DoubleToInt64Bits(a[j].PhaseAt(k))==BitConverter.DoubleToInt64Bits(b[j].PhaseAt(k))),
                        "M4.5 mesmas fases: "+what);
            }
            for(int t=0;t<fresh.Result.Runs.Count;t++)
                Assert(incremental.Result.Runs[t].Closed==fresh.Result.Runs[t].Closed &&
                    incremental.Result.Runs[t].Seed.Equals(fresh.Result.Runs[t].Seed) &&
                    incremental.Result.Runs[t].Slices.Count==fresh.Result.Runs[t].Slices.Count,"M4.5 mesmos trechos: "+what);
        }
        var incrementalLog=new List<string>();
        // Corredor do ensaio do M4.5: curva inicial, duas transições de perfil e vias retas.
        var corridor=new Sketchbook(catalog);
        Add(corridor,"four-lane-arterial",new Point(-160,40),new Point(-80,0),new Point(0,0));
        for(int j=0;j<7;j++)Straight(corridor,j==3 || j==4?"avenida-canteiro":"four-lane-arterial",j*120,0,j*120+120,0);
        var g0=Generation(corridor);
        Assert(g0.Work.ReusedStrokes==0 && g0.Result.ReusedRuns==0,"M4.5 primeira preparação sem memória");
        var g1=Generation(corridor,g0);
        Identical(g1,g0,"sem edição");
        Assert(g1.Work.ComputedStrokes==0 && g1.Work.ReusedStrokes==g0.Work.ComputedStrokes && g1.Work.Subdivisions==0 &&
            g1.Work.CurrentSubdivisions==g0.Work.Subdivisions && g1.Result.RecomputedRuns==0 && g1.Result.ReusedRuns==g0.Result.Runs.Count,
            "M4.5 sem edição: todos os arcos e fases reaproveitados");
        Assert(g1.Strokes.Zip(g0.Strokes,(x,y)=>ReferenceEquals(Intervals(x),Intervals(y))).All(x=>x),"M4.5 o mesmo vetor de intervalos é compartilhado");
        incrementalLog.Add($"sem edição {g1.Work.ReusedStrokes}/{g1.Strokes.Count} arcos e {g1.Result.ReusedRuns}/{g1.Result.Runs.Count} trechos reaproveitados");
        // Edição local: espelha a ponta livre da curva (mesmo comprimento do eixo, arcos laterais trocados).
        long head=corridor[0].StartId;var firstRoad=corridor[0];var secondRoad=corridor[1];
        Assert(corridor.Commit(corridor.Move(head,new Point(-160,-40),out var moveError)),"M4.5 edição local "+moveError);
        var g2=Generation(corridor,g1);var f2=Generation(corridor);
        Identical(g2,f2,"edição local");
        Assert(ReferenceEquals(corridor.Road(secondRoad.Id),secondRoad),"M4.5 a segunda via não muda");
        Assert(g2.Work.ComputedStrokes>0 && g2.Work.ReusedStrokes>0 && g2.Work.ComputedStrokes<g2.Strokes.Count,"M4.5 edição local reintegra só os traços alterados");
        Assert(g2.Result.DownstreamSlices>0,"M4.5 edição local propaga a fase a jusante");
        // Mudança de fase sem mudança da geometria: traços a jusante reaproveitam o arco e mudam a fase.
        int phaseOnly=0;
        for(int i=0;i<g2.Strokes.Count;i++)
        {
            var st=g2.Strokes[i];
            if(st.Boundary.Transition || st.Boundary.Owner!=secondRoad.Id)continue;
            var old=g1.Strokes.Single(x=>x.Boundary.Equals(st.Boundary) && x.StrokeIndex==st.StrokeIndex);
            Assert(ReferenceEquals(Intervals(old),Intervals(st)),"M4.5 a jusante: mesmo arco");
            var now=g2.Result.SlicesOf(st)[0];var before=g1.Result.SlicesOf(old)[0];
            if(BitConverter.DoubleToInt64Bits(now.PhaseAt(now.From))!=BitConverter.DoubleToInt64Bits(before.PhaseAt(before.From)))phaseOnly++;
        }
        Assert(phaseOnly>0,"M4.5 a jusante: alguma fase mudou sem mudar a geometria");
        incrementalLog.Add($"edição local {g2.Work.ComputedStrokes} arcos integrados e {g2.Work.ReusedStrokes} reaproveitados; {g2.Result.RecomputedRuns} trechos recalculados ({g2.Result.DownstreamSlices} partes a jusante só pela fase, {phaseOnly} traços da segunda via com fase nova) e {g2.Result.ReusedRuns} reaproveitados");
        // Undo e Redo encadeados sobre a geração anterior.
        corridor.Undo();var g3=Generation(corridor,g2);Identical(g3,Generation(corridor),"Undo");Identical(g3,g0,"Undo igual ao original");
        corridor.Redo();var g4=Generation(corridor,g3);Identical(g4,Generation(corridor),"Redo");Identical(g4,f2,"Redo igual à edição");
        // Mudança de comprimento a montante: mesma geometria a jusante, fases deslocadas.
        Assert(corridor.Commit(corridor.Move(head,new Point(-200,40),out moveError)),"M4.5 alongamento "+moveError);
        var g5=Generation(corridor,g4);Identical(g5,Generation(corridor),"alongamento a montante");
        // Edição global: tudo muda, nada é reaproveitado indevidamente.
        var ids=Enumerable.Range(0,corridor.Count).Select(i=>corridor[i].Id).ToArray();
        Assert(corridor.Commit(corridor.MoveGroup(ids,Array.Empty<long>(),new Point(19,17),out moveError,out _)),"M4.5 global "+moveError);
        var g6=Generation(corridor,g5);Identical(g6,Generation(corridor),"edição global");
        Assert(g6.Work.ReusedStrokes==0 && g6.Result.ReusedRuns==0,"M4.5 edição global não reaproveita arcos de outra posição");
        incrementalLog.Add($"edição global {g6.Work.ComputedStrokes} arcos integrados, nenhum reaproveitado");
        // Mesma via, amostragem diferente: a travessia muda as estacas sem mudar o Alignment.
        // Inversão do eixo, anel e anel misto: reconstrução incremental igual à do zero.
        foreach(var (book,name) in new[]{(ringBook,"anel"),(Sketchbook.Open(mixedOriginalBytes,catalog),"anel misto"),(lab,"laboratório"),(sCurve,"curva em S")})
        {
            var a=Generation(book);var b=Generation(book,a);Identical(b,a,name+" sem edição");
            long lowest=Enumerable.Range(0,book.Count).Select(i=>book[i].Id).Min();
            Assert(book.Commit(book.Reverse(lowest,out var why)),"M4.5 inversão "+why);
            var c=Generation(book,b);Identical(c,Generation(book),name+" inversão");
            book.Undo();var d=Generation(book,c);Identical(d,Generation(book),name+" Undo da inversão");Identical(d,a,name+" Undo igual ao original");
            var reopened=Sketchbook.Open(book.Save(),catalog);
            Identical(Generation(reopened,d),Generation(reopened),name+" reabertura do UWR1");
        }
        // M4.5d: o ponto comum entre intervalos vizinhos é avaliado uma vez. Mesmas redes da
        // referência do M4.3, com e sem o reaproveitamento: intervalos idênticos bit a bit e as
        // mesmas subdivisões; só cai o número de avaliações.
        var shareField=typeof(StrokeArcWork).GetField("ShareEndpoints",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        long sharedEvaluations=0,separateEvaluations=0,sharedSubdivisions=0,separateSubdivisions=0;int comparedStrokes=0;
        foreach(var book in new[]{lab,turn,sCurve,ringBook,mixedRing,corridor})
        {
            var marks=MarkingChains.Build(book.Layout);
            var shared=new StrokeArcWork();var separate=new StrokeArcWork();shareField.SetValue(separate,false);
            var x=Network(book,marks,arcWork:shared,diagnostics:false);var y=Network(book,marks,arcWork:separate,diagnostics:false);
            Assert(x.Count==y.Count,"M4.5d mesma quantidade de traços");
            for(int i=0;i<x.Count;i++)Assert(Bits(Intervals(x[i]),Intervals(y[i])),"M4.5d intervalos idênticos com o ponto comum reaproveitado");
            comparedStrokes+=x.Count;
            sharedEvaluations+=shared.Evaluations;separateEvaluations+=separate.Evaluations;
            sharedSubdivisions+=shared.Subdivisions;separateSubdivisions+=separate.Subdivisions;
        }
        Assert(sharedSubdivisions==separateSubdivisions && sharedEvaluations<separateEvaluations,"M4.5d mesmas subdivisões, menos avaliações");
        incrementalLog.Add($"ponto comum: {comparedStrokes} traços idênticos bit a bit, {sharedSubdivisions} subdivisões nos dois casos, avaliações {separateEvaluations} → {sharedEvaluations}");
        // M4.5d: fases só na região afetada. A rede reaproveita os traços das peças inalteradas
        // (mesmo critério do plano do cliente: mesma via ou transição, recortes, coordenada da cadeia
        // e relações das divisas), e o resultado incremental é comparado bit a bit com o do zero.
        var refinedSetter=refinedProperty;
        int chainReuse=0,chainBuilt=0;
        (StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work,MarkingChains Marks,
            Dictionary<(bool,long),(object source,double a,double b,(double,bool) pa,(double,bool) pb,List<ResolvedStroke> list)> Pieces) Reusing(Sketchbook book,
            (StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work,MarkingChains Marks,
            Dictionary<(bool,long),(object source,double a,double b,(double,bool) pa,(double,bool) pb,List<ResolvedStroke> list)> Pieces)? before=null)
        {
            var layout=book.Layout;var marks=MarkingChains.Build(layout,before?.Marks);var work=new StrokeArcWork(before?.Work);
            var pieces=new Dictionary<(bool,long),(object,double,double,(double,bool),(double,bool),List<ResolvedStroke>)>();
            var all=new List<ResolvedStroke>();
            bool Same(List<ResolvedStroke> old)=>old.All(x=>marks.Boundaries.SameRelations(before.Value.Marks.Boundaries,x.Boundary));
            for(int r=0;r<book.Count;r++)
            {
                var road=book[r];var key=(false,road.Id);
                double ta=layout.Trim(road.Id,true),tb=layout.Trim(road.Id,false);var phase=marks.Phase(road.Id);
                if(before!=null && before.Value.Pieces.TryGetValue(key,out var old) && ReferenceEquals(old.source,road) &&
                    old.a.Equals(ta) && old.b.Equals(tb) && old.pa.Equals(phase) && Same(old.list))
                {work.Carry(old.list);pieces.Add(key,old);all.AddRange(old.list);continue;}
                var bands=catalog[road.ProfileId];
                var rows=new List<(Point left,Point right,double distance)>();layout.Sections(road,rows);
                Assert(RoadSection.TryCreate(bands,road.Path.Width,out var section,out _),"seção");
                var list=new List<ResolvedStroke>();
                var res=resolver.ResolveRoad(road,bands);
                for(int k=1;k<bands.Length;k++)foreach(var m in res[k].Where(x=>x.State==MarkingState.Drawn))
                    list.AddRange(StrokeBuilder.OnRoad(road.Path,section,k,m.Group,m.Target,rows,0,rows.Count-1,d=>marks.Coordinate(road,d),marks.Boundaries,null,work));
                pieces.Add(key,(road,ta,tb,phase,default,list));all.AddRange(list);
            }
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var key=(true,pair.Key);
                var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                var pa=marks.Phase(ra.Id);var pb=marks.Phase(rb.Id);
                if(before!=null && before.Value.Pieces.TryGetValue(key,out var old) && ReferenceEquals(old.source,patch) &&
                    old.pa.Equals(pa) && old.pb.Equals(pb) && Same(old.list))
                {work.Carry(old.list);pieces.Add(key,old);all.AddRange(old.list);continue;}
                var list=new List<ResolvedStroke>();
                for(int k=1;k<patch.Strips.Count;k++)
                {
                    var t=resolver.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                    var keyA=t.SideA[k].FirstOrDefault(x=>x.State==MarkingState.Drawn)?.Group;var keyB=t.SideB[k].FirstOrDefault(x=>x.State==MarkingState.Drawn)?.Group;
                    if(keyA==null && keyB==null)continue;
                    list.AddRange(StrokeBuilder.OnTransition(patch,k,keyA,keyB,BoundaryRef.OnTransition(pair.Key,k),
                        row=>marks.Coordinate(row.RoadId==patch.RoadA?ra:rb,row.Station),marks.Boundaries,null,work));
                }
                pieces.Add(key,(patch,0,0,pa,pb,list));all.AddRange(list);
            }
            return (StrokePhases.Compute(all,marks.Boundaries,previous:before?.Result),all,work,marks,pieces);
        }
        void SameAsFresh((StrokePhases.Result Result,List<ResolvedStroke> Strokes,StrokeArcWork Work,MarkingChains Marks,
            Dictionary<(bool,long),(object source,double a,double b,(double,bool) pa,(double,bool) pb,List<ResolvedStroke> list)> Pieces) x,Sketchbook book,string what)
        {
            var fresh=Reusing(book);
            Identical((x.Result,x.Strokes,x.Work),(fresh.Result,fresh.Strokes,fresh.Work),what);
            // M4.5e: cadeias incrementais iguais às do zero (ligações na mesma ordem, coordenadas,
            // sentido, origem e relações de cada divisa).
            var a=x.Marks;var b=fresh.Marks;
            Assert(a.Count==b.Count && a.Boundaries.Links.SequenceEqual(b.Boundaries.Links),"M4.5e mesmas ligações: "+what);
            for(int r=0;r<book.Count;r++)Assert(a.Phase(book[r].Id).Equals(b.Phase(book[r].Id)),"M4.5e mesma coordenada de cadeia: "+what);
            foreach(var boundary in a.Boundaries.Links.SelectMany(l=>new[]{l.From,l.To}).Concat(x.Strokes.Select(st=>st.Boundary)).Distinct())
                Assert(a.Boundaries.SameRelations(b.Boundaries,boundary),"M4.5e mesmas relações: "+what);
            chainReuse+=a.ReusedSequences;chainBuilt+=a.BuiltSequences;
        }
        int inheritedLocal=0,affectedLocal=0,fullRecomputes=0,incrementalSteps=0;
        void Track(StrokePhases.Result r){incrementalSteps++;if(r.FullRecompute)fullRecomputes++;}
        {
            var book=new Sketchbook(catalog);
            Add(book,"four-lane-arterial",new Point(-160,40),new Point(-80,0),new Point(0,0));
            for(int j=0;j<7;j++)Straight(book,j==3 || j==4?"avenida-canteiro":"four-lane-arterial",j*120,0,j*120+120,0);
            long headNode=book[0].StartId;
            var r0=Reusing(book);var r1=Reusing(book,r0);SameAsFresh(r1,book,"M4.5d sem edição");
            Assert(r1.Result.InheritedRuns==r0.Result.Runs.Count && !r1.Result.FullRecompute,"M4.5d sem edição herda todos os trechos");
            Assert(book.Commit(book.Move(headNode,new Point(-160,-40),out var err)),"M4.5d edição "+err);
            var r2=Reusing(book,r1);SameAsFresh(r2,book,"M4.5d edição local");Track(r2.Result);
            book.Undo();var r3=Reusing(book,r2);SameAsFresh(r3,book,"M4.5d Undo");Track(r3.Result);
            book.Redo();var r4=Reusing(book,r3);SameAsFresh(r4,book,"M4.5d Redo");Track(r4.Result);
            Assert(book.Commit(book.Move(headNode,new Point(-200,40),out err)),"M4.5d alongamento "+err);
            var r5=Reusing(book,r4);SameAsFresh(r5,book,"M4.5d alongamento a montante");Track(r5.Result);
            var roadIds=Enumerable.Range(0,book.Count).Select(i=>book[i].Id).ToArray();
            Assert(book.Commit(book.MoveGroup(roadIds,Array.Empty<long>(),new Point(19,17),out err,out _)),"M4.5d global "+err);
            var r6=Reusing(book,r5);SameAsFresh(r6,book,"M4.5d edição global");Track(r6.Result);
            book.Undo();var r7=Reusing(book,r6);SameAsFresh(r7,book,"M4.5d Undo global");Track(r7.Result);
            Assert(book.Commit(book.Reverse(roadIds.Min(),out err)),"M4.5d inversão "+err);
            var r8=Reusing(book,r7);SameAsFresh(r8,book,"M4.5d inversão");Track(r8.Result);
            book.Undo();var r9=Reusing(book,r8);SameAsFresh(r9,book,"M4.5d Undo da inversão");Track(r9.Result);
            var reopened=Sketchbook.Open(book.Save(),catalog);SameAsFresh(Reusing(reopened,r9),reopened,"M4.5d reabertura do UWR1");
        }
        // 31 junções em T: a edição local herda os trechos das outras junções.
        {
            var book=new Sketchbook(catalog);
            for(int i=0;i<31;i++)
            {
                Add(book,"avenida-canteiro",new Point(-100,200*i),new Point(0,200*i),new Point(100,200*i));
                Add(book,"local-mao-dupla",new Point(0,200*i-100),new Point(0,200*i-50),new Point(0,200*i));
            }
            long node=book[0].EndId;
            var t0=Reusing(book);
            Assert(book.Commit(book.Move(node,new Point(2,1),out var err)),"M4.5d 31 junções "+err);
            var t1=Reusing(book,t0);SameAsFresh(t1,book,"M4.5d 31 junções edição local");Track(t1.Result);
            inheritedLocal=t1.Result.InheritedRuns;affectedLocal=t1.Result.AffectedBoundaries;
            Assert(!t1.Result.FullRecompute && inheritedLocal>0,"M4.5d 31 junções: região isolada");
            book.Undo();var t2=Reusing(book,t1);SameAsFresh(t2,book,"M4.5d 31 junções Undo");Track(t2.Result);
            book.Redo();var t3=Reusing(book,t2);SameAsFresh(t3,book,"M4.5d 31 junções Redo");Track(t3.Result);
            incrementalLog.Add($"fases por região: 31 junções, edição local herdou {inheritedLocal} de {t1.Result.Runs.Count} trechos ({affectedLocal} divisas afetadas)");
        }
        // Anéis homogêneo e misto: inversão da via de menor ID, Undo, Redo e reabertura.
        foreach(var mixed in new[]{false,true})
        {
            var book=new Sketchbook(catalog);
            var pts=new[]{new Point(150,0),new Point(0,150),new Point(-150,0),new Point(0,-150)};
            var ctl=new[]{new Point(150,150),new Point(-150,150),new Point(-150,-150),new Point(150,-150)};
            for(int i=0;i<4;i++)Add(book,mixed && i==3?"avenida-canteiro":"four-lane-arterial",pts[i],ctl[i],pts[(i+1)%4]);
            string name=mixed?"anel misto":"anel";
            var a0=Reusing(book);
            long low=Enumerable.Range(0,book.Count).Select(i=>book[i].Id).Min();
            Assert(book.Commit(book.Reverse(low,out var err)),"M4.5d "+name+" "+err);
            var a1=Reusing(book,a0);SameAsFresh(a1,book,"M4.5d "+name+" inversão");Track(a1.Result);
            book.Undo();var a2=Reusing(book,a1);SameAsFresh(a2,book,"M4.5d "+name+" Undo");Track(a2.Result);
            book.Redo();var a3=Reusing(book,a2);SameAsFresh(a3,book,"M4.5d "+name+" Redo");Track(a3.Result);
            var reopened=Sketchbook.Open(book.Save(),catalog);SameAsFresh(Reusing(reopened,a3),reopened,"M4.5d "+name+" reabertura");
        }
        // Ligação nova entre um traço estável e um reconstruído que antes não se emendavam: a
        // segunda via começa uma amostra adiante na geração anterior (sem emenda) e no ponto certo
        // na seguinte. O trecho estável precisa ser refeito; herdá-lo daria um resultado errado.
        {
            var pair=new Sketchbook(catalog);
            Straight(pair,"four-lane-arterial",0,0,100,0);Straight(pair,"four-lane-arterial",100,0,200,0);
            var marks=MarkingChains.Build(pair.Layout);var work=new StrokeArcWork();
            List<ResolvedStroke> Strokes(PhysicalRoad road,bool shift)
            {
                var bands=catalog[road.ProfileId];var rows=new List<(Point left,Point right,double distance)>();pair.Layout.Sections(road,rows);
                if(shift)rows[0]=(rows[0].left+new Point(1,0),rows[0].right+new Point(1,0),rows[0].distance);
                int first=0;
                Assert(RoadSection.TryCreate(bands,road.Path.Width,out var section,out _),"seção");
                var list=new List<ResolvedStroke>();var res=resolver.ResolveRoad(road,bands);
                for(int k=1;k<bands.Length;k++)foreach(var m in res[k].Where(x=>x.State==MarkingState.Drawn))
                    list.AddRange(StrokeBuilder.OnRoad(road.Path,section,k,m.Group,m.Target,rows,first,rows.Count-1,d=>marks.Coordinate(road,d),marks.Boundaries,null,work));
                return list;
            }
            var stable=Strokes(pair[0],false);var shifted=Strokes(pair[1],true);var joined=Strokes(pair[1],false);
            var before=StrokePhases.Compute(stable.Concat(shifted).ToList(),marks.Boundaries);
            var after=StrokePhases.Compute(stable.Concat(joined).ToList(),marks.Boundaries,previous:before);
            var zero=StrokePhases.Compute(stable.Concat(joined).ToList(),marks.Boundaries);
            Assert(zero.Runs.Count<before.Runs.Count,"M4.5d controle: a emenda nova junta trechos");
            Identical((after,stable.Concat(joined).ToList(),work),(zero,stable.Concat(joined).ToList(),work),"M4.5d emenda nova entre traço estável e reconstruído");
            incrementalLog.Add($"emenda nova entre traço estável e reconstruído: {before.Runs.Count} → {zero.Runs.Count} trechos, incremental idêntico ({(after.FullRecompute?"cálculo completo":"região isolada")})");
        }
        incrementalLog.Add($"{incrementalSteps} passos incrementais idênticos ao cálculo do zero, {fullRecomputes} recaíram no cálculo completo; cadeias: {chainReuse} herdadas e {chainBuilt} montadas, iguais às do zero");
        // M4.5b: candidatos examinados pelo índice de divisas contra todos os pares.
        long allPairs=(long)g0.Result.Runs.Sum(t=>t.Slices.Count)*(g0.Result.Runs.Sum(t=>t.Slices.Count)-1);
        incrementalLog.Add($"encadeamento examinou {g0.Result.CandidatePairs} pares de {allPairs} possíveis no corredor");
        Console.WriteLine("M4.5 incremental · "+string.Join("; ",incrementalLog)+"; inversão, Undo/Redo, reabertura, anel e anel misto idênticos à preparação do zero");
    }

    // M4.2: ResolvedStroke. Geometria igual à fórmula anterior, coordenada do eixo, emendas e ligações.
    private static void CheckResolvedStrokes(string root,Dictionary<string,Band[]> catalog)
    {
        var resolver=(SemanticMarkingResolver)MarkingResolvers.Load(Path.Combine(root,"packs"),"usa",catalog).Resolver;
        int roadStrokes=0,samples=0;
        // 1. Vias em curva: bordas do traço = borda esquerda + (direita − esquerda)·(x + extent/W), como antes.
        foreach(var entry in catalog)
        {
            var book=new Sketchbook(catalog);var bands=entry.Value;double width=bands.Sum(b=>b.width);
            Assert(Alignment.TryCreate(new Point(0,0),new Point(80,60),new Point(160,0),width,out var path,out var why),why);
            Assert(book.Commit(book.Propose(entry.Key,path,out why)),why);
            var road=book[0];var layout=book.Layout;var marks=MarkingChains.Build(layout);
            var rows=new List<(Point left,Point right,double distance)>();layout.Sections(road,rows);
            Assert(RoadSection.TryCreate(bands,road.Path.Width,out var section,out _),"seção");
            var results=resolver.ResolveRoad(road,bands);
            for(int k=1;k<bands.Length;k++)
                foreach(var r in results[k].Where(x=>x.State==MarkingState.Drawn))
                {
                    var strokes=StrokeBuilder.OnRoad(road.Path,section,k,r.Group,r.Target,rows,0,rows.Count-1,d=>marks.Coordinate(road,d),marks.Boundaries);
                    Assert(strokes.Count==r.Group.Strokes.Count,"M4.2 um ResolvedStroke por traço do grupo");
                    double x=bands.Take(k).Sum(b=>b.width)/road.Path.Width;
                    foreach(var stroke in strokes)
                    {
                        var e=r.Group.Extent(stroke.StrokeIndex,bands[k-1].width,bands[k].width);
                        Assert(stroke.Boundary.Equals(r.Target) && stroke.Spec.Equals(r.Group.Strokes[stroke.StrokeIndex]) && stroke.Count==rows.Count,"M4.2 identidade e especificação do traço");
                        for(int i=0;i<rows.Count;i++)
                        {
                            var across=rows[i].right-rows[i].left;
                            var a=rows[i].left+across*(x+e.From/road.Path.Width);var b=rows[i].left+across*(x+e.To/road.Path.Width);
                            Assert((stroke.Left[i]-a).Length<1e-12 && (stroke.Right[i]-b).Length<1e-12 && !stroke.Degenerate[i],"M4.2 geometria do traço igual à anterior");
                            Assert(stroke.Coordinates[i]==marks.Coordinate(road,rows[i].distance) && stroke.Heights[i]==road.Path.HeightAt(rows[i].distance),"M4.2 coordenada do eixo e altura");
                            samples++;
                        }
                        roadStrokes++;
                    }
                }
        }
        // 2. Transições: o traço da transição começa onde o da via A termina quando o grupo é o mesmo;
        // ligações geométricas registradas, sem presumir continuidade quando o grupo muda.
        int seams=0,runs=0,branches=0;
        foreach(var (a,b) in new[]{("local-mao-dupla","avenida-canteiro"),("avenida-canteiro","local-mao-dupla"),
            ("four-lane-arterial","avenida-canteiro"),("tree-lined-local","grand-boulevard")})
        {
            var book=new Sketchbook(catalog);
            foreach(var (id,x0,x1) in new[]{(a,0.0,150.0),(b,150.0,300.0)})
            {
                Assert(Alignment.TryCreate(new Point(x0,0),new Point((x0+x1)*.5,0),new Point(x1,0),catalog[id].Sum(z=>z.width),out var path,out var e),e);
                Assert(book.Commit(book.Propose(id,path,out e)),id+" "+e);
            }
            var layout=book.Layout;var marks=MarkingChains.Build(layout);var chains=marks.Boundaries;
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                var t=resolver.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                var rowsA=new List<(Point left,Point right,double distance)>();layout.Sections(ra,rowsA);
                Assert(RoadSection.TryCreate(catalog[ra.ProfileId],ra.Path.Width,out var sectionA,out _),"seção A");
                var roadResults=resolver.ResolveRoad(ra,catalog[ra.ProfileId]);
                for(int k=1;k<patch.Strips.Count;k++)
                {
                    var keyA=t.SideA[k].FirstOrDefault(r=>r.State==MarkingState.Drawn)?.Group;
                    var keyB=t.SideB[k].FirstOrDefault(r=>r.State==MarkingState.Drawn)?.Group;
                    if(keyA==null && keyB==null)continue;
                    var target=BoundaryRef.OnTransition(pair.Key,k);
                    var strokes=StrokeBuilder.OnTransition(patch,k,keyA,keyB,target,row=>marks.Coordinate(row.RoadId==patch.RoadA?ra:rb,row.Station),chains);
                    runs+=strokes.Count;
                    var roadSide=chains.Previous(target).Concat(chains.Next(target)).Single(x=>!x.Transition && x.Owner==ra.Id);
                    foreach(var stroke in strokes)Assert(stroke.Boundary.Equals(target) && stroke.Linked.Contains(roadSide),"M4.2 ligação geométrica registrada no traço");
                    if(chains.Next(roadSide).Concat(chains.Previous(roadSide)).Count(x=>x.Transition)>1)branches++;
                    // Emenda com a via A: só quando a via desenha a mesma divisa com o mesmo grupo.
                    int kRoad=ra.StartId<ra.EndId?roadSide.Ordinal:catalog[ra.ProfileId].Length-roadSide.Ordinal;
                    var roadDrawn=kRoad>0 && kRoad<catalog[ra.ProfileId].Length?roadResults[kRoad].FirstOrDefault(r=>r.State==MarkingState.Drawn):null;
                    if(roadDrawn==null || keyA==null || !roadDrawn.Group.Equals(keyA))continue;
                    var roadStrokes2=StrokeBuilder.OnRoad(ra.Path,sectionA,kRoad,roadDrawn.Group,roadDrawn.Target,rowsA,0,rowsA.Count-1,d=>marks.Coordinate(ra,d),chains);
                    foreach(var stroke in strokes.Where(s=>!s.Degenerate[0]))
                    {
                        var match=roadStrokes2.Single(s=>s.StrokeIndex==stroke.StrokeIndex);
                        // A via A termina na estaca do recorte: a ponta da via que encosta no nó.
                        int end=ra.EndId==pair.Key?match.Count-1:0;
                        double gap=Math.Min((match.Left[end]-stroke.Left[0]).Length,(match.Right[end]-stroke.Left[0]).Length);
                        double coordinateGap=Math.Abs(match.Coordinates[end]-stroke.Coordinates[0]);
                        Assert((match.Left[end]-stroke.Left[0]).Length<1e-6 || (match.Left[end]-stroke.Right[0]).Length<1e-6,$"M4.2 emenda via → transição {a} → {b} borda {k}");
                        Assert(coordinateGap<1e-9,"M4.2 coordenada contínua na emenda");
                        seams++;
                    }
                }
            }
        }
        Assert(branches>0,"M4.2 ramificação presente nos cenários (canteiro que nasce)");
        Console.WriteLine($"M4.2 · ResolvedStroke: {roadStrokes} traços de via ({samples} amostras) iguais à fórmula anterior com a coordenada do eixo; {runs} traços de transição; {seams} emendas via → transição contínuas em posição e coordenada; {branches} divisas com ligação ramificada tratadas como relação geométrica");
    }

    // M4.1: cadeias de divisa e sentido canônico dos anéis.
    private static void CheckBoundaryChains(Dictionary<string,Band[]> catalog)
    {
        // Posição no mundo de uma divisa de via (índice k no referencial do eixo) numa estaca.
        Point WorldOf(PhysicalRoad road,int k,double station)
        {
            var bands=catalog[road.ProfileId];double offset=0;for(int j=0;j<k;j++)offset+=bands[j].width;
            var row=JunctionLayout.Section(road.Path,station);
            return row.left+(row.right-row.left)*(offset/road.Path.Width);
        }
        int LocalIndex(PhysicalRoad road,BoundaryRef b)=>road.StartId<road.EndId?b.Ordinal:catalog[road.ProfileId].Length-b.Ordinal;
        Alignment Path(string id,Point a,Point c,Point b)
        {
            Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(z=>z.width),out var path,out var why),why);return path;
        }
        void Add(Sketchbook book,string id,double x0,double z0,double x1,double z1)=>
            Assert(book.Commit(book.Propose(id,Path(id,new Point(x0,z0),new Point((x0+x1)*.5,(z0+z1)*.5),new Point(x1,z1)),out var e)),id+" "+e);
        // 1. Transições: cada borda da transição liga a divisa certa de cada via, na emenda geométrica.
        int transitionLinks=0;double worst=0;
        foreach(var (a,b) in new[]{("local-mao-dupla","avenida-canteiro"),("avenida-canteiro","local-mao-dupla"),
            ("local-mao-dupla","bike-collector"),("four-lane-arterial","avenida-canteiro"),
            ("one-way-collector","one-way-arterial"),("tree-lined-local","grand-boulevard")})
            foreach(bool flip in new[]{false,true})
            {
                var book=new Sketchbook(catalog);
                if(!flip){Add(book,a,0,0,150,0);Add(book,b,150,0,300,0);}
                else{Add(book,a,150,0,0,0);Add(book,b,300,0,150,0);} // eixos desenhados no sentido oposto
                var chains=MarkingChains.Build(book.Layout).Boundaries;
                foreach(var pair in book.Layout.Nodes)
                {
                    var patch=pair.Value[0].Patch;
                    if(patch==null || !patch.IsTransition)continue;
                    var rows=patch.Rows;var first=rows[0];var lastRow=rows[rows.Count-1];
                    var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                    for(int t=0;t<=patch.Strips.Count;t++)
                    {
                        var middle=BoundaryRef.OnTransition(pair.Key,t);
                        var around=chains.Previous(middle).Concat(chains.Next(middle)).ToList();
                        Assert(around.Count==2,$"M4.1 borda {t} da transição {a} → {b} ligada às duas vias");
                        var onA=around.Single(r=>!r.Transition && r.Owner==ra.Id);var onB=around.Single(r=>!r.Transition && r.Owner==rb.Id);
                        double da=(first.Edges[t]-WorldOf(ra,LocalIndex(ra,onA),first.Station)).Length;
                        double db=(lastRow.Edges[t]-WorldOf(rb,LocalIndex(rb,onB),lastRow.Station)).Length;
                        worst=Math.Max(worst,Math.Max(da,db));
                        Assert(da<1e-6 && db<1e-6,$"M4.1 emenda geométrica {a} → {b} borda {t} (eixos {(flip?"invertidos":"diretos")}): {da} / {db}");
                        transitionLinks++;
                    }
                }
            }
        // 2. Nó em linha sem transição (divisão de uma via): divisa c liga a divisa c, no mesmo ponto.
        var line=new Sketchbook(catalog);Add(line,"avenida-canteiro",0,0,300,0);
        Assert(line.Commit(line.Split(line[0].Id,new Point(120,0),out var splitWhy)),"divisão "+splitWhy);
        var lineChains=MarkingChains.Build(line.Layout).Boundaries;
        var r0=line[0];var r1=line[1];int n=catalog["avenida-canteiro"].Length;int inline=0;
        for(int k=0;k<=n;k++)
        {
            var from=BoundaryRef.OnRoad(r0,k,n);
            var to=lineChains.Next(from).Concat(lineChains.Previous(from)).Single(x=>x.Owner==r1.Id);
            double station0=r0.EndId==r1.StartId||r0.EndId==r1.EndId?r0.Path.Length:0;
            double station1=r1.StartId==r0.EndId||r1.StartId==r0.StartId?0:r1.Path.Length;
            Assert((WorldOf(r0,LocalIndex(r0,from),station0)-WorldOf(r1,LocalIndex(r1,to),station1)).Length<1e-6,"M4.1 nó em linha: mesma divisa física");
            inline++;
        }
        // 3. Invariâncias: o conjunto de ligações (identidades) é o mesmo após reconstrução, inversão de
        // uma via simétrica, Undo/Redo e reabertura do UWR1.
        HashSet<string> LinkSet(Sketchbook book)=>new HashSet<string>(MarkingChains.Build(book.Layout).Boundaries.Links.Select(l=>l.From+"→"+l.To));
        var city=new Sketchbook(catalog);
        Add(city,"local-mao-dupla",0,0,150,0);Add(city,"avenida-canteiro",150,0,300,0);
        Add(city,"local-mao-dupla",300,0,450,0);
        var before=LinkSet(city);
        Assert(before.SetEquals(LinkSet(city)),"M4.1 reconstrução determinista");
        long local=city[0].Id;
        Assert(city.Commit(city.Reverse(local,out var revWhy)),"inversão "+revWhy);
        Assert(LinkSet(city).SetEquals(before),"M4.1 inversão do eixo: mesmas ligações e mesmo sentido");
        city.Undo();Assert(LinkSet(city).SetEquals(before),"M4.1 Undo");
        city.Redo();Assert(LinkSet(city).SetEquals(before),"M4.1 Redo");
        Assert(LinkSet(Sketchbook.Open(city.Save(),catalog)).SetEquals(before),"M4.1 reabertura do UWR1");
        // 4. Anel fechado de quatro arcos em linha: sentido canônico e uma única origem, invariantes à inversão.
        Sketchbook Ring(bool reverseFirst)
        {
            var ring=new Sketchbook(catalog);double R=120;
            var pts=new[]{new Point(R,0),new Point(0,R),new Point(-R,0),new Point(0,-R)};
            var ctl=new[]{new Point(R,R),new Point(-R,R),new Point(-R,-R),new Point(R,-R)};
            for(int i=0;i<4;i++)
            {
                var path=Path("local-mao-dupla",pts[i],ctl[i],pts[(i+1)%4]);
                Assert(ring.Commit(ring.Propose("local-mao-dupla",path,out var e)),"anel "+e);
            }
            if(reverseFirst){long lowest=Enumerable.Range(0,ring.Count).Select(i=>ring[i].Id).Min();Assert(ring.Commit(ring.Reverse(lowest,out var e2)),"inversão no anel "+e2);}
            return ring;
        }
        double CoordinateAt(Sketchbook book,MarkingChains marks,Point at)
        {
            for(int i=0;i<book.Count;i++)
            {
                var r=book[i];double t=r.Path.Project(at);
                if((r.Path.At(t)-at).Length<1e-6)return marks.Coordinate(r,r.Path.DistanceAt(t));
            }
            throw new Exception("ponto fora do anel");
        }
        var ringA=Ring(false);var ringB=Ring(true);
        var marksA=MarkingChains.Build(ringA.Layout);var marksB=MarkingChains.Build(ringB.Layout);
        Assert(marksA.Count==1 && marksB.Count==1,"M4.1 anel forma uma única cadeia");
        int ringSamples=0;
        for(int i=0;i<ringA.Count;i++)
        {
            var road=ringA[i];
            foreach(double f in new[]{.1,.37,.5,.81})
            {
                var p=road.Path.At(road.Path.ParameterAtDistance(road.Path.Length*f));
                double ca=CoordinateAt(ringA,marksA,p),cb=CoordinateAt(ringB,marksB,p);
                Assert(Math.Abs(ca-cb)<1e-6,$"M4.1 anel: coordenada igual no mesmo ponto após inverter a via de menor ID ({ca} × {cb})");
                ringSamples++;
            }
        }
        Assert(LinkSet(ringA).SetEquals(LinkSet(ringB)) && LinkSet(ringA).SetEquals(LinkSet(Sketchbook.Open(ringA.Save(),catalog))),"M4.1 anel: mesmas ligações após inversão e reabertura");
        Console.WriteLine($"M4.1 · cadeias de divisa: {transitionLinks} bordas de transição ligadas às duas vias na emenda (máx. {worst:E1} m, eixos diretos e invertidos); {inline} divisas em nó em linha; ligações iguais após reconstrução, inversão, Undo/Redo e reabertura do UWR1; anel com sentido canônico ({ringSamples} pontos com a mesma coordenada após inverter a via de menor ID)");
    }

    // Espelho do ramo do cliente: semântico só em Drawn; legado sempre desenha.
    private static StrokeGroup DrawnGroup(MarkingResult r)=>r switch
    {
        ResolvedMarking m=>m.State==MarkingState.Drawn?m.Group:null,
        DrawnLegacy l=>l.Group,
        _=>throw new InvalidOperationException("tipo de resultado desconhecido")
    };

    // M3.5: limpeza. O Domain não tem mais BoundaryContext, MedianEdge nem DividerPlacement; o
    // adaptador do esquema 1 decide o seletor de canteiro pelos fatos neutros, igual ao oráculo.
    private static void CheckCleanup(string root,Dictionary<string,Band[]> catalog)
    {
        var domain=typeof(BoundaryFacts).Assembly;
        Assert(domain.GetType("Urbanworks.Domain.BoundaryContext")==null && domain.GetType("Urbanworks.Domain.DividerPlacement")==null &&
            domain.GetType("Urbanworks.Domain.DividerMarking")==null,"M3.5 tipos legados fora do Domain");
        var rules=MarkingCatalog.Load(Path.Combine(root,"packs","usa","markings.json"));
        int anchored=0,checkedPairs=0;
        foreach(var entry in catalog)
        {
            var bands=entry.Value;
            for(int k=1;k<bands.Length;k++)
                foreach(bool reverse in new[]{false,true})
                {
                    var oracle=LegacyContext(bands[k-1],bands[k],reverse);
                    var group=rules.Resolve(entry.Key,BoundaryFacts.FromBands(bands[k-1],bands[k],reverse));
                    if(oracle.median!=StrokeAnchor.Centered)
                    {
                        Assert(group!=null && group.Anchor==oracle.median,$"M3.5 seletor de canteiro pelos fatos: {entry.Key}#{k}");
                        anchored++;
                    }
                    else Assert(group==null || group.Anchor==StrokeAnchor.Centered,$"M3.5 sem âncora fora do canteiro: {entry.Key}#{k}");
                    checkedPairs++;
                }
        }
        // Separação estrutural Drawn × DrawnLegacy (opção A).
        var legacyType=typeof(DrawnLegacy);var schemaRule=typeof(RegionalRules.SchemaRule);
        Assert(legacyType.GetConstructors().Length==0 && schemaRule.GetConstructors().Length==0,"M3.5 DrawnLegacy e SchemaRule sem construtor público");
        var ctor=legacyType.GetConstructors(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Single();
        Assert(ctor.GetParameters()[0].ParameterType==schemaRule,"M3.5 DrawnLegacy só nasce de uma entrada do esquema 1");
        Assert(!typeof(ResolvedMarking).IsAssignableFrom(legacyType) && typeof(ResolvedMarking).IsSealed && legacyType.IsSealed &&
            legacyType.GetProperty("Role")==null,"M3.5 DrawnLegacy não é resultado semântico e não tem função");
        // O resolvedor semântico não referencia o caminho legado: nem em assinaturas, nem no IL
        // (inclui tipos aninhados gerados para funções locais e lambdas).
        var forbidden=new HashSet<Type>{legacyType,schemaRule,typeof(RegionalRules),typeof(MarkingResolver),typeof(MarkingCatalog)};
        int scanned=0,hits=0;bool control=false;
        void Scan(Type type)
        {
            const System.Reflection.BindingFlags all=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly;
            foreach(var f in type.GetFields(all))Assert(control || !forbidden.Contains(f.FieldType),$"M3.5 campo legado em {type.Name}.{f.Name}");
            foreach(var m in type.GetMethods(all).Cast<System.Reflection.MethodBase>().Concat(type.GetConstructors(all)))
            {
                if(m is System.Reflection.MethodInfo mi)Assert(control || !forbidden.Contains(mi.ReturnType),$"M3.5 retorno legado em {type.Name}.{m.Name}");
                foreach(var prm in m.GetParameters())Assert(control || !forbidden.Contains(prm.ParameterType),$"M3.5 parâmetro legado em {type.Name}.{m.Name}");
                var il=m.GetMethodBody()?.GetILAsByteArray();
                if(il==null)continue;
                scanned++;
                for(int i=0;i+4<il.Length;i++)
                {
                    byte op=il[i];
                    if(op!=0x73 && op!=0x28 && op!=0x6F && op!=0xD0 && op!=0x74 && op!=0x75 && op!=0x7B && op!=0x7E)continue;
                    int token=BitConverter.ToInt32(il,i+1);
                    System.Reflection.MemberInfo member=null;
                    try{member=type.Module.ResolveMember(token,type.IsGenericType?type.GetGenericArguments():null,null);}catch{}
                    var owner=member as Type??member?.DeclaringType;
                    if(owner!=null && forbidden.Contains(owner) && owner==legacyType){hits++;continue;}
                    Assert(control || owner==null || !forbidden.Contains(owner),$"M3.5 o resolvedor semântico referencia {owner?.Name} em {type.Name}.{m.Name}");
                }
            }
            foreach(var nested in type.GetNestedTypes(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic))Scan(nested);
        }
        Scan(typeof(SemanticMarkingResolver));
        Assert(hits==0,"M3.5 o resolvedor semântico instancia ou referencia DrawnLegacy");
        int semanticScanned=scanned;
        // Controle: o mesmo scanner precisa encontrar DrawnLegacy no adaptador legado.
        control=true;Scan(typeof(MarkingResolver));
        Assert(hits>0,"M3.5 controle do scanner: DrawnLegacy não encontrado no adaptador");
        scanned=semanticScanned;
        Console.WriteLine($"M3.5 · Domain sem BoundaryContext, MedianEdge e DividerPlacement; adaptador do esquema 1 pelos fatos neutros igual ao oráculo anterior em {checkedPairs} leituras ({anchored} ancoradas); Drawn exige função; DrawnLegacy só nasce de entrada do esquema 1, não é semântico e não aparece em {scanned} corpos de método do resolvedor semântico");
    }

    // M3.4: troca controlada. O jogo seleciona o resolvedor pelo manifesto; os dois caminhos
    // precisam desenhar o mesmo em construção, divisão, Undo/Redo, inversão e reabertura (UWR1).
    private static void CheckResolverSwitch(string root,Dictionary<string,Band[]> catalog)
    {
        string packs=Path.Combine(root,"packs");
        var selected=MarkingResolvers.Load(packs,"usa",catalog);
        Assert(selected.Mode==MarkingPackLoader.Mode.Semantic && selected.Resolver is SemanticMarkingResolver,"M3.4 manifesto com files.markings seleciona o semântico");
        IMarkingResolver legacy=new MarkingResolver(MarkingCatalog.Load(Path.Combine(packs,"usa","markings.json")));
        IMarkingResolver semantic=selected.Resolver;
        // Sem files.markings: o mesmo seletor devolve o adaptador do esquema 1.
        string t=Path.Combine(Path.GetTempPath(),"uw-switch-"+Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(t,"usa"));
            foreach(var f in Directory.GetFiles(Path.Combine(packs,"usa")))File.Copy(f,Path.Combine(t,"usa",Path.GetFileName(f)));
            string manifest=Path.Combine(t,"usa","pack.json");var text=File.ReadAllText(manifest);
            int a=text.IndexOf(",\n    \"markings\": {");int b=text.IndexOf("}",a);
            File.WriteAllText(manifest,text.Remove(a,b-a+1));
            var old=MarkingResolvers.Load(t,"usa",catalog);
            Assert(old.Mode==MarkingPackLoader.Mode.Legacy && old.Resolver is MarkingResolver,"M3.4 sem files.markings seleciona o adaptador do esquema 1");
            // Pacote declarado mas inválido: recusa explícita, nunca o esquema 1 em silêncio.
            File.WriteAllText(manifest,text.Replace("\"rules\": \"markings-rules.json\"","\"rules\": \"ausente.json\""));
            bool refused=false;try{MarkingResolvers.Load(t,"usa",catalog);}catch(InvalidDataException){refused=true;}
            Assert(refused,"M3.4 pacote declarado e inválido é recusado sem recair no esquema 1");
        }
        finally{Directory.Delete(t,true);}

        int compared=0,drawn=0;
        void Same(IReadOnlyList<MarkingResult> x,IReadOnlyList<MarkingResult> y,string where)
        {
            var gx=x.Where(r=>DrawnGroup(r)!=null).ToList();var gy=y.Where(r=>DrawnGroup(r)!=null).ToList();
            Assert(gx.Count==gy.Count && gx.Zip(gy,(m,n)=>DrawnGroup(m).Equals(DrawnGroup(n)) && m.Target.Equals(n.Target)).All(z=>z),"M3.4 desenho diferente entre os caminhos: "+where);
            Assert(x.All(r=>r is DrawnLegacy) && y.All(r=>r is ResolvedMarking),"M3.4 cada caminho com o seu tipo de resultado: "+where);
            compared++;drawn+=gy.Count;
        }
        void Compare(Sketchbook book,string stage)
        {
            var layout=book.Layout;
            for(int i=0;i<book.Count;i++)
            {
                var road=book[i];var bands=catalog[road.ProfileId];
                var x=legacy.ResolveRoadMarkings(road,bands);var y=semantic.ResolveRoadMarkings(road,bands);
                for(int k=0;k<x.Length;k++)Same(x[k],y[k],$"{stage} via {road.Id}#{k}");
            }
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                var x=legacy.ResolveTransitionMarkings(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                var y=semantic.ResolveTransitionMarkings(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                for(int k=0;k<x.SideA.Length;k++){Same(x.SideA[k],y.SideA[k],$"{stage} nó {pair.Key}#{k}A");Same(x.SideB[k],y.SideB[k],$"{stage} nó {pair.Key}#{k}B");}
            }
        }
        var city=new Sketchbook(catalog);
        void Road(string id,double ax,double az,double cx,double cz,double bx,double bz)
        {
            Assert(Alignment.TryCreate(new Point(ax,az),new Point(cx,cz),new Point(bx,bz),catalog[id].Sum(z=>z.width),out var path,out var why),why);
            Assert(city.Commit(city.Propose(id,path,out why)),id+" "+why);
        }
        Road("local-mao-dupla",-120,48,-60,48,0,48);Road("avenida-canteiro",0,48,60,48,120,48);
        Road("four-lane-arterial",-120,0,-60,0,0,0);Road("avenida-canteiro",0,0,60,0,120,0);
        Road("bike-collector",-120,-48,-60,-48,0,-48);Road("local-mao-dupla",0,-48,60,-48,120,-32);
        Road("four-lane-arterial",200,0,280,80,360,0);Road("one-way-collector",400,100,460,160,520,100);
        Road("one-way-arterial",520,100,580,40,640,100);
        Road("local-mao-dupla",700,0,760,0,820,0);Road("local-mao-dupla",820,0,880,0,940,0);Road("local-mao-dupla",820,0,820,60,820,120);
        Road("tree-lined-local",1000,0,1060,0,1120,0);Road("grand-boulevard",1120,0,1180,0,1240,0);
        Compare(city,"construída");
        long first=city[0].Id;
        Assert(city.Commit(city.Split(first,new Point(-60,48),out var e1)),"divisão "+e1);Compare(city,"dividida");
        city.Undo();Compare(city,"desfeita");city.Redo();Compare(city,"refeita");city.Undo();
        long local=-1;for(int i=0;i<city.Count;i++)if(city[i].ProfileId=="local-mao-dupla" && Math.Abs(city[i].Path.Start.X-700)<1e-6)local=city[i].Id;
        Assert(city.Commit(city.Reverse(local,out var e2)),"inversão "+e2);Compare(city,"invertida");
        var reopened=Sketchbook.Open(city.Save(),catalog);
        Assert(reopened.Count==city.Count,"M3.4 reabertura UWR1");
        Compare(reopened,"reaberta");
        Console.WriteLine($"M3.4 · seleção pelo manifesto (semântico com files.markings, esquema 1 sem ela, recusa explícita se inválido); {compared} divisas e metades comparadas em seis estágios (construída, dividida, desfeita, refeita, invertida, reaberta do UWR1), {drawn} desenhos iguais nos dois caminhos");
    }

    // M3.3: resolvedor semântico. Paridade de desenho com o adaptador, cinco estados e invariantes.
    private static void CheckSemanticResolver(string root,Dictionary<string,Band[]> catalog)
    {
        string packs=Path.Combine(root,"packs");
        var pack=MarkingPackLoader.Load(packs,"usa",catalog).Pack;
        var semantic=SemanticMarkingResolver.Create(pack,catalog);
        var adapter=new MarkingResolver(MarkingCatalog.Load(Path.Combine(packs,"usa","markings.json")));
        var ruleIds=new HashSet<string>(pack.Rules.Select(r=>r.Id).Concat(pack.ProfileConfigurations.Select(c=>c.Id)));
        var states=new Dictionary<string,int>();
        void Count(ResolvedMarking r){string key=r.State+(r.Capability!=null?" "+r.Capability:"");states[key]=states.TryGetValue(key,out int c)?c+1:1;}
        void Invariants(ResolvedMarking r)
        {
            Assert(r.Role!=null && pack.Roles.ContainsKey(r.Role) && pack.Roles[r.Role].Geometry==RoleGeometry.Longitudinal,"M3.3 função candidata válida");
            if(r.State==MarkingState.Drawn)Assert(ruleIds.Contains(r.RuleRef) && r.Group!=null,"M3.3 Drawn com regra estável do pacote");
            if(r.State==MarkingState.Unsupported && r.Capability.StartsWith("pack:"))Assert(r.RuleRef==null && r.Capability=="pack:"+r.Role,"M3.3 Unsupported pack: sem regra");
            if(r.State!=MarkingState.Drawn)Assert(r.Group==null,"M3.3 só Drawn tem traços");
        }
        PhysicalRoad Road(string id,bool forward)
        {
            Assert(Alignment.TryCreate(new Point(0,0),new Point(50,0),new Point(100,0),catalog[id].Sum(b=>b.width),out var axis,out var why),why);
            return new PhysicalRoad(1,id,axis,forward?new long[]{10,20}:new long[]{20,10});
        }
        // 1. Vias: mesmo desenho do adaptador do M2 em todas as divisas, nas duas orientações.
        int drawnRoads=0;
        foreach(var entry in catalog)
            foreach(bool forward in new[]{true,false})
            {
                var road=Road(entry.Key,forward);var bands=entry.Value;
                var legacy=adapter.ResolveRoad(road,bands);var now=semantic.ResolveRoad(road,bands);
                for(int k=0;k<=bands.Length;k++)
                {
                    var drawn=now[k].Where(r=>r.State==MarkingState.Drawn).ToList();
                    foreach(var r in now[k]){Invariants(r);if(forward)Count(r);Assert(r.Target.Equals(BoundaryRef.OnRoad(road,k,bands.Length)),"M3.3 alvo");}
                    if(legacy[k]==null){Assert(drawn.Count==0,$"M3.3 desenho que o esquema 1 não tinha: {entry.Key}#{k}");continue;}
                    Assert(drawn.Count==1 && drawn[0].Group.Equals(legacy[k].Group),$"M3.3 desenho igual ao adaptador: {entry.Key}#{k}");
                    if(forward)drawnRoads++;
                }
            }
        // 2. Transições: por metade, mesmo desenho do adaptador; identidade compartilhada.
        int drawnHalves=0;
        foreach(var (a,b) in new[]{("local-mao-dupla","avenida-canteiro"),("avenida-canteiro","local-mao-dupla"),
            ("local-mao-dupla","bike-collector"),("four-lane-arterial","avenida-canteiro"),
            ("one-way-collector","one-way-arterial"),("tree-lined-local","grand-boulevard")})
        {
            var book=new Sketchbook(catalog);
            foreach(var (id,x0,x1) in new[]{(a,0.0,150.0),(b,150.0,300.0)})
            {
                Assert(Alignment.TryCreate(new Point(x0,0),new Point((x0+x1)*.5,0),new Point(x1,0),catalog[id].Sum(z=>z.width),out var path,out var e),e);
                Assert(book.Commit(book.Propose(id,path,out e)),id+" "+e);
            }
            foreach(var node in book.Layout.Nodes)
            {
                var patch=node.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
                var legacy=adapter.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                var now=semantic.ResolveTransition(patch,ra,rb,catalog[ra.ProfileId],catalog[rb.ProfileId]);
                for(int k=1;k<patch.Strips.Count;k++)
                    foreach(var (old,fresh) in new[]{(legacy.SideA[k],now.SideA[k]),(legacy.SideB[k],now.SideB[k])})
                    {
                        var drawn=fresh.Where(r=>r.State==MarkingState.Drawn).ToList();
                        foreach(var r in fresh){Invariants(r);Assert(r.Target.Equals(BoundaryRef.OnTransition(node.Key,k)),"M3.3 identidade compartilhada da divisa");}
                        if(old==null){Assert(drawn.Count==0,$"M3.3 transição {a} → {b} borda {k}: desenho novo");continue;}
                        Assert(drawn.Count==1 && drawn[0].Group.Equals(old.Group),$"M3.3 transição {a} → {b} borda {k}: desenho igual");
                        drawnHalves++;
                    }
            }
        }
        Assert(drawnHalves==31,"M3.3 31 metades desenhadas como no M2: "+drawnHalves);
        Assert(!states.Keys.Any(k=>k.StartsWith("PendingData") || k.StartsWith("NotApplicable") || k.StartsWith("Disabled")),
            "M3.3 pacote real sem dados declarados: só Drawn e Unsupported");
        // 3. Ciclovia: função candidata, sem regra → Unsupported pack:, sem pintura; ciclovia | calçada sem candidata.
        var bike=catalog["bike-collector"];
        var bikeResults=semantic.ResolveRoad(Road("bike-collector",true),bike);
        int bikeLane=Array.FindIndex(bike,x=>x.kind=="BikeLane" && x.direction=="Forward");
        Assert(bikeResults[bikeLane].Count==1 && bikeResults[bikeLane][0].State==MarkingState.Unsupported &&
            bikeResults[bikeLane][0].Capability=="pack:role.right-edge","M3.3 faixa | ciclovia: Unsupported pack:role.right-edge");
        Assert(bikeResults[bikeLane+1].Count==0,"M3.3 ciclovia | calçada: sem função candidata, sem resultado");
        // 4. Determinismo.
        var again=semantic.ResolveRoad(Road("avenida-canteiro",true),catalog["avenida-canteiro"]);
        var first=semantic.ResolveRoad(Road("avenida-canteiro",true),catalog["avenida-canteiro"]);
        for(int k=0;k<again.Length;k++)
            Assert(again[k].Count==first[k].Count && again[k].Zip(first[k],(x,y)=>x.State==y.State && x.Role==y.Role && x.RuleRef==y.RuleRef).All(z=>z),"M3.3 determinismo");

        // 5. Estados que dependem de regras ausentes do pacote real: pacote sintético numa cópia temporária.
        string Synthetic(string extraRules)
        {
            string t=Path.Combine(Path.GetTempPath(),"uw-semantic-"+Guid.NewGuid().ToString("N"));
            foreach(var id in new[]{"common","usa"})
            {
                Directory.CreateDirectory(Path.Combine(t,id));
                foreach(var f in Directory.GetFiles(Path.Combine(packs,id)))File.Copy(f,Path.Combine(t,id,Path.GetFileName(f)));
            }
            string rules=Path.Combine(t,"usa","markings-rules.json");
            string text=File.ReadAllText(rules);
            string anchor="\n  ],\n  \"profileConfigurations\"";
            Assert(text.Contains(anchor),"M3.3 pacote sintético");
            File.WriteAllText(rules,text.Replace(anchor,","+extraRules+anchor));
            return t;
        }
        string Rule(string id,string role,string when,string requires,string outcome,int priority,string status="standard",string verification="verified")=>
            "{ \"id\": \"usa.rule."+id+"\", \"role\": \""+role+"\", \"when\": "+when+", \"requires\": ["+requires+"], \"outcome\": "+outcome+
            (outcome.Contains("apply")?", \"placement\": \"centered\"":"")+", \"priority\": "+priority+
            ", \"source\": { \"id\": \"US.FHWA.MUTCD.11.R1\", \"sections\": [\"3B.01\"] }, \"status\": \""+status+"\", \"verification\": \""+verification+"\" }";
        const string Any="{ \"all\": [] }";
        string dir=Synthetic(Rule("center-line.test","role.center-line",Any,"\"declared:passing\"","{ \"apply\": \"usa.marking.double-solid-yellow\" }",0)+","+
            Rule("right-edge.sidewalk","role.right-edge","{ \"fact\": \"other.kind\", \"eq\": \"Sidewalk\" }","","{ \"notApplicable\": true }",0)+","+
            Rule("right-edge.verge","role.right-edge","{ \"fact\": \"other.kind\", \"eq\": \"Verge\" }","\"fact:volume\"","{ \"apply\": \"usa.marking.solid-yellow\" }",0,"guidance","unverified"));
        try
        {
            var test=MarkingPackLoader.Load(dir,"usa",catalog).Pack;
            var local=catalog["local-mao-dupla"];int n=local.Length;
            int center=Enumerable.Range(1,n-1).First(k=>local[k-1].kind=="TravelLane" && local[k].kind=="TravelLane");
            var road=Road("local-mao-dupla",true);
            ResolvedMarking Center(DeclaredData d)=>SemanticMarkingResolver.Create(test,catalog,d).ResolveRoad(road,local)[center].Single(r=>r.Role=="role.center-line");
            var pending=Center(null);
            Assert(pending.State==MarkingState.PendingData && pending.RuleRef=="usa.rule.center-line.test" && pending.Missing.Count==2 &&
                pending.Missing.All(m=>m.StartsWith("declared:passing@1→")),"M3.3 regra existente sem dado declarado: PendingData com os dois fluxos");
            var data=new DeclaredData().Declare(new FlowKey(1,20),"passing","permitted","scenario:teste");
            var half=Center(data);
            Assert(half.State==MarkingState.PendingData && half.Missing.Single()=="declared:passing@1→10" && half.Origin=="scenario:teste","M3.3 um fluxo declarado: falta só o outro, com origem");
            data.Declare(new FlowKey(1,10),"passing","prohibited","scenario:teste");
            var full=Center(data);
            Assert(full.State==MarkingState.Drawn && full.Origin=="scenario:teste" && full.Role=="role.center-line","M3.3 dados declarados completos: Drawn com origem");
            // Mesma via com o eixo invertido: o FlowKey não muda e o resultado físico se mantém.
            var reversed=SemanticMarkingResolver.Create(test,catalog,data).ResolveRoad(Road("local-mao-dupla",false),local);
            var mirrored=reversed[n-center].Single(r=>r.Role=="role.center-line");
            Assert(mirrored.State==MarkingState.Drawn && mirrored.Target.Equals(full.Target) && mirrored.Origin=="scenario:teste","M3.3 inversão do eixo: mesma divisa, mesmo resultado");
            // Arterial: a configuração de perfil prevalece e não depende de dado declarado.
            var arterial=catalog["four-lane-arterial"];
            int ac=Enumerable.Range(1,arterial.Length-1).First(k=>arterial[k-1].kind=="TravelLane" && arterial[k].kind=="TravelLane" && arterial[k-1].direction!=arterial[k].direction);
            var art=SemanticMarkingResolver.Create(test,catalog).ResolveRoad(Road("four-lane-arterial",true),arterial)[ac].Single(r=>r.Role=="role.center-line");
            Assert(art.State==MarkingState.Drawn && art.RuleRef=="usa.rule.center-line.four-lane-arterial" &&
                art.Origin=="profile-configuration:usa.rule.center-line.four-lane-arterial","M3.3 configuração da arterial com origem explícita");
            var provenance=SemanticMarkingResolver.Create(test,catalog).Provenance(art.RuleRef);
            Assert(provenance.ProfileConfiguration && provenance.Status==null && provenance.Verification==RuleVerification.Unverified,
                "M3.3 configuração da arterial: proveniência de configuração, não verificada e sem estado normativo");
            var regional=SemanticMarkingResolver.Create(test,catalog).Provenance("usa.rule.left-edge.median");
            Assert(!regional.ProfileConfiguration && regional.Status=="standard" && regional.Verification==RuleVerification.Unverified,"M3.3 proveniência de regra regional");
            // Desativação declarada: precede a regra e registra a origem.
            var off=new DeclaredData().Disable(full.Target,"role.center-line","scenario:sem-centro");
            var disabled=Center(off);
            Assert(disabled.State==MarkingState.Disabled && disabled.Origin=="scenario:sem-centro" && disabled.RuleRef==null,"M3.3 Disabled com origem");
            // Não aplicação verificada; fato não representado; ciclovia continua sem regra.
            var edges=SemanticMarkingResolver.Create(test,catalog).ResolveRoad(road,local);
            Assert(edges.SelectMany(l=>l).Any(r=>r.Role=="role.right-edge" && r.State==MarkingState.NotApplicable && r.RuleRef=="usa.rule.right-edge.sidewalk"),"M3.3 NotApplicable de regra verificada");
            var verge=SemanticMarkingResolver.Create(test,catalog).ResolveRoad(Road("four-lane-arterial",true),arterial).SelectMany(l=>l)
                .Where(r=>r.Role=="role.right-edge").ToList();
            Assert(verge.Count>0 && verge.All(r=>r.State==MarkingState.PendingData && r.Missing.Single()=="fact:volume"),"M3.3 fato não representado: PendingData");
            var bikeTest=SemanticMarkingResolver.Create(test,catalog).ResolveRoad(Road("bike-collector",true),bike)[bikeLane].Single();
            Assert(bikeTest.State==MarkingState.Unsupported && bikeTest.Capability=="pack:role.right-edge","M3.3 ciclovia: regras de outros contextos não se aplicam");
        }
        finally{Directory.Delete(dir,true);}
        // 6. Sobreposição efetiva: contextos diferentes que valem juntos na mesma divisa, mesma prioridade.
        dir=Synthetic(Rule("right-edge.a","role.right-edge","{ \"fact\": \"other.kind\", \"eq\": \"Sidewalk\" }","","{ \"notApplicable\": true }",0)+","+
            Rule("right-edge.b","role.right-edge","{ \"fact\": \"other.present\", \"eq\": true }","","{ \"notApplicable\": true }",0));
        try
        {
            var test=MarkingPackLoader.Load(dir,"usa",catalog).Pack;
            string message=null;
            try{SemanticMarkingResolver.Create(test,catalog);}catch(InvalidDataException e){message=e.Message;}
            Assert(message!=null && message.Contains("usa.rule.right-edge.a") && message.Contains("usa.rule.right-edge.b"),"M3.3 sobreposição efetiva recusada: "+message);
        }
        finally{Directory.Delete(dir,true);}
        // 7. Prioridade: a regra aplicável de maior prioridade vence, sem conflito.
        dir=Synthetic(Rule("right-edge.a","role.right-edge","{ \"fact\": \"other.kind\", \"eq\": \"Sidewalk\" }","","{ \"notApplicable\": true }",0)+","+
            Rule("right-edge.b","role.right-edge","{ \"fact\": \"other.present\", \"eq\": true }","\"fact:volume\"","{ \"notApplicable\": true }",1));
        try
        {
            var test=MarkingPackLoader.Load(dir,"usa",catalog).Pack;
            var all=SemanticMarkingResolver.Create(test,catalog).ResolveRoad(Road("local-mao-dupla",true),catalog["local-mao-dupla"]).SelectMany(l=>l).Where(r=>r.Role=="role.right-edge").ToList();
            Assert(all.Count>0 && all.All(r=>r.RuleRef=="usa.rule.right-edge.b" && r.State==MarkingState.PendingData),"M3.3 maior prioridade vence");
        }
        finally{Directory.Delete(dir,true);}
        string summary=string.Join(", ",states.OrderBy(x=>x.Key).Select(x=>x.Key+": "+x.Value));
        Console.WriteLine($"M3.3 · resolvedor semântico: desenho igual ao adaptador em {drawnRoads} divisas e {drawnHalves} metades de transição; estados no catálogo real ({summary}); ciclovia sem regra; PendingData, Disabled, NotApplicable, Origin, inversão, configuração de perfil, prioridade e sobreposição efetiva verificados");
    }

    // M3.2: formato semântico do pacote e carregador com validação completa.
    private static void CheckMarkingPack(string root,Dictionary<string,Band[]> catalog)
    {
        string packs=Path.Combine(root,"packs");
        var loaded=MarkingPackLoader.Load(packs,"usa",catalog);
        var pack=loaded.Pack;
        Assert(loaded.Mode==MarkingPackLoader.Mode.Semantic && loaded.Legacy==null && pack!=null,"M3.2 pacote USA no modo semântico");
        Assert(pack.Roles.Count==6 && pack.Roles.Values.Count(r=>r.Geometry==RoleGeometry.Transverse)==2 &&
            pack.Roles.Values.All(r=>r.Pack=="common" && r.Id.StartsWith("role.")),"M3.2 vocabulário comum com seis funções");
        Assert(pack.Appearances.Count==3 && pack.Rules.Count==2 && pack.ProfileConfigurations.Count==1 && pack.Sources.Count==2 &&
            pack.ColorTokens.SequenceEqual(new[]{"marking.white","marking.yellow"}) && pack.TrafficKeepsRight,"M3.2 conteúdo do pacote USA");
        Assert(pack.Rules.All(r=>r.Verification==RuleVerification.Unverified) &&
            pack.ProfileConfigurations.All(c=>c.Profile=="four-lane-arterial"),"M3.2 regras migradas não verificadas; arterial como configuração");
        // As aparências reproduzem exatamente os grupos do esquema 1.
        var legacy=MarkingCatalog.Load(Path.Combine(packs,"usa","markings.json"));
        BoundaryFacts Context(string id,int left)=>BoundaryFacts.FromBands(catalog[id][left],catalog[id][left+1]);
        Assert(pack.Appearances["usa.marking.broken-white"].Group.Equals(legacy.Resolve("four-lane-arterial",Context("four-lane-arterial",2))),"M3.2 tracejada branca = esquema 1");
        Assert(pack.Appearances["usa.marking.double-solid-yellow"].Group.Equals(legacy.Resolve("four-lane-arterial",Context("four-lane-arterial",3))),"M3.2 dupla amarela = esquema 1");
        Assert(pack.Appearances["usa.marking.solid-yellow"].Group.Equals(legacy.Resolve("avenida-canteiro",Context("avenida-canteiro",2)).WithAnchor(StrokeAnchor.Centered)),"M3.2 amarela simples = esquema 1");

        string Temp(){var d=Path.Combine(Path.GetTempPath(),"uw-pack-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(d);return d;}
        void CopyPack(string from,string to){Directory.CreateDirectory(to);foreach(var f in Directory.GetFiles(from))File.Copy(f,Path.Combine(to,Path.GetFileName(f)));}
        // Modo legado: sem files.markings, o esquema 1 é carregado como no M2.
        {
            string t=Temp();
            try
            {
                CopyPack(Path.Combine(packs,"usa"),Path.Combine(t,"usa"));
                string manifest=Path.Combine(t,"usa","pack.json");
                var text=File.ReadAllText(manifest);
                int a=text.IndexOf(",\n    \"markings\": {");Assert(a>0,"M3.2 manifesto de teste");
                int b=text.IndexOf("}",a);
                File.WriteAllText(manifest,text.Remove(a,b-a+1));
                var old=MarkingPackLoader.Load(t,"usa",catalog);
                Assert(old.Mode==MarkingPackLoader.Mode.Legacy && old.Pack==null &&
                    old.Legacy.Resolve("four-lane-arterial",Context("four-lane-arterial",3)).Equals(legacy.Resolve("four-lane-arterial",Context("four-lane-arterial",3))),
                    "M3.2 sem files.markings: esquema 1 (adaptador do M2)");
            }
            finally{Directory.Delete(t,true);}
        }
        // Recusas: cada defeito recusa o pacote inteiro, com o arquivo na mensagem e sem recair no esquema 1.
        int rejections=0;
        void Reject(string name,string file,Func<string,string> change,string expectedFile=null,string expectedText=null)
        {
            string t=Temp();
            try
            {
                CopyPack(Path.Combine(packs,"common"),Path.Combine(t,"common"));
                CopyPack(Path.Combine(packs,"usa"),Path.Combine(t,"usa"));
                string target=Path.Combine(t,file);
                if(change==null)File.Delete(target);
                else
                {
                    var before=File.ReadAllText(target);var after=change(before);
                    Assert(after!=before,"M3.2 mutação sem efeito: "+name);
                    File.WriteAllText(target,after);
                }
                string message=null;
                try{MarkingPackLoader.Load(t,"usa",catalog);}
                catch(InvalidDataException e){message=e.Message;}
                Assert(message!=null,"M3.2 pacote inválido aceito: "+name);
                string where=Path.Combine(t,(expectedFile??file).Replace('/',Path.DirectorySeparatorChar));
                Assert(message.Contains(where) && (expectedText==null || message.Contains(expectedText)),$"M3.2 recusa sem caminho ou motivo ({name}): {message}");
                rejections++;
            }
            finally{Directory.Delete(t,true);}
        }
        string R(string s,string a,string b){Assert(s.Contains(a),"M3.2 trecho ausente: "+a);return s.Replace(a,b);}
        Reject("dependência ausente","common/pack.json",null,"common/pack.json","dependência ausente");
        Reject("comum com regras","common/markings-roles.json",s=>R(s,"\"roles\": [","\"rules\": [], \"roles\": ["),null,"rules");
        Reject("comum com fato regional","common/pack.json",s=>R(s,"\"status\": \"ea\",","\"status\": \"ea\", \"traffic\": { \"keepsRight\": true },"),null,"fatos regionais");
        Reject("comum com aparências","common/pack.json",s=>R(s,"\"files\": {","\"files\": { \"appearances\": \"x.json\","),null,"appearances");
        Reject("função inexistente","usa/markings-rules.json",s=>R(s,"\"role\": \"role.lane-boundary\"","\"role\": \"role.unknown\""),null,"role.unknown");
        Reject("aparência inexistente","usa/markings-rules.json",s=>R(s,"\"apply\": \"usa.marking.broken-white\"","\"apply\": \"usa.marking.dotted-white\""),null,"dotted-white");
        Reject("apelido como fonte","usa/markings-appearances.json",s=>R(s,"\"source\": { \"id\": \"US.FHWA.MUTCD.11.R1\", \"sections\": [\"3A.04\"] }\n    },\n    {\n      \"id\": \"usa.marking.solid-yellow\"","\"source\": { \"id\": \"F1\", \"sections\": [\"3A.04\"] }\n    },\n    {\n      \"id\": \"usa.marking.solid-yellow\""),null,"F1");
        Reject("fato não representado na candidatura","common/markings-roles.json",s=>R(s,"{ \"fact\": \"relation\", \"eq\": \"same\" }","{ \"fact\": \"volume\", \"eq\": \"high\" }"),null,"não representado");
        Reject("self fora de side","common/markings-roles.json",s=>R(s,"{ \"fact\": \"relation\", \"eq\": \"same\" }","{ \"fact\": \"self.kind\", \"eq\": \"TravelLane\" }"),null,"self.kind");
        Reject("não aplicação não verificada","usa/markings-rules.json",s=>R(s,"\"outcome\": { \"apply\": \"usa.marking.broken-white\" },\n      \"placement\": \"centered\",","\"outcome\": { \"notApplicable\": true },"),null,"verified");
        Reject("configuração verificada","usa/markings-rules.json",s=>R(s,"\"verification\": \"unverified\",\n      \"note\"","\"verification\": \"verified\",\n      \"note\""),null,"unverified");
        Reject("configuração com status normativo","usa/markings-rules.json",s=>R(s,"\"profile\": \"four-lane-arterial\",","\"profile\": \"four-lane-arterial\", \"status\": \"standard\","),null,"status");
        Reject("perfil inexistente","usa/markings-rules.json",s=>R(s,"\"profile\": \"four-lane-arterial\"","\"profile\": \"six-lane-arterial\""),null,"six-lane-arterial");
        Reject("cor não declarada","usa/markings-appearances.json",s=>R(s,"\"colorTokens\": [\"marking.white\", \"marking.yellow\"]","\"colorTokens\": [\"marking.white\"]"),null,"marking.yellow");
        Reject("largura zero","usa/markings-appearances.json",s=>R(s,"\"offsetIn\": 0, \"widthIn\": 6, \"color\": \"marking.white\"","\"offsetIn\": 0, \"widthIn\": 0, \"color\": \"marking.white\""),null,"largura");
        Reject("tracejado sem vão","usa/markings-appearances.json",s=>R(s,"\"segmentFt\": 10, \"gapFt\": 30","\"segmentFt\": 10"),null,"gapFt");
        Reject("estado do intervalo ausente","usa/markings-appearances.json",s=>R(s,", \"gap\": \"engineering-proposal\"",""),null,"intervalo");
        Reject("sem traffic","usa/pack.json",s=>R(s,"\"traffic\": {\n    \"keepsRight\": true\n  },",""),null,"keepsRight");
        Reject("mão de circulação incoerente","usa/pack.json",s=>R(s,"\"keepsRight\": true","\"keepsRight\": false"),null,"incoerente");
        Reject("regra duplicada","usa/markings-rules.json",s=>R(s,"\"id\": \"usa.rule.left-edge.median\"","\"id\": \"usa.rule.lane-boundary.same-direction\""),null,"duplicada");
        Reject("regra empatada","usa/markings-rules.json",s=>R(s,"\"role\": \"role.left-edge\",\n      \"when\": { \"fact\": \"other.kind\", \"eq\": \"Median\" },\n      \"requires\": [],\n      \"outcome\": { \"apply\": \"usa.marking.solid-yellow\" },\n      \"placement\": \"inside-self\"","\"role\": \"role.lane-boundary\",\n      \"when\": { \"all\": [] },\n      \"requires\": [],\n      \"outcome\": { \"apply\": \"usa.marking.broken-white\" },\n      \"placement\": \"centered\""),null,"empatada");
        Reject("âncora lateral em função sem lado","usa/markings-rules.json",s=>R(s,"\"apply\": \"usa.marking.broken-white\" },\n      \"placement\": \"centered\"","\"apply\": \"usa.marking.broken-white\" },\n      \"placement\": \"inside-self\""),null,"candidatura por lado");
        Reject("arquivo ausente","usa/markings-sources.json",null,"usa/markings-sources.json","arquivo ausente");
        Reject("JSON inválido","usa/markings-sources.json",s=>R(s,"\"aliases\": [\"F1\",","\"aliases\": [\"F1\",,"),null,null);
        Reject("chave duplicada","usa/markings-sources.json",s=>R(s,"\"publisher\": \"FHWA\",\n      \"edition\": \"11th edition, December 2023\"","\"publisher\": \"FHWA\",\n      \"publisher\": \"FHWA\",\n      \"edition\": \"11th edition, December 2023\""),null,"duplicado");
        Reject("chave desconhecida no manifesto","usa/pack.json",s=>R(s,"\"sources\": \"markings-sources.json\"","\"sources\": \"markings-sources.json\", \"legacy\": \"markings.json\""),null,"legacy");
        Reject("requisito desconhecido","usa/markings-rules.json",s=>R(s,"\"requires\": [],\n      \"outcome\": { \"apply\": \"usa.marking.solid-yellow\" }","\"requires\": [\"fact:lanes\"],\n      \"outcome\": { \"apply\": \"usa.marking.solid-yellow\" }"),null,"fact:lanes");
        Reject("side no contexto da regra","usa/markings-rules.json",s=>R(s,"\"when\": { \"all\": [] }","\"when\": { \"side\": { \"fact\": \"self.kind\", \"eq\": \"TravelLane\" } }"),null,"side");
        Reject("esquema não suportado","usa/markings-rules.json",s=>R(s,"\"schemaVersion\": 1","\"schemaVersion\": 2"),null,"schemaVersion");
        // Caminho válido de não aplicação: só com estado normativo e verificação.
        {
            string t=Temp();
            try
            {
                CopyPack(Path.Combine(packs,"common"),Path.Combine(t,"common"));CopyPack(Path.Combine(packs,"usa"),Path.Combine(t,"usa"));
                string rules=Path.Combine(t,"usa","markings-rules.json");
                File.WriteAllText(rules,R(File.ReadAllText(rules),"  \"profileConfigurations\": [",
                    "  \"extra\": 0,\n  \"profileConfigurations\": [").Replace("  \"extra\": 0,\n",""));
                var text=File.ReadAllText(rules);
                text=R(text,"  ],\n  \"profileConfigurations\"","    ,{ \"id\": \"usa.rule.center-line.test\", \"role\": \"role.center-line\", \"when\": { \"all\": [] }, \"requires\": [\"declared:passing\"], \"outcome\": { \"notApplicable\": true }, \"priority\": 1, \"source\": { \"id\": \"US.FHWA.MUTCD.11.R1\", \"sections\": [\"3B.02\"] }, \"status\": \"standard\", \"verification\": \"verified\" }\n  ],\n  \"profileConfigurations\"");
                text=text.Replace("    }\n    ,{","    },{");
                File.WriteAllText(rules,text);
                var accepted=MarkingPackLoader.Load(t,"usa",catalog);
                Assert(accepted.Pack.Rules.Count==3 && accepted.Pack.Rules.Any(r=>r.NotApplicable && r.Requires.Contains("declared:passing")),"M3.2 não aplicação verificada é aceita");
            }
            finally{Directory.Delete(t,true);}
        }
        Console.WriteLine($"M3.2 · pacote USA semântico carregado (6 funções comuns, 3 aparências iguais ao esquema 1, 2 regras e 1 configuração não verificadas, 2 fontes); sem files.markings o esquema 1 carrega como no M2; {rejections} defeitos recusados por inteiro, com caminho e sem recair no esquema 1");
    }

    // M3.1: fatos neutros. O predicado abaixo é o que a regra do pacote vai declarar no M3
    // (bordo junto ao canteiro); aqui só prova que os fatos reproduzem o MedianEdge legado.
    private static StrokeAnchor PlacementFromFacts(BoundaryFacts f)
    {
        if(f.Left.Present && f.Right.Present && f.Left.Kind=="Median" && f.Right.Kind=="TravelLane" && f.Right.Edge==FlowEdge.Left)
            return StrokeAnchor.InsideRight;
        if(f.Left.Present && f.Right.Present && f.Right.Kind=="Median" && f.Left.Kind=="TravelLane" && f.Left.Edge==FlowEdge.Left)
            return StrokeAnchor.InsideLeft;
        return StrokeAnchor.Centered;
    }

    // Oráculo congelado do BoundaryContext removido no M3.5 (MedianEdge e relação de fluxo),
    // para manter a prova de que os fatos neutros reproduzem o posicionamento anterior.
    private static (StrokeAnchor median,BoundaryFlow flow) LegacyContext(Band left,Band right,bool reverseDirections=false)
    {
        var flow=BoundaryFlow.Unspecified;
        if(!string.IsNullOrEmpty(left.direction) && !string.IsNullOrEmpty(right.direction))
            flow=left.direction==right.direction?BoundaryFlow.Same:BoundaryFlow.Opposed;
        string forward=reverseDirections?"Backward":"Forward";
        string backward=reverseDirections?"Forward":"Backward";
        var median=StrokeAnchor.Centered;
        if(left.kind=="Median" && right.kind=="TravelLane" && right.direction==forward)median=StrokeAnchor.InsideRight;
        if(right.kind=="Median" && left.kind=="TravelLane" && left.direction==backward)median=StrokeAnchor.InsideLeft;
        return (median,flow);
    }

    private static void CheckBoundaryFacts(Dictionary<string,Band[]> catalog)
    {
        int pairs=0,median=0,transitionPairs=0;
        foreach(var entry in catalog)
        {
            var bands=entry.Value;int n=bands.Length;
            var mirrored=new Band[n];
            for(int i=0;i<n;i++)mirrored[i]=bands[n-1-i];
            int forward=bands.Count(b=>b.kind=="TravelLane" && b.direction=="Forward");
            int backward=bands.Count(b=>b.kind=="TravelLane" && b.direction=="Backward");
            for(int k=0;k<=n;k++)
            {
                var facts=BoundaryFacts.FromSection(bands,k);
                Assert(facts.ForwardLanes.Value==forward && facts.BackwardLanes.Value==backward,"M3.1 faixas por sentido "+entry.Key);
                Assert(facts.OuterEdge==(k==0 || k==n) && facts.Left.Present==(k>0) && facts.Right.Present==(k<n),"M3.1 bordas externas "+entry.Key+"#"+k);
                // Mesma divisa física lida no referencial invertido: lados trocados, sentido
                // invertido, mas a borda do fluxo (física) igual.
                var other=BoundaryFacts.FromSection(mirrored,n-k,true);
                Assert(facts.Left.Present==other.Right.Present && facts.Right.Present==other.Left.Present,"M3.1 inversão: presença "+entry.Key+"#"+k);
                if(facts.Left.Present)
                    Assert(facts.Left.Kind==other.Right.Kind && facts.Left.Edge==other.Right.Edge &&
                        (facts.Left.Flow==FlowSide.None)==(other.Right.Flow==FlowSide.None) &&
                        (facts.Left.Flow==FlowSide.None || facts.Left.Flow!=other.Right.Flow),"M3.1 inversão: borda do fluxo física "+entry.Key+"#"+k);
                Assert(facts.Relation==other.Relation,"M3.1 inversão: relação de fluxo "+entry.Key+"#"+k);
                if(k==0 || k==n)continue;
                foreach(bool reverse in new[]{false,true})
                {
                    var pair=BoundaryFacts.FromBands(bands[k-1],bands[k],reverse);
                    var context=LegacyContext(bands[k-1],bands[k],reverse);
                    Assert(pair.Left.Kind==bands[k-1].kind && pair.Right.Kind==bands[k].kind && pair.Relation==context.flow,
                        "M3.1 fatos iguais ao contexto "+entry.Key+"#"+k);
                    Assert(PlacementFromFacts(pair)==context.median,$"M3.1 fatos reproduzem MedianEdge {entry.Key}#{k} reverse={reverse}");
                    Assert(!pair.ForwardLanes.HasValue && !pair.BackwardLanes.HasValue,"M3.1 contagem desconhecida sem a seção");
                    pairs++;if(context.median!=StrokeAnchor.Centered)median++;
                }
            }
        }
        // Transições: as mesmas leituras por metade que o resolvedor faz (x>y = leitura invertida).
        foreach(var (a,b) in new[]{("local-mao-dupla","avenida-canteiro"),("avenida-canteiro","local-mao-dupla"),
            ("local-mao-dupla","bike-collector"),("four-lane-arterial","avenida-canteiro"),
            ("one-way-collector","one-way-arterial"),("tree-lined-local","grand-boulevard")})
        {
            var book=new Sketchbook(catalog);
            foreach(var (id,x0,x1) in new[]{(a,0.0,150.0),(b,150.0,300.0)})
            {
                Assert(Alignment.TryCreate(new Point(x0,0),new Point((x0+x1)*.5,0),new Point(x1,0),catalog[id].Sum(z=>z.width),out var path,out var e),e);
                Assert(book.Commit(book.Propose(id,path,out e)),id+" "+e);
            }
            foreach(var node in book.Layout.Nodes)
            {
                var patch=node.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var ba=catalog[book.Road(patch.RoadA).ProfileId];var bb=catalog[book.Road(patch.RoadB).ProfileId];
                for(int k=1;k<patch.Strips.Count;k++)
                    foreach(bool sideA in new[]{true,false})
                    {
                        int x=sideA?patch.Strips[k-1].BandA:patch.Strips[k-1].BandB,y=sideA?patch.Strips[k].BandA:patch.Strips[k].BandB;
                        if(x<0 || y<0)continue;
                        var bands=sideA?ba:bb;
                        var facts=BoundaryFacts.FromBands(bands[x],bands[y],x>y);
                        var context=LegacyContext(bands[x],bands[y],x>y);
                        Assert(PlacementFromFacts(facts)==context.median && facts.Relation==context.flow,$"M3.1 transição {a} → {b} borda {k}");
                        transitionPairs++;
                    }
            }
        }
        // Terceira categoria: sempre desconhecida, nunca falsa nem zero.
        foreach(var name in BoundaryFacts.NotRepresented)
        {
            var fact=BoundaryFacts.Unrepresented<bool>(name);
            bool threw=false;try{var _=fact.Value;}catch(InvalidOperationException){threw=true;}
            Assert(fact.State==FactState.Unknown && !fact.HasValue && threw,"M3.1 fato não representado desconhecido: "+name);
        }
        bool rejected=false;try{BoundaryFacts.Unrepresented<int>("lanes");}catch(ArgumentException){rejected=true;}
        Assert(rejected,"M3.1 nome de fato fora da lista recusado");
        rejected=false;try{Fact<bool>.Declared(true,"");}catch(ArgumentException){rejected=true;}
        Assert(rejected && Fact<bool>.Declared(true,"scenario:teste").Origin=="scenario:teste","M3.1 fato declarado exige origem");
        Console.WriteLine($"M3.1 · fatos neutros: {pairs} leituras de divisa iguais ao contexto, {median} com MedianEdge reproduzido só por fatos; {transitionPairs} metades de transição; inversão física; {BoundaryFacts.NotRepresented.Count} fatos não representados sempre desconhecidos");
    }

    // M2: contrato de resolução e resolvedor de compatibilidade sobre o esquema 1.
    private static void CheckCompatibilityResolver(string root,Dictionary<string,Band[]> catalog)
    {
        var rules=MarkingCatalog.Load(Path.Combine(root,"packs/usa/markings.json"));
        var resolver=new MarkingResolver(rules);
        var group=new StrokeGroup(StrokeAnchor.Centered,new[]{new StrokeSpec(0,.15,"t",StrokePattern.Continuous)});
        var target=BoundaryRef.OnTransition(7,2);
        bool Throws(Action a){try{a();return false;}catch(ArgumentException){return true;}}
        // Invariantes da §4.5, garantidos pelas fábricas.
        var drawn=ResolvedMarking.Drawn(target,group,"r#1","role.x");
        Assert(drawn.State==MarkingState.Drawn && drawn.Group==group && drawn.Missing.Count==0 && drawn.Capability==null,"M2 Drawn");
        Assert(Throws(()=>ResolvedMarking.Drawn(target,group,null,"role.x")) && Throws(()=>ResolvedMarking.Drawn(target,null,"r","role.x")),"M2 Drawn exige grupo e RuleRef");
        Assert(Throws(()=>ResolvedMarking.Drawn(target,group,"r",null)) && Throws(()=>ResolvedMarking.Drawn(target,group,"r","")),"M3.5 Drawn exige função");
        var pending=ResolvedMarking.PendingData(target,new[]{"declared:passing@5","fact:class"},"r#2","role.x");
        Assert(pending.Group==null && pending.Missing.Count==2,"M2 PendingData");
        Assert(Throws(()=>ResolvedMarking.PendingData(target,new string[0],"r","role.x")) &&
            Throws(()=>ResolvedMarking.PendingData(target,new[]{"classe"},"r","role.x")) &&
            Throws(()=>ResolvedMarking.PendingData(target,new[]{"fact:x"},null,"role.x")) &&
            Throws(()=>ResolvedMarking.PendingData(target,new[]{"fact:x"},"r",null)),"M2 PendingData exige itens tipados, RuleRef e função");
        Assert(ResolvedMarking.Disabled(target,"role.x","cenário").Origin=="cenário" &&
            Throws(()=>ResolvedMarking.Disabled(target,"role.x",null)),"M2 Disabled exige Origin");
        Assert(ResolvedMarking.NotApplicable(target,"role.x","r#3").RuleRef=="r#3" &&
            Throws(()=>ResolvedMarking.NotApplicable(target,"role.x",null)),"M2 NotApplicable exige RuleRef");
        Assert(ResolvedMarking.Unsupported(target,"role.x","pack:role.x").RuleRef==null &&
            ResolvedMarking.Unsupported(target,"role.x","engine:pattern.dotted","r#4").RuleRef=="r#4" &&
            Throws(()=>ResolvedMarking.Unsupported(target,"role.x","pack:role.x","r")) &&
            Throws(()=>ResolvedMarking.Unsupported(target,"role.x","engine:pattern.dotted")) &&
            Throws(()=>ResolvedMarking.Unsupported(target,"role.x","dotted","r")),"M2 Unsupported: pack: sem regra, engine: com regra");
        // Adaptador: mesmo grupo do esquema 1 em todas as divisas, só Drawn, sem função.
        int drawnCount=0,empty=0;
        foreach(var entry in catalog)
        {
            var bands=entry.Value;
            double width=bands.Sum(b=>b.width);
            Assert(Alignment.TryCreate(new Point(0,0),new Point(50,0),new Point(100,0),width,out var axis,out var why),why);
            var forward=new PhysicalRoad(1,entry.Key,axis,new long[]{10,20});
            var backward=new PhysicalRoad(1,entry.Key,axis,new long[]{20,10});
            var results=resolver.ResolveRoad(forward,bands);
            var other=resolver.ResolveRoad(backward,bands);
            Assert(results.Length==bands.Length+1 && results[0]==null && results[bands.Length]==null,"M2 bordas externas sem resultado legado "+entry.Key);
            for(int k=1;k<bands.Length;k++)
            {
                var legacy=rules.Resolve(entry.Key,BoundaryFacts.FromBands(bands[k-1],bands[k]));
                var r=results[k];
                if(legacy==null){Assert(r==null && other[k]==null,"M2 sem resultado onde o esquema 1 não pinta "+entry.Key+"#"+k);empty++;continue;}
                drawnCount++;
                Assert(r is DrawnLegacy && r.Group.Equals(legacy) &&
                    r.RuleRef!=null && r.RuleRef.StartsWith("markings.json#rules["),"M2 Drawn igual ao esquema 1 "+entry.Key+"#"+k);
                Assert(r.Target.Equals(BoundaryRef.OnRoad(forward,k,bands.Length)) && r.Target.Ordinal==k &&
                    other[k].Target.Ordinal==bands.Length-k,"M2 ordinal canônico pelo nó de menor ID "+entry.Key+"#"+k);
            }
        }
        // Inversão: a mesma divisa física mantém o ordinal canônico.
        var avenue=catalog["local-mao-dupla"];
        double total=avenue.Sum(b=>b.width);
        Assert(Alignment.TryCreate(new Point(0,0),new Point(50,0),new Point(100,0),total,out var line,out var lineWhy),lineWhy);
        Assert(Alignment.TryCreate(new Point(100,0),new Point(50,0),new Point(0,0),total,out var back,out lineWhy),lineWhy);
        var r1=new PhysicalRoad(4,"local-mao-dupla",line,new long[]{3,9});
        var r2=new PhysicalRoad(4,"local-mao-dupla",back,new long[]{9,3});
        for(int k=0;k<=avenue.Length;k++)
            Assert(BoundaryRef.OnRoad(r1,k,avenue.Length).Equals(BoundaryRef.OnRoad(r2,avenue.Length-k,avenue.Length)),"M2 ordinal estável na inversão #"+k);
        // Transições: resolvedor igual ao oráculo do comportamento anterior do cliente.
        int sides=0;
        foreach(var (a,b) in new[]{("local-mao-dupla","avenida-canteiro"),("avenida-canteiro","local-mao-dupla"),
            ("local-mao-dupla","bike-collector"),("four-lane-arterial","avenida-canteiro"),
            ("one-way-collector","one-way-arterial"),("tree-lined-local","grand-boulevard")})
        {
            var book=new Sketchbook(catalog);
            foreach(var (id,x0,x1) in new[]{(a,0.0,150.0),(b,150.0,300.0)})
            {
                Assert(Alignment.TryCreate(new Point(x0,0),new Point((x0+x1)*.5,0),new Point(x1,0),catalog[id].Sum(z=>z.width),out var p,out var e),e);
                Assert(book.Commit(book.Propose(id,p,out e)),id+" "+e);
            }
            JunctionPatch patch=null;
            foreach(var pair in book.Layout.Nodes)if(pair.Value[0].Patch!=null && pair.Value[0].Patch.IsTransition)patch=pair.Value[0].Patch;
            Assert(patch!=null,"M2 transição "+a+" → "+b);
            var ra=book.Road(patch.RoadA);var rb=book.Road(patch.RoadB);
            var ba=catalog[ra.ProfileId];var bb=catalog[rb.ProfileId];
            var res=resolver.ResolveTransition(patch,ra,rb,ba,bb);
            for(int k=1;k<patch.Strips.Count;k++)
            {
                var l=patch.Strips[k-1];var r=patch.Strips[k];
                StrokeGroup Key(bool sideA)
                {
                    int x=sideA?l.BandA:l.BandB,y=sideA?r.BandA:r.BandB;
                    var bands=sideA?ba:bb;
                    if(x<0 || y<0)return null;
                    return rules.Resolve(sideA?ra.ProfileId:rb.ProfileId,BoundaryFacts.FromBands(bands[x],bands[y],x>y));
                }
                var keyA=Key(true);var keyB=Key(false);
                if(keyA==null && keyB!=null && keyB.Anchor!=StrokeAnchor.Centered)keyA=keyB;
                if(keyB==null && keyA!=null && keyA.Anchor!=StrokeAnchor.Centered)keyB=keyA;
                Assert(StrokeGroup.Same(keyA,res.SideA[k]?.Group) && StrokeGroup.Same(keyB,res.SideB[k]?.Group),$"M2 transição {a} → {b} borda {k}");
                foreach(var m in new[]{res.SideA[k],res.SideB[k]})
                    if(m!=null){sides++;Assert(m.Target.Transition && m.Target.Ordinal==k,"M2 alvo da transição");}
            }
        }
        // Nó da transição: correto com a via A em qualquer orientação e único por transição,
        // inclusive num laço de duas vias que compartilham as duas pontas (se o motor o aceitar).
        int nodeCases=0;
        foreach(bool flipA in new[]{false,true})
        {
            var book=new Sketchbook(catalog);
            Assert(Alignment.TryCreate(flipA?new Point(150,0):new Point(0,0),new Point(75,0),flipA?new Point(0,0):new Point(150,0),
                catalog["local-mao-dupla"].Sum(z=>z.width),out var pa,out var ea),ea);
            Assert(book.Commit(book.Propose("local-mao-dupla",pa,out ea)),ea);
            Assert(Alignment.TryCreate(new Point(150,0),new Point(225,0),new Point(300,0),catalog["avenida-canteiro"].Sum(z=>z.width),out var pb,out var eb),eb);
            Assert(book.Commit(book.Propose("avenida-canteiro",pb,out eb)),eb);
            foreach(var pair in book.Layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var t=resolver.ResolveTransition(patch,book.Road(patch.RoadA),book.Road(patch.RoadB),
                    catalog[book.Road(patch.RoadA).ProfileId],catalog[book.Road(patch.RoadB).ProfileId]);
                foreach(var m in t.SideA)if(m!=null){Assert(m.Target.Owner==pair.Key,"M2 nó da transição com a via A "+(flipA?"invertida":"direta"));nodeCases++;}
            }
        }
        var loop=new Sketchbook(catalog);
        bool loopBuilt=Alignment.TryCreate(new Point(0,0),new Point(100,120),new Point(200,0),catalog["local-mao-dupla"].Sum(z=>z.width),out var la,out var le) &&
            loop.Commit(loop.Propose("local-mao-dupla",la,out le)) &&
            Alignment.TryCreate(new Point(200,0),new Point(100,-120),new Point(0,0),catalog["tree-lined-local"].Sum(z=>z.width),out var lb,out le) &&
            loop.Commit(loop.Propose("tree-lined-local",lb,out le));
        var loopNodes=new HashSet<long>();int loopPatches=0;
        if(loopBuilt)
            foreach(var pair in loop.Layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                loopPatches++;
                var t=resolver.ResolveTransition(patch,loop.Road(patch.RoadA),loop.Road(patch.RoadB),
                    catalog[loop.Road(patch.RoadA).ProfileId],catalog[loop.Road(patch.RoadB).ProfileId]);
                foreach(var m in t.SideA)if(m!=null){Assert(m.Target.Owner==pair.Key,"M2 nó correto no laço");loopNodes.Add(m.Target.Owner);}
            }
        string loopNote=!loopBuilt?"laço de duas vias recusado pelo motor":loopPatches==2?$"laço com duas transições em nós distintos ({loopNodes.Count})":$"laço com {loopPatches} transição(ões)";
        Console.WriteLine($"M2 · nó da transição correto com a via A direta e invertida ({nodeCases} divisas); {loopNote}");
        Console.WriteLine($"M2 · contrato com invariantes dos quatro estados; adaptador igual ao esquema 1 em {drawnCount} divisas pintadas e {empty} sem resultado; ordinal canônico e estável na inversão; seis transições iguais ao oráculo anterior ({sides} metades pintadas)");
    }

    private static void CheckRegionalMarkings(string root, Dictionary<string,Band[]> catalog)
    {
        string source=Path.Combine(root,"packs/usa/markings.json");
        var rules=MarkingCatalog.Load(source);
        BoundaryFacts Context(string id,int left) =>
            BoundaryFacts.FromBands(catalog[id][left],catalog[id][left+1]);
        var dashed=rules.Resolve("four-lane-arterial",Context("four-lane-arterial",2));
        var dashStroke=dashed.Strokes[0];
        Assert(dashed.Strokes.Count==1 && dashStroke.ColorToken=="marking.white" && Math.Abs(dashStroke.Width-.1524)<1e-9 &&
            dashStroke.Pattern.Kind==StrokePatternKind.Dashed &&
            Math.Abs(dashStroke.Pattern.Segment-3.048)<1e-9 && Math.Abs(dashStroke.Pattern.Gap-9.144)<1e-9,"Unidades do pacote USA");
        var center=Context("four-lane-arterial",3);
        var doubleLine=rules.Resolve("four-lane-arterial",center);
        Assert(doubleLine.Strokes.Count==2 && doubleLine.Strokes[0].ColorToken=="marking.yellow" &&
            doubleLine.Strokes[0].Pattern.Period==0 && doubleLine.Strokes[1].Pattern.Period==0,"Centro duplo da arterial");
        var left=doubleLine.Extent(0,.08,.08);
        var right=doubleLine.Extent(1,.08,.08);
        Assert(left.From>=-.080001 && right.To<=.080001 && left.To<right.From,"Traços duplos independentes");
        Assert(rules.Resolve("local-mao-dupla",Context("local-mao-dupla",1))==null,"Sem linha central automática");
        Assert(rules.Resolve("another-pack-profile",center)==null,"Regra de centro não se propaga");
        Assert(rules.Resolve("bike-collector",Context("bike-collector",1))==null,"Ciclovia fora desta regra");
        var medianLeft=rules.Resolve("avenida-canteiro",Context("avenida-canteiro",2));
        var medianRight=rules.Resolve("avenida-canteiro",Context("avenida-canteiro",3));
        Assert(medianLeft.Strokes[0].ColorToken=="marking.yellow" && medianRight.Strokes[0].ColorToken=="marking.yellow" &&
            medianLeft.Anchor==StrokeAnchor.InsideLeft &&
            medianRight.Anchor==StrokeAnchor.InsideRight,"Bordos internos da avenida");
        Assert(medianLeft.Extent(0,3,0).To==0 && medianRight.Extent(0,0,3).From==0,
            "Bordos no asfalto sem invasão do canteiro de largura zero");
        var avenue=catalog["avenida-canteiro"];
        var reverse=rules.Resolve("avenida-canteiro",BoundaryFacts.FromBands(avenue[3],avenue[2],true));
        Assert(reverse.Anchor==StrokeAnchor.InsideRight,"Bordo preservado com a seção invertida");
        Assert(rules.Resolve("avenida-canteiro",BoundaryFacts.FromBands(avenue[3],avenue[3]))==null,
            "Sem pintura entre dois canteiros");
        CheckStrokeGroupParity(rules,catalog);
        string alternate=Path.Combine(Path.GetTempPath(),"uw-markings-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            var json=File.ReadAllText(source);
            File.WriteAllText(alternate,json.Replace("\"dashFt\": 10","\"dashFt\": 15"));
            Assert(Math.Abs(MarkingCatalog.Load(alternate)
                .Resolve("four-lane-arterial",Context("four-lane-arterial",2)).Strokes[0].Pattern.Segment-4.572)<1e-9,
                "Comprimento alterado somente pelo pacote");
            File.WriteAllText(alternate,json.Replace("\"widthStatus\": \"option\",",""));
            bool rejected=false;
            try { MarkingCatalog.Load(alternate); }
            catch(InvalidDataException error){rejected=error.Message.Contains(alternate);}
            Assert(rejected,"Regra sem classificação é recusada com caminho");
        }
        finally { File.Delete(alternate); }
        Console.WriteLine("U04.3c · catálogo USA, escopo, traços duplos, unidades e validação do arquivo");
    }

    internal static void Run()
    {
        var dir=new DirectoryInfo(Environment.CurrentDirectory);
        while(dir!=null && !File.Exists(Path.Combine(dir.FullName,"packs/usa/roads.json")))dir=dir.Parent;
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir.FullName,"packs/usa/roads.json")));
        var catalog=data.RootElement.GetProperty("profiles").EnumerateArray().ToDictionary(
            p=>p.GetProperty("id").GetString(),p=>JsonSerializer.Deserialize<Band[]>(p.GetProperty("elements").GetRawText(),
            new JsonSerializerOptions{IncludeFields=true}));
        CheckRegionalMarkings(dir.FullName,catalog);
        CheckCompatibilityResolver(dir.FullName,catalog);
        CheckBoundaryFacts(catalog);
        CheckMarkingPack(dir.FullName,catalog);
        CheckSemanticResolver(dir.FullName,catalog);
        CheckResolverSwitch(dir.FullName,catalog);
        CheckCleanup(dir.FullName,catalog);
        CheckBoundaryChains(catalog);
        CheckResolvedStrokes(dir.FullName,catalog);
        CheckStrokePhases(dir.FullName,catalog);
        foreach(var entry in data.RootElement.GetProperty("profiles").EnumerateArray())
        {
            var id=entry.GetProperty("id").GetString();
            var bands=catalog[id];
            var total=entry.GetProperty("width").GetDouble();
            Assert(RoadSection.TryCreate(bands,total,out var section,out var why),id+" "+why);
            Assert(!RoadSection.TryCreate(bands,total+.25,out _,out _),"largura incompatível");
            foreach(double bend in new[]{0d,45d,-130d})
            {
                var path=PathOf(id,new Point(0,0),new Point(320,0),new Point(160,bend));
                var network=new Sketchbook(catalog);
                Assert(network.Commit(network.Propose(id,path,out var failure)),id+" "+failure);
                var cursor=section.Scan();
                double edge=0;
                while(cursor.MoveNext())
                {
                    Assert(cursor.From==edge && Math.Abs(cursor.To-edge-bands[cursor.Index].width)<1e-7,"intervalos "+id);
                    var mirror=section.Scan(true);
                    while(mirror.MoveNext() && mirror.Index!=cursor.Index){}
                    Assert(Math.Abs(mirror.From+cursor.To-total)<1e-7 && Math.Abs(mirror.To+cursor.From-total)<1e-7,"boca "+id);
                    foreach(double parameter in new[]{.15,.5,.85})
                    {
                        var p=path.At(parameter)+path.TangentAt(parameter).Left*((total-cursor.From-cursor.To)*.5);
                        var hit=network.Pick(p,.01);
                        Assert(hit.Kind==PickKind.Road && hit.Band==cursor.Index && hit.BandKind==bands[cursor.Index].kind,
                            $"seção {id} curva {bend} t={parameter} faixa {cursor.Index} obtida {hit.Band}");
                    }
                    edge=cursor.To;
                }
                Assert(edge==total,"limite externo");
            }
        }
        Console.WriteLine($"U04.1 · {catalog.Count} perfis em reta e duas curvas, seleção e bocas espelhadas");
        const string ave="avenida-canteiro",local="local-mao-dupla",collector="one-way-collector";
        Alignment PathOf(string id,Point a,Point b,Point? h=null)
        {
            Assert(Alignment.TryCreate(a,h??(a+b)*.5,b,catalog[id].Sum(x=>x.width),out var axis,out var error),error);
            return axis;
        }
        void Add(Sketchbook city,string id,double x,double z,double xx,double zz,Point? h=null)
        {
            var axis=PathOf(id,new Point(x,z),new Point(xx,zz),h);
            Assert(city.Commit(city.Propose(id,axis,out var error)),id+" "+error);
        }
        // Esquina: passeio nunca mais estreito que a menor largura das bocas, meio-fio
        // tangente aos braços nas duas pontas e sem quinas ao longo da concordância.
        string Quality(JunctionPatch patch,string name)
        {
            double Angle(Point a,Point b)=>Math.Abs(Math.Atan2(a.Left.Dot(b)*-1,a.Dot(b)))*180/Math.PI;
            double DistanceTo(Point p,Point[] line)
            {
                double best=double.MaxValue;
                for(int i=1;i<line.Length;i++)
                {
                    var d=line[i]-line[i-1];double len2=d.Dot(d);
                    double k=len2<1e-18?0:Math.Max(0,Math.Min(1,(p-line[i-1]).Dot(d)/len2));
                    best=Math.Min(best,(p-(line[i-1]+d*k)).Length);
                }
                return best;
            }
            int rounded=0;double worstWidth=double.MaxValue,worstTurn=0;
            foreach(var c in patch.Corners.Where(c=>c.Filleted))
            {
                rounded++;
                double need=Math.Min(c.WidthFrom,c.WidthTo);
                if(need>1e-9)
                    foreach(var (q,other) in c.Curb.Select(q=>(q,c.Back)).Concat(c.Back.Select(q=>(q,c.Curb))))
                    {
                        // Tolerância de corda do domínio: a borda é poligonal, o arco verdadeiro não.
                        double width=DistanceTo(q,other);
                        worstWidth=Math.Min(worstWidth,width/need);
                        Assert(width>need-Alignment.ChordTolerance,$"{name}: passeio estreito na esquina ({width:F3} m de {need:F3} m)");
                    }
                var first=c.Curb[1]-c.Curb[0];var last=c.Curb[c.Curb.Length-1]-c.Curb[c.Curb.Length-2];
                // O arco é discretizado a cada 7,5°: a primeira corda desvia até metade do passo.
                double ea=Angle(first,c.U*-1),eb=Angle(last,c.V);
                Assert(ea<4 && eb<4,$"{name}: meio-fio sem tangência na boca ({ea:F1}° e {eb:F1}°)");
                for(int i=2;i<c.Curb.Length;i++)
                {
                    var a=c.Curb[i-1]-c.Curb[i-2];var b=c.Curb[i]-c.Curb[i-1];
                    if(a.Length<1e-6 || b.Length<1e-6)continue;
                    worstTurn=Math.Max(worstTurn,Angle(a,b));
                }
                Assert(worstTurn<8,$"{name}: quina de {worstTurn:F1}° no meio-fio");
            }
            Assert(rounded>0,name+": nenhuma esquina concordada");
            return $"{rounded} esquinas concordadas, passeio ≥ {(worstWidth==double.MaxValue?1:worstWidth):P0} da menor largura, maior deflexão {worstTurn:F1}°";
        }

        void Check(Sketchbook city,string name,int degree)
        {
            var arms=city.Layout.Groups.Single(x=>x.Count==degree);
            var patch=arms[0].Patch;
            Assert(patch!=null && patch.Area>0 && patch.Contour.Count>degree*2,name);
            foreach(var arm in arms)
            {
                var bands=catalog[arm.Road.ProfileId];
                for(int i=0;i<bands.Length;i++)
                {
                    var faces=patch.Faces.Where(x=>x.RoadId==arm.Road.Id && x.BandIndex==i).ToArray();
                    Assert(faces.Length==2 && faces.All(x=>x.Kind==bands[i].kind),"Banda "+i);
                    var cut=faces[0];
                    var path=arm.Road.Path;
                    var row=JunctionLayout.Section(path,arm.Station);
                    var lateral=path.TangentAt(path.ParameterAtDistance(arm.Station)).Left;
                    double from=(row.left-cut.B.P).Dot(lateral);
                    double to=(row.left-cut.C.P).Dot(lateral);
                    Assert(Math.Abs(Math.Min(from,to)-bands.Take(i).Sum(b=>b.width))<1e-6 &&
                        Math.Abs(Math.Abs(to-from)-bands[i].width)<1e-6 && (from>to)==arm.Start,"Orientação "+i);
                }
            }
            Assert(patch.Faces.All(t=>(t.B.P-t.A.P).Left.Dot(t.C.P-t.A.P)>0),"Inversão");
            var bytes=city.Save();
            var copy=Sketchbook.Open(bytes,catalog);
            var restored=copy.Layout.Groups.Single(x=>x.Count==degree)[0].Patch;
            Assert(bytes.SequenceEqual(copy.Save()) && patch.Contour.SequenceEqual(restored.Contour),"Persistência");
            city.Undo();city.Redo();
            Assert(bytes.SequenceEqual(city.Save()),"Histórico");
            Console.WriteLine($"{name}: {degree} braços, {patch.Faces.Count} triângulos, {patch.Area:F2} m² · {Quality(patch,name)}");
        }

        var t=new Sketchbook(catalog);
        Add(t,ave,-100,0,100,0);Add(t,local,0,-100,0,0);
        Check(t,"T com canteiro e rua local",3);
        var x=new Sketchbook(catalog);
        Add(x,ave,-100,0,100,0);Add(x,collector,0,-100,0,100);
        Check(x,"X com coletora assimétrica",4);
        var y=new Sketchbook(catalog);
        Add(y,ave,-100,0,0,0);Add(y,local,0,0,65,85);Add(y,collector,80,-80,0,0);
        Check(y,"Três larguras",3);
        var curve=new Sketchbook(catalog);
        Add(curve,ave,-100,0,100,0,new Point(0,25));
        Add(curve,"bike-collector",0,12.5,0,-100,new Point(12,-40));
        Check(curve,"T curvo com ciclovia",3);
        var ll=new Sketchbook(catalog);
        Add(ll,local,-100,0,100,0);Add(ll,local,0,-100,0,100);
        Check(ll,"X rua local × rua local",4);
        var aa=new Sketchbook(catalog);
        Add(aa,ave,-100,0,100,0);Add(aa,ave,0,-100,0,100);
        Check(aa,"X avenida × avenida",4);
        var ob=new Sketchbook(catalog);
        Add(ob,ave,-100,0,100,0);Add(ob,collector,-50,-86.6,50,86.6);
        Check(ob,"X oblíquo 60° avenida × coletora",4);
        foreach(int deg in new[]{45,60,90,120,135})
        {
            var tt=new Sketchbook(catalog);
            double r=deg*Math.PI/180;
            Add(tt,ave,-100,0,100,0);Add(tt,local,0,0,100*Math.Cos(r),-100*Math.Sin(r));
            Check(tt,$"T a {deg}° avenida × rua local",3);
        }
        StageEChecks.Run(catalog,Add,t,x,y,curve,ob);
        void Transition(string source,string target,bool reverse=false,bool bend=false)
        {
            var city=new Sketchbook(catalog);
            Add(city,source,-150,0,0,0);
            var before=city.Save();
            var original=State(city);
            var end=new Point(150,bend?50:0);
            var origin=new Point(0,0);
            var path=PathOf(target,reverse?end:origin,reverse?origin:end,new Point(75,0));
            var change=city.Propose(target,path,out var why);
            Assert(change!=null && before.SequenceEqual(city.Save()),source+" → "+target+" "+why);
            Assert(city.Commit(change),"confirmar transição");
            var node=city[0].EndId;
            var taper=city.Layout.ArmsAt(node)[0].Patch;
            Assert(taper.IsTransition && taper.Area>0 && taper.Faces.All(f=>f.BandIndex>=0 &&
                catalog[city.Road(f.RoadId).ProfileId][f.BandIndex].kind==f.Kind),"origem das bandas");
            double half=city.Layout.Trim(city[0].Id,false);
            Assert(half==city.Layout.Trim(city[1].Id,!reverse),"recortes simétricos");
            if(!bend)Assert(Math.Abs(taper.Area-half*(city[0].Path.Width+path.Width))<1e-6,"área sem buracos");
            Assert(city.Pick(new Point(half*.5,0),.1).Kind==PickKind.Junction,"seleção na transição");
            var after=city.Save();
            var opened=Sketchbook.Open(after,catalog);
            Assert(opened.Layout.ArmsAt(node)[0].Patch.IsTransition && opened.Save().SequenceEqual(after),"persistência");
            city.Undo();Assert(original==State(city) && city.Layout.Trim(city[0].Id,false)==0,"desfazer transição");
            city.Redo();Assert(after.SequenceEqual(city.Save()),"refazer transição");
        }
        Transition(local,ave);
        Transition(ave,local,true);
        Transition(local,"bike-collector",false,true);
        Transition("four-lane-arterial",ave);
        Transition("one-way-collector","one-way-arterial");
        Transition("tree-lined-local","grand-boulevard");
        Console.WriteLine("U04.2 · transições de perfil, área, seleção, histórico e persistência");
        // Cena do ensaio em Play (três pares em X de -120 a 120). Com subida de 32 m, a local
        // termina em Z=-16 e sua borda (Z=-10) invade a avenida do par central (borda em Z=-13,6):
        // recusa espacial correta, sem mutação. Com subida de 16 m sobra folga e a cena é válida.
        SpatialDiagnostic? probeHit=null;
        string ProbeScene(double rise)
        {
            probeHit=null;
            var city=new Sketchbook(catalog);
            void Pair(string a,string b,double z,double up)
            {
                Add(city,a,-120,z,0,z);
                var path=PathOf(b,new Point(0,z),new Point(120,z+up),new Point(60,z));
                var before=city.Save();
                var change=city.Propose(b,path,out var why,out var diag);
                if(change==null)
                {
                    Assert(before.SequenceEqual(city.Save()),"recusa sem mutação");
                    probeHit=diag;
                    throw new OperationCanceledException(why);
                }
                Assert(city.Commit(change),b+" "+why);
            }
            Pair(local,ave,48,0);
            Pair("four-lane-arterial",ave,0,0);
            try{Pair("bike-collector",local,-48,rise);}
            catch(OperationCanceledException e){return e.Message+"|"+city.Count;}
            int transitions=0;
            foreach(var g in city.Layout.Groups)if(g.Count==2 && g[0].Patch!=null && g[0].Patch.IsTransition)transitions++;
            return "ok|"+city.Count+"|"+transitions;
        }
        var invalid=ProbeScene(32);
        Assert(invalid.StartsWith("As vias se sobrepõem") && invalid.EndsWith("|5") && probeHit.HasValue &&
            probeHit.Value.Kind==SpatialDiagnosticKind.FootprintOverlap,"Cena do ensaio: invasão da avenida recusada "+invalid);
        Console.WriteLine($"Cena do ensaio com subida de 32 m: recusa {probeHit.Value.Kind} entre as vias {probeHit.Value.FirstRoadId} e {probeHit.Value.SecondRoadId} em ({probeHit.Value.Location.X:F1}; {probeHit.Value.Location.Z:F1}), 5 trechos mantidos");
        var valid=ProbeScene(16);
        Assert(valid=="ok|6|3","Cena do ensaio afastada: seis trechos e três transições "+valid);
        Console.WriteLine("Cena do ensaio com subida de 16 m: 6 trechos e 3 transições");
        // Recusas específicas da transição, sempre sem mutação.
        string Refused(Action<Sketchbook> setup,string profile,Point from,Point to)
        {
            var city=new Sketchbook(catalog);
            setup(city);
            var before=city.Save();
            var change=city.Propose(profile,PathOf(profile,from,to),out var why,out var diag);
            Assert(change==null && before.SequenceEqual(city.Save()),"recusa sem mutação: "+profile+" "+why);
            return why+" ["+(diag.HasValue?diag.Value.Kind.ToString():"-")+"]";
        }
        string shortRun=Refused(c=>Add(c,local,-8,0,0,0),ave,new Point(0,0),new Point(150,0));
        Assert(shortRun.StartsWith("Espaço insuficiente para transição de perfil"),"Transição curta "+shortRun);
        string opposed=Refused(c=>Add(c,"one-way-collector",-150,0,0,0),"one-way-arterial",new Point(150,0),new Point(0,0));
        Assert(opposed.StartsWith("Sentidos incompatíveis para transição em linha"),"Mão única oposta "+opposed);
        // Vizinho fora da rua local e fora da avenida recortada, mas dentro do alargamento da transição.
        string neighbour=Refused(c=>{Add(c,local,-150,0,0,0);Add(c,local,-60,-18,10,-18);},ave,new Point(0,0),new Point(150,0));
        Assert(neighbour.StartsWith("A transição invade outra superfície") || neighbour.StartsWith("As vias se sobrepõem"),"Transição contra vizinho "+neighbour);
        var clear=new Sketchbook(catalog);
        Add(clear,local,-150,0,0,0);Add(clear,local,-60,-30,10,-30);Add(clear,ave,0,0,150,0);
        Assert(clear.Count==3,"Vizinho afastado aceito");
        Console.WriteLine("Recusas de transição: "+shortRun+" · "+opposed+" · "+neighbour);
        // Mudança de perfil de uma via existente cria a transição no nó em linha.
        var revise=new Sketchbook(catalog);
        Add(revise,local,-150,0,0,0);Add(revise,local,0,0,150,0);
        long joint=revise[0].EndId;
        Assert(revise.Layout.ArmsAt(joint)[0].Patch==null,"continuidade direta antes da troca");
        var plain=State(revise);var plainBytes=revise.Save();
        var swap=revise.ChangeProfile(revise[1].Id,ave,out var swapWhy);
        Assert(swap!=null && plainBytes.SequenceEqual(revise.Save()),"troca de perfil: prévia isolada "+swapWhy);
        Assert(revise.Commit(swap) && revise.Layout.ArmsAt(joint)[0].Patch.IsTransition,"troca de perfil cria transição");
        var swapped=revise.Save();
        Assert(Sketchbook.Open(swapped,catalog).Layout.ArmsAt(joint)[0].Patch.IsTransition,"troca de perfil: reabertura");
        revise.Undo();Assert(State(revise)==plain && revise.Layout.ArmsAt(joint)[0].Patch==null,"troca de perfil: desfazer");
        revise.Redo();Assert(swapped.SequenceEqual(revise.Save()),"troca de perfil: refazer");
        Console.WriteLine("Troca de perfil em via existente: transição criada, prévia isolada, UWR1, desfazer e refazer");
        // U04.3a · Continuidade da sinalização nas transições, sem regra nova.
        // Divisas da transição coincidem com as divisas das vias no recorte, e a coordenada
        // longitudinal (fase do tracejado) é contínua em transições, divisões e inversões.
        Point BoundaryOf(PhysicalRoad road,double station,int left,int right)
        {
            var bands=catalog[road.ProfileId];
            int edge=Math.Min(left,right);
            double offset=0;for(int j=0;j<=edge;j++)offset+=bands[j].width;
            var row=JunctionLayout.Section(road.Path,station);
            return row.left+(row.right-row.left)*(offset/road.Path.Width);
        }
        double worstSeam=0,worstJump=0;
        void Continuity(string source,string target,bool reverse=false,bool bend=false)
        {
            var city=new Sketchbook(catalog);
            Add(city,source,-150,0,0,0);
            var end=new Point(150,bend?50:0);
            var path=PathOf(target,reverse?end:new Point(0,0),reverse?new Point(0,0):end,new Point(75,0));
            Assert(city.Commit(city.Propose(target,path,out var why)),"U04.3a "+why);
            var taper=city.Layout.ArmsAt(city[0].EndId)[0].Patch;
            var rowsT=taper.Rows;
            Assert(taper.Strips.Count==rowsT[0].Edges.Length-1 && rowsT.Count>=4,"U04.3a divisas expostas");
            Assert(rowsT[0].RoadId==taper.RoadA && rowsT[rowsT.Count-1].RoadId==taper.RoadB,"U04.3a ordem das linhas");
            foreach(var (row,useA) in new[]{(rowsT[0],true),(rowsT[rowsT.Count-1],false)})
            {
                var road=city.Road(row.RoadId);
                var arm=city.Layout.ArmsAt(city[0].EndId).Single(x=>x.Road.Id==road.Id);
                Assert(Math.Abs(row.Station-arm.Station)<1e-9,"U04.3a linha na estaca do recorte");
                for(int k=1;k<taper.Strips.Count;k++)
                {
                    int x=useA?taper.Strips[k-1].BandA:taper.Strips[k-1].BandB;
                    int y=useA?taper.Strips[k].BandA:taper.Strips[k].BandB;
                    if(x<0 || y<0 || Math.Abs(x-y)!=1)continue;
                    double seam=(row.Edges[k]-BoundaryOf(road,row.Station,x,y)).Length;
                    worstSeam=Math.Max(worstSeam,seam);
                    Assert(seam<1e-6,$"U04.3a emenda {source} → {target}: {seam}");
                }
            }
            var marks=MarkingChains.Build(city.Layout);
            Assert(marks.Count==1,"U04.3a uma cadeia atravessa a transição");
            double previous=double.NaN;int sign=0;
            foreach(var row in rowsT)
            {
                double c=marks.Coordinate(city.Road(row.RoadId),row.Station);
                if(!double.IsNaN(previous))
                {
                    double step=c-previous;
                    if(sign==0)sign=Math.Sign(step);
                    Assert(Math.Sign(step)==sign || Math.Abs(step)<1e-9,"U04.3a coordenada monótona");
                    worstJump=Math.Max(worstJump,Math.Abs(step));
                }
                previous=c;
            }
            var ra=city.Road(taper.RoadA);var rb=city.Road(taper.RoadB);
            long node=city[0].EndId;
            double atA=marks.Coordinate(ra,ra.StartId==node?0:ra.Path.Length);
            double atB=marks.Coordinate(rb,rb.StartId==node?0:rb.Path.Length);
            Assert(Math.Abs(atA-atB)<1e-9,"U04.3a fase contínua no nó");
        }
        Continuity(local,ave);
        Continuity(ave,local,true);
        Continuity(local,"bike-collector",false,true);
        Continuity("four-lane-arterial",ave);
        Continuity("one-way-collector","one-way-arterial");
        Continuity("tree-lined-local","grand-boulevard");
        // Divisão, inversão e histórico não deslocam a fase num mesmo ponto do mundo.
        var line=new Sketchbook(catalog);
        Add(line,local,0,0,300,0);
        long original=line[0].Id;
        double Phase(Sketchbook book,Point at)
        {
            var marks=MarkingChains.Build(book.Layout);
            for(int i=0;i<book.Count;i++)
            {
                var r=book[i];double t=r.Path.Project(at);
                if((r.Path.At(t)-at).Length<1e-6)return marks.Coordinate(r,r.Path.DistanceAt(t));
            }
            throw new Exception("ponto fora");
        }
        var probe=new Point(180,0);
        double before=Phase(line,probe);
        Assert(line.Commit(line.Split(original,new Point(100,0),out var splitWhy)),"U04.3a divisão "+splitWhy);
        Assert(line.Count==2 && Math.Abs(Phase(line,probe)-before)<1e-9,"U04.3a fase após divisão");
        line.Undo();
        Assert(Math.Abs(Phase(line,probe)-before)<1e-9,"U04.3a fase após desfazer");
        line.Redo();
        Assert(Math.Abs(Phase(line,probe)-before)<1e-9,"U04.3a fase após refazer");
        line.Undo();
        Assert(line.Commit(line.Reverse(original,out var reverseWhy)),"U04.3a inversão "+reverseWhy);
        Assert(Math.Abs(Phase(line,probe)-before)<1e-9,"U04.3a fase independente do sentido de desenho");
        var corner=new Sketchbook(catalog);
        Add(corner,local,0,0,100,0);Add(corner,local,100,0,100,100);
        Assert(MarkingChains.Build(corner.Layout).Count==2,"U04.3a cadeia para na esquina em L");
        Console.WriteLine($"U04.3a · seis transições: emenda máx. {worstSeam:E1} m, passo máx. da coordenada {worstJump:F2} m; fase igual após divisão, desfazer, refazer e inversão; cadeia para na esquina");
        for(int i=1;i<=30;i++)
        {
            Add(t,ave,-100,200*i,100,200*i);
            Add(t,local,0,200*i-100,0,200*i);
        }
        long node=t[0].EndId;
        var timings=new List<double>();
        for(int i=0;i<51;i++)
        {
            var timer=Stopwatch.StartNew();
            var move=t.Move(node,new Point(2+i*.01,1),out var error);
            Assert(move!=null && move.Rebuilt==1,error+" Recalcular somente a junção alterada");
            if(i>0)timings.Add(timer.Elapsed.TotalMilliseconds);
        }
        timings.Sort();
        Console.WriteLine("Nó compartilhado deslocado: "+Quality(t.Layout.Groups.Single(g=>g.Any(a=>a.Road==t[0])&&g.Count==3)[0].Patch,"Nó deslocado"));
        Console.WriteLine($"31 junções, 50 prévias, 1 reconstruída por operação. Mediana {timings[25]:F3} ms, p95 {timings[47]:F3} ms");
        Picking(catalog,Add);
        Reshaping(catalog,Add);
        Extending(catalog,Add);
        Relating(catalog,Add);
        Cornering(catalog,Add);
        Guiding(catalog,Add);
        Diagnostics(catalog);
        Topology(catalog);
        Reversing(catalog);
    }

    // Estado completo e exato da rede (ordem, IDs, nós, geometria e greide em "R").
    static string State(Sketchbook book)
    {
        string P(Point q)=>q.X.ToString("R")+","+q.Z.ToString("R");
        return string.Join("\n",Enumerable.Range(0,book.Count).Select(i=>book[i]).Select(r=>
            $"{r.Id}|{r.ProfileId}|{r.Path.Width:R}|{P(r.Path.Start)}|{P(r.Path.Control)}|{P(r.Path.End)}|" +
            $"{r.Path.Grade.StartHeight:R},{r.Path.Grade.EndHeight:R},{r.Path.Grade.StartSlope:R},{r.Path.Grade.EndSlope:R}|" +
            $"{string.Join(",",r.NodeIds)}"));
    }

    // Maior afastamento entre a geometria original e a união das partes.
    static double Gap(Alignment original,params Alignment[] parts)
    {
        double worst=0;
        for(int i=0;i<=400;i++)
        {
            var q=original.At(i/400.0);
            worst=Math.Max(worst,parts.Min(x=>(x.At(x.Project(q))-q).Length));
        }
        foreach(var x in parts)
            for(int i=0;i<=200;i++)
            {
                var q=x.At(i/200.0);
                worst=Math.Max(worst,(original.At(original.Project(q))-q).Length);
            }
        return worst;
    }

    static void Topology(Dictionary<string,Band[]> catalog)
    {
        Alignment Make(string id,Point a,Point c,Point b)
        {
            Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(x=>x.width),out var path,out var e),e);
            return path;
        }
        void Put(Sketchbook book,string id,Point a,Point c,Point b)
            =>Assert(book.Commit(book.Propose(id,Make(id,a,c,b),out var e)),id+" "+e);
        const string local="local-mao-dupla";

        // 1. Reta de 300 m com ramal na ponta: divisão, desfazer, refazer, UWR1 e fusão.
        var city=new Sketchbook(catalog);
        Put(city,local,new Point(0,0),new Point(150,0),new Point(300,0));
        Put(city,local,new Point(300,0),new Point(300,50),new Point(300,100));
        var original=city[0];
        long branchNode=original.EndId;
        var before=State(city);var beforeBytes=city.Save();
        var allNodes=new HashSet<long>(Enumerable.Range(0,city.Count).SelectMany(i=>city[i].NodeIds));
        var allRoads=new HashSet<long>(Enumerable.Range(0,city.Count).Select(i=>city[i].Id));
        var split=city.Split(original.Id,new Point(150,.5),out var error);
        Assert(split!=null && city.Save().AsSpan().SequenceEqual(beforeBytes),"Divisão: prévia isolada "+error);
        Assert(city.Commit(split),"Divisão aplicada");
        var a=city.Road(original.Id);
        var b=city[city.Count-1];
        Assert(city.Count==3 && !allRoads.Contains(b.Id) && b.Id>allRoads.Max(),"Divisão: ID novo de via, sem reutilizar");
        long cut=a.EndId;
        Assert(cut==b.StartId && !allNodes.Contains(cut) && cut>allNodes.Max(),"Divisão: ID novo de nó");
        Assert(a.StartId==original.StartId && b.EndId==branchNode && city.Degree(branchNode)==2 && city.Degree(cut)==2,
            "Divisão: pontas, ramal e conectividade preservados");
        Assert(a.ProfileId==local && b.ProfileId==local && a.Path.Width==original.Path.Width && b.Path.Width==original.Path.Width,"Divisão: perfil preservado");
        double straightGap=Gap(original.Path,a.Path,b.Path);
        Assert(straightGap<1e-9 && Math.Abs(a.Path.Length+b.Path.Length-original.Path.Length)<1e-9,"Divisão: geometria da reta "+straightGap);
        Assert(city.Layout.Trim(a.Id,false)==0 && city.Layout.Trim(b.Id,true)==0,"Divisão: nó em linha sem recorte");
        // Via entre junções: atravessa o nó de divisão, para no ramal.
        Assert(city.Stretch(a.Id).Select(r=>r.Id).SequenceEqual(new[]{a.Id,b.Id}) &&
            city.Stretch(b.Id).Select(r=>r.Id).SequenceEqual(new[]{a.Id,b.Id}),"Trecho atravessa a continuidade e para na esquina em L");
        var afterSplit=State(city);var splitBytes=city.Save();
        Assert(State(Sketchbook.Open(splitBytes,catalog))==afterSplit && Sketchbook.Open(splitBytes,catalog).Save().AsSpan().SequenceEqual(splitBytes),"Divisão: UWR1");
        city.Undo();
        Assert(State(city)==before && city.Degree(cut)==0,"Divisão: desfazer restaura IDs e geometria");
        city.Redo();
        Assert(State(city)==afterSplit,"Divisão: refazer");
        var merge=city.Merge(cut,out error);
        Assert(merge!=null && city.Save().AsSpan().SequenceEqual(splitBytes),"Fusão: prévia isolada "+error);
        Assert(merge.Replaced.Count==1 && merge.Replaced[b.Id]==a.Id && merge.RemovedRoads.Single().Id==b.Id,"Fusão: substituição registrada");
        Assert(merge.RetiredNodes.Contains(cut),"Fusão: nó de divisão registrado como retirado");
        Assert(!split.RetiredNodes.Contains(original.StartId) && !split.RetiredNodes.Contains(branchNode),"Divisão: pontas nunca retiradas");
        Assert(city.Commit(merge),"Fusão aplicada");
        var m=city.Road(a.Id);
        Assert(city.Count==2 && city.Road(b.Id)==null && city.Successor(b.Id)==a.Id && city.Degree(cut)==0,"Fusão: ID sobrevivente determinístico");
        Assert(m.StartId==original.StartId && m.EndId==branchNode && city.Degree(branchNode)==2,"Fusão: conectividade");
        Assert(Gap(original.Path,m.Path)<1e-9 && (m.Path.Control-original.Path.Control).Length<1e-9,"Fusão: geometria original");
        var afterMerge=State(city);var mergeBytes=city.Save();
        Assert(State(Sketchbook.Open(mergeBytes,catalog))==afterMerge,"Fusão: UWR1");
        city.Undo();
        Assert(State(city)==afterSplit && city.Successor(b.Id)==b.Id && city.Degree(cut)==2,"Fusão: desfazer restaura ID removido, nó e referências");
        city.Redo();
        Assert(State(city)==afterMerge,"Fusão: refazer");
        city.Undo();city.Undo();
        Assert(State(city)==before,"Desfazer em cadeia até a rede original");
        Console.WriteLine($"Divisão e fusão em reta: afastamento {straightGap:E1} m, IDs novos {b.Id}/{cut}, sobrevivente {a.Id}");

        // 2. Divisão sobre passagem existente reaproveita o ID dessa passagem.
        var passage=original.NodeIds[1];
        var onNode=city.Split(original.Id,original.Position(1),out error);
        Assert(onNode!=null && city.Commit(onNode) && city.Road(original.Id).EndId==passage,"Divisão sobre passagem existente "+error);
        city.Undo();

        // 3. Bézier: subdivisão exata e reconstrução da alça na fusão.
        var curve=new Sketchbook(catalog);
        Put(curve,local,new Point(0,0),new Point(100,80),new Point(200,0));
        var arc=curve[0];
        var cs=curve.Split(arc.Id,arc.Path.At(.37),out error);
        Assert(cs!=null && curve.Commit(cs),"Divisão de curva "+error);
        var c1=curve.Road(arc.Id);var c2=curve[1];
        double curveGap=Gap(arc.Path,c1.Path,c2.Path);
        Assert(curveGap<1e-9 && (c1.Path.TangentAt(1)-c2.Path.TangentAt(0)).Length<1e-12,"Divisão de curva sem alteração "+curveGap);
        Assert(curve.Layout.Trim(c1.Id,false)==0,"Curva dividida sem recorte");
        var cm=curve.Merge(c1.EndId,out error);
        Assert(cm!=null && curve.Commit(cm) && (curve.Road(arc.Id).Path.Control-arc.Path.Control).Length<1e-7,"Fusão de curva reconstrói a alça "+error);
        Assert(Gap(arc.Path,curve.Road(arc.Id).Path)<1e-7,"Fusão de curva sem alteração");
        curve.Undo();curve.Undo();
        Assert(State(curve)==State(Sketchbook.Open(curve.Save(),catalog)) && curve.Count==1,"Curva: desfazer");
        Console.WriteLine($"Divisão e fusão em Bézier: afastamento {curveGap:E1} m, alça reconstruída");

        // 4. Recusas sem mutação, com diagnóstico.
        void Refuse(Sketchbook book,Func<Sketchbook.Change> attempt,string expected,string name)
        {
            var state=book.Save();
            var change=attempt();
            Assert(change==null && book.Save().AsSpan().SequenceEqual(state),name+": recusa sem mutação");
            Console.WriteLine($"  {name}: {expected}");
        }
        string why="";
        var kink=new Sketchbook(catalog);
        Put(kink,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(kink,local,new Point(100,0),new Point(150,25),new Point(200,50));
        Refuse(kink,()=>kink.Merge(kink[0].EndId,out why),"ângulo","Fusão com ângulo");
        Assert(why=="Há um ângulo no nó. A fusão alteraria o traçado.",why);
        var g1=new Sketchbook(catalog);
        Put(g1,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(g1,local,new Point(100,0),new Point(150,0),new Point(200,50));
        Refuse(g1,()=>g1.Merge(g1[0].EndId,out why),"duas curvas","Reta seguida de curva tangente");
        Assert(why.StartsWith("Os trechos não formam uma única curva"),why);
        var mixed=new Sketchbook(catalog);
        Put(mixed,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(mixed,"tree-lined-local",new Point(100,0),new Point(125,40),new Point(150,80));
        Refuse(mixed,()=>mixed.Merge(mixed[0].EndId,out why),"perfis","Perfis diferentes");
        Assert(why=="Perfis diferentes. A fusão exige o mesmo perfil.",why);
        var opposed=new Sketchbook(catalog);
        Put(opposed,"one-way-collector",new Point(0,0),new Point(50,0),new Point(100,0));
        Put(opposed,"one-way-collector",new Point(100,100),new Point(100,50),new Point(100,0));
        Refuse(opposed,()=>opposed.Merge(opposed[0].EndId,out why),"perfil assimétrico","Fusão de perfil assimétrico em sentidos opostos");
        Assert(why.StartsWith("Perfil assimétrico ao espelhamento"),why);
        var tee=new Sketchbook(catalog);
        Put(tee,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        Put(tee,local,new Point(0,0),new Point(0,-50),new Point(0,-100));
        var stem=Enumerable.Range(0,tee.Count).Select(i=>tee[i]).Single(r=>r.Path.End.Z<-99);
        long hub=stem.StartId;
        Assert(tee.Degree(hub)==3,"T montado");
        Refuse(tee,()=>tee.Merge(hub,out why),"ramificação","Ramificação");
        Assert(tee.Stretch(stem.Id).Count==1,"Trecho para na junção");
        Assert(why=="O nó tem ramificação. A fusão eliminaria uma conexão.",why);
        Refuse(tee,()=>tee.Merge(stem.EndId,out why),"ponta livre","Ponta livre");
        Refuse(tee,()=>tee.Split(stem.Id,new Point(0,-7),out why),"junção","Divisão junto à junção");
        Assert(why=="Ponto muito próximo de uma junção. Divida mais longe da esquina.",why);
        Refuse(tee,()=>tee.Split(stem.Id,new Point(.2,-99.6),out why),"ponta","Divisão junto à ponta");
        Refuse(tee,()=>tee.Split(stem.Id,new Point(40,-50),out why),"fora","Divisão fora da via");
        Console.WriteLine("Topologia: recusas com diagnóstico e sem mutação.");
    }

    static void Reversing(Dictionary<string,Band[]> catalog)
    {
        const string local="local-mao-dupla";
        Alignment Make(string id,Point a,Point c,Point b,VerticalProfile grade)
        {
            double width=catalog[id].Sum(x=>x.width);
            Assert(Alignment.TryCreate(a,c,b,width,grade,out var path,out var error),error);
            return path;
        }
        void Put(Sketchbook city,string id,Point a,Point c,Point b,VerticalProfile grade)
        {
            var path=Make(id,a,c,b,grade);
            Assert(city.Commit(city.Propose(id,path,out var error)),id+" "+error);
        }

        var city=new Sketchbook(catalog);
        Put(city,local,new Point(0,0),new Point(80,35),new Point(160,0),
            new VerticalProfile(4,17,.03,-.02));
        Put(city,local,new Point(0,-100),new Point(0,-50),new Point(0,0),
            new VerticalProfile(0,4,.04,.03));
        Put(city,local,new Point(160,0),new Point(160,50),new Point(160,100),
            new VerticalProfile(17,0,-.02,-.04));
        var original=city.Road(city[0].Id);
        var originalState=State(city);
        var originalBytes=city.Save();
        double trimStart=city.Layout.Trim(original.Id,true);
        double trimEnd=city.Layout.Trim(original.Id,false);
        var preview=city.Reverse(original.Id,out var error);
        Assert(preview!=null && city.Save().AsSpan().SequenceEqual(originalBytes),"Inversão: prévia isolada "+error);
        Assert(city.Commit(preview),"Inversão aplicada");
        var reversed=city.Road(original.Id);
        Assert(reversed.Id==original.Id && reversed.StartId==original.EndId && reversed.EndId==original.StartId &&
            reversed.NodeIds.SequenceEqual(original.NodeIds.Reverse()),"Inversão: identidade e nós em ordem inversa");
        Assert(reversed.Path.Start.Equals(original.Path.End) && reversed.Path.Control.Equals(original.Path.Control) &&
            reversed.Path.End.Equals(original.Path.Start) && reversed.Path.Width==original.Path.Width,
            "Inversão: eixo e alça");
        var originalGrade=original.Path.Grade;
        var reversedGrade=reversed.Path.Grade;
        Assert(reversedGrade.StartHeight==originalGrade.EndHeight && reversedGrade.EndHeight==originalGrade.StartHeight &&
            reversedGrade.StartSlope==-originalGrade.EndSlope && reversedGrade.EndSlope==-originalGrade.StartSlope,
            "Inversão: greide");
        for(int i=0;i<=200;i++)
        {
            double t=i/200.0;
            Assert((original.Path.At(1-t)-reversed.Path.At(t)).Length<1e-9,"Inversão: geometria em planta");
            double oldHeight=original.Path.HeightAt(original.Path.DistanceAt(1-t));
            double newHeight=reversed.Path.HeightAt(reversed.Path.DistanceAt(t));
            Assert(Math.Abs(oldHeight-newHeight)<1e-9,"Inversão: geometria vertical");
        }
        Assert(city.Layout.Trim(reversed.Id,false)==trimStart && city.Layout.Trim(reversed.Id,true)==trimEnd,
            "Inversão: recortes físicos idênticos");
        var reversedState=State(city);
        var reversedBytes=city.Save();
        var reopened=Sketchbook.Open(reversedBytes,catalog);
        Assert(State(reopened)==reversedState && reopened.Save().AsSpan().SequenceEqual(reversedBytes),"Inversão: UWR1");
        city.Undo();
        Assert(State(city)==originalState,"Inversão: Undo");
        city.Redo();
        Assert(State(city)==reversedState,"Inversão: Redo");
        var again=city.Reverse(original.Id,out error);
        Assert(again!=null && city.Commit(again) && State(city)==originalState,"Inversão dupla restaura o estado exato "+error);
        Assert(State(Sketchbook.Open(city.Save(),catalog))==originalState,"Inversão dupla no UWR1");

        var asymmetric=new Sketchbook(catalog);
        Put(asymmetric,"one-way-collector",new Point(0,0),new Point(40,0),new Point(80,0),new VerticalProfile(0,0,0,0));
        var asymmetricBytes=asymmetric.Save();
        Assert(asymmetric.Reverse(asymmetric[0].Id,out error)==null &&
            error.StartsWith("Perfil assimétrico ao espelhamento") &&
            asymmetric.Save().AsSpan().SequenceEqual(asymmetricBytes),"Perfil assimétrico recusado sem mutação");

        var merge=new Sketchbook(catalog);
        Put(merge,local,new Point(0,0),new Point(40,16),new Point(80,0),new VerticalProfile(0,0,0,0));
        var whole=merge[0];
        var split=merge.Split(whole.Id,whole.Path.At(.5),out error);
        Assert(split!=null && merge.Commit(split),"Fusão oposta: divisão inicial "+error);
        var first=merge.Road(whole.Id);
        var second=Enumerable.Range(0,merge.Count).Select(i=>merge[i]).Single(r=>r.Id!=whole.Id);
        var reverseSecond=merge.Reverse(second.Id,out error);
        Assert(reverseSecond!=null && merge.Commit(reverseSecond),"Fusão oposta: inverter a parte removida "+error);
        var beforeMerge=State(merge);
        var beforeMergeBytes=merge.Save();
        var combined=merge.Merge(first.EndId,out error);
        Assert(combined!=null && merge.Save().AsSpan().SequenceEqual(beforeMergeBytes),"Fusão oposta: prévia "+error);
        Assert(combined.Replaced.Count==1 && combined.Replaced[second.Id]==first.Id &&
            combined.RemovedRoads.Single().Id==second.Id,"Fusão oposta: IDs preservados");
        Assert(merge.Commit(combined),"Fusão de sentidos opostos "+error);
        var result=merge.Road(first.Id);
        Assert(merge.Count==1 && result.StartId==whole.StartId && result.EndId==whole.EndId &&
            Gap(whole.Path,result.Path)<1e-8 && (whole.Path.Control-result.Path.Control).Length<1e-8,
            "Fusão oposta: geometria exata");
        var mergedState=State(merge);
        Assert(State(Sketchbook.Open(merge.Save(),catalog))==mergedState,"Fusão oposta: UWR1");
        merge.Undo();
        Assert(State(merge)==beforeMerge,"Fusão oposta: Undo");
        merge.Redo();
        Assert(State(merge)==mergedState,"Fusão oposta: Redo");
        Console.WriteLine("Inversão: eixo, greide, recortes, IDs, UWR1, Undo/Redo, perfil assimétrico e fusão oposta simétrica.");
    }

    // Prolongamentos virtuais: só pontas livres, no sentido de saída; o cruzamento
    // de dois prolongamentos tem precedência; uma ponta conectada deixa de ser referência.
    static void Extending(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"local-mao-dupla",0,0,100,0,null);
        add(city,"local-mao-dupla",200,50,200,150,null);
        Assert(city.Extensions().Count==4,"Quatro pontas livres");
        Assert(city.SnapToExtension(new Point(150,.8),2,out var ray) && !ray.Crossing &&
            Math.Abs(ray.Point.X-150)<1e-9 && Math.Abs(ray.Point.Z)<1e-9 && ray.First.Direction.X>.999,"Prolongamento do eixo");
        Assert(city.SnapToExtension(new Point(200.6,-.7),2,out var cross) && cross.Crossing &&
            (cross.Point-new Point(200,0)).Length<1e-9,"Cruzamento de prolongamentos");
        Assert(!city.SnapToExtension(new Point(150,30),2,out _),"Fora dos prolongamentos");
        Assert(!city.SnapToExtension(new Point(50,.5),2,out _),"Sem prolongamento sobre a própria via");
        Assert(city.FreeEnd(city[0].EndId,out var arrival) && arrival.X>.999,"Chegada tangente na ponta livre");
        // Continuidade: a nova via segue a tangente de chegada e a ponta deixa de ser livre.
        add(city,"local-mao-dupla",100,0,150,0,null);
        Assert(city.Degree(city[0].EndId)==2 && !city.FreeEnd(city[0].EndId,out _) && city.Extensions().Count==4,"Continuidade tangencial");
        Assert(city.SnapToExtension(new Point(199.5,1),2,out var after) && after.Crossing && (after.First.Origin.X==150 || after.Second.Origin.X==150),"Prolongamento da nova ponta");
        Console.WriteLine("Prolongamentos: eixo, cruzamento de dois prolongamentos, ponta conectada e continuidade tangencial.");
    }

    // Alinhamento relacional entre pontas: frente a frente, lado a lado, prolongamento e
    // tangente da alça; cede a nós e eixos, nunca conecta e não muta a rede.
    static void Relating(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        const string local="local-mao-dupla";
        bool Near(Point a,Point b)=>(a-b).Length<1e-9;
        Alignment Path(Point a,Point h,Point b)
        {
            Assert(Alignment.TryCreate(a,h,b,12,out var axis,out var error),error);
            return axis;
        }
        bool Align(Sketchbook book,Point cursor,Point? approach,out EndAlignment hit,double tolerance=2,
            long moving=0,long anchor=0,IReadOnlyList<AlignmentGuide> guides=null,EndAlignmentKey previous=default)
            =>book.AlignEnd(new EndAlignmentQuery{Cursor=cursor,Tolerance=tolerance,Approach=approach,
                MovingNode=moving,AnchorNode=anchor,Guides=guides,Previous=previous},out hit);
        Sketchbook Base()
        {
            var book=new Sketchbook(catalog);
            add(book,local,0,0,100,0,null);
            add(book,local,200,150,200,50,null);
            return book;
        }

        var city=Base();
        long e1=city[0].EndId,s1=city[0].StartId,e2=city[1].EndId;
        var state=State(city);
        var bytes=city.Save();

        // Duas pontas livres alinháveis: chegada oposta ao sentido de saída.
        Assert(Align(city,new Point(160,.8),new Point(-1,.01),out var facing) && facing.First.Kind==EndRelationKind.Facing &&
            facing.First.Node==e1 && !facing.Crossing && Near(facing.Position,new Point(160,0)) &&
            Math.Abs(facing.Offset-.8)<1e-9,"Relação: pontas frente a frente");
        Assert(Align(city,new Point(160,.8),new Point(1,0),out var same) && same.First.Kind==EndRelationKind.Extension &&
            !same.Key.Equals(facing.Key),"Relação: mesmo sentido é prolongamento");
        Assert(Align(city,new Point(160,.8),new Point(-Math.Cos(Math.PI/6),Math.Sin(Math.PI/6)),out var oblique) &&
            oblique.First.Kind==EndRelationKind.Extension,"Relação: direção a 30° não é frente a frente");
        Assert(Align(city,new Point(160,.8),new Point(0,0),out var undefined) && undefined.First.Kind==EndRelationKind.Extension,
            "Relação: chegada degenerada sem direção");
        // Lado a lado só com direções paralelas.
        Assert(Align(city,new Point(100.7,-60),new Point(1,0),out var abeam) && abeam.First.Kind==EndRelationKind.Abeam &&
            abeam.First.Node==e1 && Near(abeam.Position,new Point(100,-60)),"Relação: pontas lado a lado");
        Assert(!Align(city,new Point(100.7,-60),new Point(1,1),out _),"Relação: direções incompatíveis");
        Assert(Align(city,new Point(100.7,-60),new Point(Math.Cos(.1),Math.Sin(.1)),out var tilted) &&
            tilted.First.Kind==EndRelationKind.Abeam,"Relação: tolerância angular de laboratório");
        // Mesma via, ausência de candidatos e limites espaciais.
        Assert(!Align(city,new Point(160,.8),null,out _,moving:s1),"Relação: ponta da mesma via");
        Assert(!Align(city,new Point(160,.8),new Point(-1,0),out _,anchor:e1),"Relação: ponta inicial do traçado");
        Assert(!Align(new Sketchbook(catalog),new Point(160,.8),null,out _),"Relação: rede vazia");
        Assert(!Align(city,new Point(500,500),null,out _),"Relação: sem candidatos");
        Assert(Align(city,new Point(255,.5),null,out var reach) && Near(reach.Position,new Point(255,0)) &&
            !Align(city,new Point(265,.5),null,out _),"Relação: alcance espacial");
        Assert(!Align(city,new Point(double.NaN,0),null,out _) && !Align(city,new Point(160,.8),null,out _,0) &&
            !Align(city,new Point(160,.8),null,out _,double.NaN),"Relação: entradas degeneradas");
        // Prioridade: nó e eixo existentes vencem; cruzamentos vencem linhas isoladas.
        Assert(!Align(city,new Point(100.5,.5),new Point(-1,0),out _) && city.SnapToRoad(new Point(100.5,.5),2,out _,0),
            "Relação: nó existente tem precedência");
        Assert(!Align(city,new Point(50,.5),new Point(1,0),out _) && city.SnapToRoad(new Point(50,.5),2,out _,0),
            "Relação: eixo existente tem precedência");
        Assert(Align(city,new Point(200.3,1.5),new Point(1,0),out var crossing) && crossing.Crossing && crossing.HasSecond &&
            Near(crossing.Position,new Point(200,0)),"Relação: cruzamento antes da linha isolada");
        var guides=AlignmentGuides.Lines(new Point(160,-100),new Point(1,0));
        Assert(Align(city,new Point(160.5,.8),new Point(-1,0),out var guided,guides:guides) && guided.HasGuide &&
            guided.Guide.Angle==90 && Near(guided.Position,new Point(160,0)) && guided.First.Kind==EndRelationKind.Facing,
            "Relação: cruzamento com guia angular");
        // Mudança de direção: a mesma posição muda de relação conforme a chegada.
        Assert(Align(city,new Point(160,.8),new Point(-1,0),out var back) && back.Key.Equals(facing.Key) &&
            Align(city,new Point(160,.8),new Point(1,0),out var forth) && forth.Key.Equals(same.Key),"Relação: mudança de direção");
        Assert(State(city)==state && city.Save().AsSpan().SequenceEqual(bytes),"Relação: consulta sem mutação");

        // Ponta já conectada deixa de ser referência.
        var joined=Base();
        add(joined,local,100,0,100,-100,null);
        // A ponta conectada não serve de referência; resta o eixo para trás da ponta livre oposta (180°).
        Assert(joined.Degree(joined[0].EndId)==2 && Align(joined,new Point(160,.8),new Point(-1,0),out var behind) &&
            behind.First.Node==joined[0].StartId && behind.First.Kind==EndRelationKind.Rearward &&
            !joined.AlignEnd(new EndAlignmentQuery{Cursor=new Point(160,.8),Tolerance=2,Approach=new Point(-1,0),
                ExtensionsOnly=true},out _),"Relação: ponta conectada");

        // Referências concorrentes, desempate determinístico, histerese e deduplicação.
        var rival=new Sketchbook(catalog);
        add(rival,local,0,0,100,0,null);
        add(rival,local,0,40,100,40,null);
        long low=Math.Min(rival[0].EndId,rival[1].EndId),near0=rival[0].EndId,near40=rival[1].EndId;
        Assert(Align(rival,new Point(160,20),null,out var tie,25) && tie.First.Node==low &&
            Align(rival,new Point(160,20),null,out var again,25) && again.Key.Equals(tie.Key) && Near(again.Position,tie.Position),
            "Relação: desempate determinístico");
        Assert(Align(rival,new Point(160,1),null,out var held,22) && held.First.Node==near0,"Relação: referência mais próxima");
        Assert(Align(rival,new Point(160,21),null,out var fresh,22) && fresh.First.Node==near40,"Relação: sem histerese");
        Assert(Align(rival,new Point(160,21),null,out var kept,22,previous:held.Key) && kept.First.Node==near0,
            "Relação: histerese mantém a sugestão");
        Assert(Align(rival,new Point(160,34),null,out var released,22,previous:held.Key) && released.First.Node==near40,
            "Relação: histerese limitada");
        Assert(Align(rival,new Point(100.7,80),new Point(1,0),out var merged) && merged.First.Kind==EndRelationKind.Abeam &&
            merged.First.Node==low && !merged.Crossing && Near(merged.Position,new Point(100,80)),"Relação: deduplicação");

        // Reta: aceitar a sugestão confirma só a geometria; a ponta continua livre.
        var from=new Point(300,.4);
        Assert(Align(city,new Point(160,.8),new Point(160,.8)-from,out var target),"Reta: sugestão");
        var draft=city.Propose(local,Path(from,(from+target.Position)*.5,target.Position),out var error);
        Assert(draft!=null && State(city)==state && city.Save().AsSpan().SequenceEqual(bytes),"Reta: prévia sem mutação "+error);
        Assert(State(city)==state,"Reta: cancelamento");
        Assert(city.Commit(draft) && city.Count==3 && Near(city[2].Path.End,new Point(160,0)) &&
            city.Degree(e1)==1 && city.Degree(city[2].EndId)==1 && city[2].EndId>e2,"Reta: confirmação sem conexão automática");
        var drawn=State(city);
        Assert(State(Sketchbook.Open(city.Save(),catalog))==drawn,"Reta: UWR1");
        city.Undo();
        Assert(State(city)==state,"Reta: Undo");
        city.Redo();
        Assert(State(city)==drawn,"Reta: Redo");

        // Bézier: a tangente local na ponta (End-Control) coincide com o eixo da referência.
        var curved=Base();
        var control=new Point(260,0);
        Assert(Align(curved,new Point(160,.8),new Point(160,.8)-control,out var bend) && bend.First.Kind==EndRelationKind.Facing,
            "Bézier: sugestão");
        var arc=Path(new Point(260,60),control,bend.Position);
        Assert(Math.Abs(arc.TangentAt(1).Dot(bend.First.Exit)+1)<1e-12 && curved.Propose(local,arc,out error)!=null,
            "Bézier: tangente local frente a frente "+error);
        Assert(curved.AlignHandle(new Point(260.6,30),2,new Point(260,60),null,0,null,default,out var drafted) &&
            drafted.First.Kind==EndRelationKind.TangentParallel && drafted.First.Anchor==1 &&
            Near(drafted.Position,new Point(260,30)),"Bézier: alça do traçado");

        // Ajuste de alça: tangente na ponta final paralela à ponta livre vizinha.
        var shape=new Sketchbook(catalog);
        add(shape,local,0,200,100,200,null);
        add(shape,local,150,320,150,260,null);
        var road=shape[0];
        var shapeState=State(shape);
        var shapeBytes=shape.Save();
        Assert(shape.AlignHandle(new Point(100.6,120),2,road.Path.Start,road.Path.End,road.Id,null,default,out var grip) &&
            grip.First.Kind==EndRelationKind.TangentParallel && grip.First.Anchor==2 && grip.First.Node==shape[1].EndId &&
            Near(grip.Position,new Point(100,120)),"Alça: tangente paralela");
        var reshape=shape.Reshape(road.Id,grip.Position,out error);
        Assert(reshape!=null && State(shape)==shapeState && shape.Save().AsSpan().SequenceEqual(shapeBytes),"Alça: prévia "+error);
        Assert(shape.Commit(reshape),"Alça: confirmação");
        var bent=shape.Road(road.Id);
        Assert(bent.StartId==road.StartId && bent.EndId==road.EndId &&
            Math.Abs(bent.Path.TangentAt(1).X)<1e-12 && shape.Degree(road.EndId)==1,"Alça: IDs e tangente local");
        var shaped=State(shape);
        Assert(State(Sketchbook.Open(shape.Save(),catalog))==shaped,"Alça: UWR1");
        shape.Undo();
        Assert(State(shape)==shapeState,"Alça: Undo");
        shape.Redo();
        Assert(State(shape)==shaped,"Alça: Redo");
        var axis=new Sketchbook(catalog);
        add(axis,local,0,200,100,200,null);
        add(axis,local,100,320,100,260,null);
        Assert(axis.AlignHandle(new Point(100.6,120),2,axis[0].Path.Start,axis[0].Path.End,axis[0].Id,null,default,out var onAxis) &&
            onAxis.First.Kind==EndRelationKind.TangentContinuous,"Alça: tangente no eixo da ponta");
        Assert(!axis.AlignHandle(new Point(100.6,120),2,new Point(double.NaN,0),null,0,null,default,out _),"Alça: entrada degenerada");

        // Movimentação de ponta: chegada local da via, referência de outra via, sem fusão.
        var moving=Base();
        var moveState=State(moving);
        var moveBytes=moving.Save();
        var cursor=new Point(199.4,20);
        Assert(moving.ArrivalAt(e1,cursor,out var arrival) && Near(arrival,cursor),"Movimento: chegada da reta");
        Assert(Align(moving,cursor,arrival,out var slide,moving:e1) && slide.First.Node==e2 &&
            slide.First.Kind==EndRelationKind.Extension && Near(slide.Position,new Point(200,20)),"Movimento: sugestão");
        var move=moving.Move(e1,slide.Position,out error,out _);
        Assert(move!=null && State(moving)==moveState && moving.Save().AsSpan().SequenceEqual(moveBytes),"Movimento: prévia "+error);
        Assert(moving.Commit(move) && Near(moving[0].Path.End,new Point(200,20)) && moving[0].EndId==e1 &&
            moving.Degree(e1)==1 && moving.Degree(e2)==1,"Movimento: confirmação sem conexão");
        var moved=State(moving);
        Assert(State(Sketchbook.Open(moving.Save(),catalog))==moved,"Movimento: UWR1");
        moving.Undo();
        Assert(State(moving)==moveState,"Movimento: Undo");
        moving.Redo();
        Assert(State(moving)==moved,"Movimento: Redo");
        Assert(!moving.ArrivalAt(999,cursor,out _) && !joined.ArrivalAt(joined[0].EndId,cursor,out _),"Movimento: chegada indefinida");
        // Tangente local de uma curva arrastada: o controle é preservado.
        var bow=new Sketchbook(catalog);
        add(bow,local,0,400,100,400,new Point(50,450));
        var tip=new Point(110,380);
        Assert(bow.ArrivalAt(bow[0].EndId,tip,out var bowArrival),"Movimento: chegada da curva");
        var bowMove=bow.Move(bow[0].EndId,tip,out error,out _);
        Assert(bowMove!=null && (bowMove.After[0].Path.TangentAt(1)-bowArrival*(1/bowArrival.Length)).Length<1e-12,
            "Movimento: tangente local da curva "+error);
        Console.WriteLine("Alinhamento relacional: frente a frente, lado a lado, prolongamento, alça Bézier, prioridade, histerese, sem conexão automática, UWR1, Undo/Redo.");
    }

    // Etapa C.1: projeções de pontas livres, canto a 90°, alinhamento múltiplo e fechamento ortogonal.
    static void Cornering(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        const string local="local-mao-dupla";
        bool Near(Point a,Point b,double e=1e-9)=>(a-b).Length<e;
        double Cross(Point a,Point b)=>a.X*b.Z-a.Z*b.X;
        bool OnLine(Point p,Point origin,Point direction)=>Math.Abs(Cross(p-origin,direction))<1e-9;
        Point Turn(Point p,double degrees)
        {
            double r=degrees*Math.PI/180;
            return new Point(p.X*Math.Cos(r)-p.Z*Math.Sin(r),p.X*Math.Sin(r)+p.Z*Math.Cos(r));
        }
        Alignment Path(Point a,Point h,Point b)
        {
            Assert(Alignment.TryCreate(a,h,b,12,out var axis,out var error),error);
            return axis;
        }
        void Road(Sketchbook book,Point a,Point b,Point? h=null)=>add(book,local,a.X,a.Z,b.X,b.Z,h);
        bool Project(Sketchbook book,Point cursor,Point? approach,out EndAlignment hit,double tolerance=2,
            IReadOnlyList<AlignmentGuide> guides=null,EndAlignmentKey previous=default,long anchor=0,long moving=0)
            =>book.AlignEnd(new EndAlignmentQuery{Cursor=cursor,Tolerance=tolerance,Approach=approach,AnchorNode=anchor,
                MovingNode=moving,Guides=guides,Previous=previous},out hit);
        // O mesmo encadeamento do cliente: linhas de construção da âncora e chegada da âncora até o cursor.
        bool Corner(Sketchbook book,Point anchor,Point? incoming,Point cursor,out EndAlignment hit,
            EndAlignmentKey previous=default,long anchorNode=0)
        {
            var lines=AlignmentGuides.Construction(AlignmentGuides.Nearby(book,cursor,120,3),anchor,incoming);
            return Project(book,cursor,cursor-anchor,out hit,2,lines,previous,anchorNode);
        }

        // Projeções: perpendicular (90°/270°) e longitudinal (0°/180°) relativas à tangente local.
        var single=new Sketchbook(catalog);
        Road(single,new Point(0,0),new Point(100,0));
        long tail=single[0].EndId;
        var singleState=State(single);
        Assert(Project(single,new Point(100.5,50),new Point(0,1),out var perpendicular) &&
            perpendicular.First.Kind==EndRelationKind.Perpendicular && perpendicular.First.Node==tail && !perpendicular.Crossing &&
            Near(perpendicular.Position,new Point(100,50)) &&
            Math.Abs(perpendicular.First.Direction.Dot(single[0].Path.TangentAt(1)))<1e-12,"Projeção: perpendicular");
        Assert(Project(single,new Point(100.5,-50),new Point(0,-1),out var opposite) && Near(opposite.Position,new Point(100,-50)) &&
            opposite.Key.Equals(perpendicular.Key),"Projeção: perpendicular nos dois lados");
        Assert(!Project(single,new Point(100.5,50),new Point(1,1),out _) && !Project(single,new Point(100.5,50),null,out _) &&
            !Project(single,new Point(100.5,50),new Point(double.NaN,1),out _),"Projeção: chegada incompatível ou indefinida só cruza");
        Assert(Project(single,new Point(100.5,159),new Point(0,1),out _) && !Project(single,new Point(100.5,170),new Point(0,1),out _),
            "Projeção: distância máxima");
        Assert(!Project(single,new Point(100.5,50),new Point(0,1),out _,double.PositiveInfinity) &&
            !Project(single,new Point(double.NaN,50),new Point(0,1),out _),"Projeção: casos degenerados");
        Assert(State(single)==singleState,"Projeção: consulta sem mutação");

        var hooked=new Sketchbook(catalog);
        Road(hooked,new Point(0,0),new Point(100,0));
        Road(hooked,new Point(0,0),new Point(0,-80));
        Assert(Project(hooked,new Point(-30,.5),new Point(-1,0),out var rear) && rear.First.Kind==EndRelationKind.Rearward &&
            rear.First.Node==hooked[0].EndId && Near(rear.Position,new Point(-30,0)),"Projeção: eixo longitudinal para trás");
        Assert(!Project(hooked,new Point(50,.5),new Point(-1,0),out _) && hooked.SnapToRoad(new Point(50,.5),2,out _,0) &&
            !hooked.SnapToExtension(new Point(-30,.5),2,out _),"Projeção: para trás não cobre a própria via nem os prolongamentos");

        var reversed=new Sketchbook(catalog);
        Road(reversed,new Point(100,0),new Point(0,0));
        Assert(Project(reversed,new Point(100.5,50),new Point(0,1),out var flipped) && Near(flipped.Position,perpendicular.Position) &&
            flipped.First.Node==reversed[0].StartId,"Projeção: sentido de traçado invertido");

        var turned=new Sketchbook(catalog);
        var pivotOrigin=new Point(300,200);
        Road(turned,pivotOrigin,pivotOrigin+Turn(new Point(100,0),30));
        var turnedTip=turned[0].Path.End+Turn(new Point(0,50),30);
        Assert(Project(turned,turnedTip+Turn(new Point(.5,0),30),Turn(new Point(0,1),30),out var rotated) &&
            Near(rotated.Position,turnedTip) && rotated.First.Kind==EndRelationKind.Perpendicular,"Projeção: via rotacionada");

        var arcBook=new Sketchbook(catalog);
        Road(arcBook,new Point(0,300),new Point(100,300),new Point(50,340));
        var bow=arcBook[0].Path;
        var endNormal=bow.TangentAt(1).Left;
        Assert(Project(arcBook,bow.End+endNormal*40+bow.TangentAt(1)*.5,endNormal,out var bend) &&
            Math.Abs(bend.First.Direction.Dot(bow.TangentAt(1)))<1e-12 && OnLine(bend.Position,bow.End,endNormal) &&
            bend.First.Node==arcBook[0].EndId,"Projeção: tangente Bézier na ponta final");
        var startNormal=bow.TangentAt(0).Left;
        Assert(Project(arcBook,bow.Start+startNormal*40-bow.TangentAt(0)*.5,startNormal,out var bendStart) &&
            Math.Abs(bendStart.First.Direction.Dot(bow.TangentAt(0)))<1e-12 && OnLine(bendStart.Position,bow.Start,startNormal) &&
            bendStart.First.Node==arcBook[0].StartId,"Projeção: tangente Bézier na ponta inicial");

        var chain=new Sketchbook(catalog);
        Road(chain,new Point(0,0),new Point(100,0));
        Road(chain,new Point(100,0),new Point(100,60));
        Assert(Project(chain,new Point(100.5,-50),new Point(0,-1),out var hinge) && hinge.First.Node!=chain[0].EndId &&
            hinge.First.Node==chain[1].EndId && hinge.First.Kind==EndRelationKind.Rearward,"Projeção: ponta conectada não projeta");

        // Canto a 90° no cenário em U: a interseção deslizante do pé da referência não marca o canto.
        var u=new Sketchbook(catalog);
        Road(u,new Point(0,0),new Point(100,0));
        Road(u,new Point(100,0),new Point(100,60));
        long uA=u[0].StartId,uC=u[1].EndId;
        var uAnchor=new Point(100,60);
        var uCursor=new Point(.6,60.5);
        var sliding=AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(AlignmentGuides.Nearby(u,uCursor,120,3)),uCursor,2);
        Assert(sliding.Count>0 && sliding[0].Sliding && !Near(sliding[0].Position,new Point(0,60),1e-3),
            "Canto: interseção anterior desliza com o cursor");
        Assert(Corner(u,uAnchor,new Point(0,1),uCursor,out var uHit,anchorNode:uC) && uHit.Square && uHit.HasGuide &&
            uHit.First.Node==uA && Near(uHit.Position,new Point(0,60)) && Near(uHit.Guide.Origin,uAnchor) &&
            EndAlignment.Precedes(uHit,sliding[0],uCursor,default) && !EndAlignment.Precedes(perpendicular,sliding[0],uCursor,default),
            "Canto: cenário em U");
        var fixedLines=AlignmentGuides.Lines(new Point(.6,0),new Point(1,0));
        fixedLines.AddRange(AlignmentGuides.Lines(new Point(-50,60.5),new Point(1,0)));
        var fixedHit=AlignmentGuides.Intersections(fixedLines,uCursor,2);
        Assert(fixedHit.Count>0 && !fixedHit[0].Sliding && Near(fixedHit[0].Position,uCursor) &&
            !EndAlignment.Precedes(uHit,fixedHit[0],uCursor,default) && EndAlignment.Precedes(uHit,fixedHit[0],uCursor,uHit.Key),
            "Canto: interseção fixa mais próxima e estabilidade");
        var vertical=AlignmentGuides.Lines(uAnchor,new Point(0,1)).Where(g=>g.Angle==0).ToList();
        Assert(Project(u,uCursor,uCursor-uAnchor,out var parallelOnly,guides:vertical,anchor:uC) && !parallelOnly.Crossing &&
            Near(parallelOnly.Position,new Point(0,60.5)),"Canto: paralelas sem interseção");
        var coincident=AlignmentGuides.Lines(new Point(0,30),new Point(0,1)).Where(g=>g.Angle==0).ToList();
        Assert(Project(u,uCursor,uCursor-uAnchor,out var overlap,guides:coincident,anchor:uC) && !overlap.Crossing &&
            Near(overlap.Position,new Point(0,60.5)),"Canto: linhas coincidentes");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(5.6,64.5),out var wide,anchorNode:uC) || !wide.Crossing,
            "Canto: fora da tolerância");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(40,60.5),out _,anchorNode:uC),"Canto: desenho livre sem encaixe");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(.5,.5),out _,anchorNode:uC) &&
            !Corner(u,uAnchor,new Point(0,1),new Point(50,.5),out _,anchorNode:uC),"Canto: nó e eixo existentes têm precedência");
        var loop=new Sketchbook(catalog);
        Road(loop,new Point(0,0),new Point(100,0));
        Road(loop,new Point(100,0),new Point(100,60));
        Road(loop,new Point(100,60),new Point(0,60));
        Road(loop,new Point(0,60),new Point(0,0));
        Assert(!Project(loop,new Point(-30,30.5),new Point(-1,0),out _) && !Project(loop,new Point(50,90),new Point(0,1),out _),
            "Canto: sem referência compatível");

        // Referências concorrentes: o canto da ponta A e o cruzamento do prolongamento de outra ponta.
        var rival=new Sketchbook(catalog);
        Road(rival,new Point(0,0),new Point(100,0));
        Road(rival,new Point(100,0),new Point(100,60));
        Road(rival,new Point(1.5,-100),new Point(1.5,-40));
        long rivalA=rival[0].StartId,rivalC=rival[1].EndId,rivalE=rival[2].EndId;
        var up=new Point(0,1);
        Assert(Corner(rival,uAnchor,up,new Point(.6,60.5),out var nearA,anchorNode:rivalC) && nearA.First.Node==rivalA &&
            Near(nearA.Position,new Point(0,60)),"Múltiplo: referência mais próxima");
        Assert(Corner(rival,uAnchor,up,new Point(1,60.5),out var nearE,anchorNode:rivalC) && nearE.First.Node==rivalE &&
            nearE.First.Kind==EndRelationKind.Extension && nearE.Square && Near(nearE.Position,new Point(1.5,60)),
            "Múltiplo: cruzamento concorrente com prolongamento");
        Assert(Corner(rival,uAnchor,up,new Point(1,60.5),out var keptA,nearA.Key,rivalC) && keptA.Key.Equals(nearA.Key),
            "Múltiplo: histerese");
        Assert(Corner(rival,uAnchor,up,new Point(2.4,60.3),out var freed,nearA.Key,rivalC) && freed.First.Node==rivalE,
            "Múltiplo: histerese limitada");
        Assert(Corner(rival,uAnchor,up,new Point(.75,60),out var tie1,anchorNode:rivalC) &&
            Corner(rival,uAnchor,up,new Point(.75,60),out var tie2,anchorNode:rivalC) && tie1.Key.Equals(tie2.Key) &&
            Near(tie1.Position,tie2.Position),"Múltiplo: desempate determinístico");

        // Fechamento ortogonal: canto, confirmação sem conexão, fechamento no nó A, UWR1, Undo/Redo.
        void Close(string name,Point origin,double degrees,bool mirror,double width,double height)
        {
            var book=new Sketchbook(catalog);
            Point P(double x,double z)=>origin+Turn(new Point(x,mirror?-z:z),degrees);
            var a=P(0,0);var b=P(width,0);var c=P(width,height);var d=P(0,height);
            Road(book,a,b);
            Road(book,b,c);
            long nodeA=book[0].StartId,nodeB=book[0].EndId,nodeC=book[1].EndId;
            var incoming=(c-b)*(1/(c-b).Length);
            var before=State(book);
            var bytes=book.Save();
            var cursor=P(.6,height+.5);
            Assert(Corner(book,c,incoming,cursor,out var hit,anchorNode:nodeC) && hit.Square && hit.HasGuide &&
                hit.First.Node==nodeA && hit.First.Kind==EndRelationKind.Abeam && Near(hit.Position,d) && Near(hit.Guide.Origin,c),
                name+": canto a 90°");
            var crossings=AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(AlignmentGuides.Nearby(book,cursor,120,3)),cursor,2);
            Assert(crossings.All(x=>EndAlignment.Precedes(hit,x,cursor,default)),name+": canto vence interseção deslizante");
            var draft=book.Propose(local,Path(c,(c+hit.Position)*.5,hit.Position),out var error);
            Assert(draft!=null && State(book)==before && book.Save().AsSpan().SequenceEqual(bytes),name+": prévia sem mutação "+error);
            Assert(book.Commit(draft) && book.Degree(nodeA)==1 && book.Degree(nodeC)==2,name+": confirmação sem conexão automática");
            long nodeD=book[2].EndId;
            Assert(nodeD>Math.Max(nodeA,Math.Max(nodeB,nodeC)),name+": ID novo");
            var closing=book.Propose(local,Path(hit.Position,(hit.Position+a)*.5,a),out error);
            Assert(closing!=null && book.Commit(closing),name+": fechamento "+error);
            Assert(book.Count==4 && new[]{nodeA,nodeB,nodeC,nodeD}.All(n=>book.Degree(n)==2),name+": quadra fechada");
            Assert(Math.Abs(book[2].Path.TangentAt(1).Dot(book[3].Path.TangentAt(0)))<1e-9 &&
                Math.Abs(book[3].Path.TangentAt(1).Dot(book[0].Path.TangentAt(0)))<1e-9,name+": cantos ortogonais");
            var closed=State(book);
            Assert(State(Sketchbook.Open(book.Save(),catalog))==closed,name+": UWR1");
            book.Undo();book.Undo();
            Assert(State(book)==before,name+": Undo");
            book.Redo();book.Redo();
            Assert(State(book)==closed,name+": Redo");
        }
        Close("Retângulo",new Point(0,0),0,false,100,60);
        Close("Quadrado",new Point(0,0),0,false,80,80);
        Close("U invertido",new Point(0,0),0,true,100,60);
        Close("Cadeia rotacionada",new Point(500,300),30,false,120,45);
        Close("Cadeia oblíqua",new Point(-400,250),-37,true,70,140);

        // Cadeia sem ângulo reto em B: o canto usa a guia paralela à via de baixo, a partir de C.
        var slant=new Sketchbook(catalog);
        Road(slant,new Point(0,0),new Point(100,0));
        Road(slant,new Point(100,0),new Point(130,60));
        var slantC=new Point(130,60);
        Assert(Corner(slant,slantC,(slantC-new Point(100,0))*(1/(slantC-new Point(100,0)).Length),new Point(.6,60.5),
            out var slantHit,anchorNode:slant[1].EndId) && slantHit.Square && Near(slantHit.Position,new Point(0,60)) &&
            slantHit.First.Node==slant[0].StartId,"Canto: cadeia sem ângulo reto");

        // Fechamento com uma Bézier: a tangente efetiva na ponta final (End-Control) cruza a perpendicular.
        var bez=new Sketchbook(catalog);
        Road(bez,new Point(0,0),new Point(100,0));
        Road(bez,new Point(100,0),new Point(100,80));
        var knot=new Point(40,60);
        var bezCursor=new Point(.6,60.4);
        var bezLines=AlignmentGuides.Construction(AlignmentGuides.Nearby(bez,bezCursor,120,3),knot,up);
        Assert(Project(bez,bezCursor,bezCursor-knot,out var bezHit,guides:bezLines,anchor:bez[1].EndId) && bezHit.Square &&
            Near(bezHit.Position,new Point(0,60)),"Bézier: canto com a tangente local da ponta final");
        var closingArc=Path(new Point(100,80),knot,bezHit.Position);
        Assert(Math.Abs(closingArc.TangentAt(1).Dot(new Point(-1,0))-1)<1e-12 && Near(closingArc.End,new Point(0,60)),
            "Bézier: tangente efetiva no canto");
        var bezState=State(bez);
        var bezDraft=bez.Propose(local,closingArc,out var bezError);
        Assert(bezDraft!=null && State(bez)==bezState && bez.Commit(bezDraft) && bez.Degree(bez[0].StartId)==1,
            "Bézier: fechamento com curva "+bezError);

        // Alça: a tangente na ponta final paralela à referência cruza uma guia a 45° da ponta inicial.
        var shape=new Sketchbook(catalog);
        Road(shape,new Point(0,200),new Point(100,200));
        Road(shape,new Point(150,320),new Point(150,260));
        var shapePath=shape[0].Path;
        var shapeState=State(shape);
        Assert(shape.AlignHandle(new Point(100.4,299.7),2,shapePath.Start,shapePath.End,shape[0].Id,
            AlignmentGuides.Lines(shapePath.Start,new Point(1,0)),default,out var grip) && grip.HasGuide && grip.First.Anchor==2 &&
            Near(grip.Position,new Point(100,300)),"Alça: cruzamento com guia");
        var reshape=shape.Reshape(shape[0].Id,grip.Position,out var shapeError);
        Assert(reshape!=null && State(shape)==shapeState && shape.Commit(reshape) &&
            Math.Abs(shape[0].Path.TangentAt(1).X)<1e-12,"Alça: prévia e tangente local "+shapeError);

        // Arraste: a linha de construção parte da ponta fixa da via (pivô) com a chegada da via vizinha.
        var drag=new Sketchbook(catalog);
        Road(drag,new Point(0,0),new Point(100,0));
        Road(drag,new Point(100,0),new Point(100,60));
        Road(drag,new Point(100,60),new Point(3,62));
        long loose=drag[2].EndId,dragA=drag[0].StartId;
        Assert(drag.Pivot(loose,out var pivot,out var pivotArrival) && Near(pivot,uAnchor) && pivotArrival.HasValue &&
            Near(pivotArrival.Value,up,1e-12) && !drag.Pivot(drag[0].EndId,out _,out _) &&
            arcBook.Pivot(arcBook[0].EndId,out var arcPivot,out var arcArrival) && Near(arcPivot,bow.Control) && !arcArrival.HasValue,
            "Arraste: ponta fixa e chegada vizinha");
        var dragCursor=new Point(.5,60.4);
        var dragRefs=AlignmentGuides.Nearby(drag,dragCursor,120,3);
        var dragLines=AlignmentGuides.Construction(dragRefs,new Point(3,62),null);
        dragLines.AddRange(AlignmentGuides.Construction(dragRefs,pivot,pivotArrival));
        Assert(drag.ArrivalAt(loose,dragCursor,out var dragApproach),"Arraste: chegada");
        Assert(Project(drag,dragCursor,dragApproach,out var dragHit,guides:dragLines,moving:loose) && dragHit.Square &&
            dragHit.First.Node==dragA && Near(dragHit.Position,new Point(0,60)) && Near(dragHit.Guide.Origin,pivot),
            "Arraste: canto a 90°");
        var dragState=State(drag);
        var dragMove=drag.Move(loose,dragHit.Position,out var dragError,out _);
        Assert(dragMove!=null && State(drag)==dragState,"Arraste: prévia sem mutação "+dragError);
        Assert(drag.Commit(dragMove) && drag[2].EndId==loose && Near(drag[2].Path.End,new Point(0,60)) && drag.Degree(dragA)==1 &&
            Math.Abs(drag[2].Path.TangentAt(1).Dot(drag[1].Path.TangentAt(1)))<1e-9,"Arraste: confirmação, ID e ortogonalidade");
        var dragged=State(drag);
        Assert(State(Sketchbook.Open(drag.Save(),catalog))==dragged,"Arraste: UWR1");
        drag.Undo();
        Assert(State(drag)==dragState,"Arraste: Undo");
        drag.Redo();
        Assert(State(drag)==dragged,"Arraste: Redo");
        Console.WriteLine("Inteligência geométrica: projeções 0°/90°/180°/270°, canto a 90°, referências concorrentes, histerese, "+
            "quadras (retângulo, quadrado, U invertido, rotacionada, oblíqua, Bézier), alça, arraste, UWR1, Undo/Redo.");
    }

    static void Guiding(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var directions=AlignmentGuides.Lines(new Point(0,0),new Point(1,0));
        Assert(directions.Count==4 && directions[1].Angle==0 &&
            (directions[1].Direction-new Point(1,0)).Length<1e-8 &&
            Math.Abs(directions[2].Direction.X-Math.Sqrt(.5))<1e-8 &&
            Math.Abs(directions[3].Direction.Z-1)<1e-8,"Direções base de 45° e 90°");

        var nearby=new Sketchbook(catalog);
        for(int i=0;i<4;i++)add(nearby,"local-mao-dupla",-100,40*i,100,40*i,null);
        var references=AlignmentGuides.Nearby(nearby,new Point(0,5),120,3);
        Assert(references.Count==3 && Math.Abs(references[0].Distance-5)<1e-8 &&
            Math.Abs(references[1].Distance-35)<1e-8 && Math.Abs(references[2].Distance-75)<1e-8,
            "Referências locais limitadas e ordenadas por distância");
        var far=new Sketchbook(catalog);
        add(far,"local-mao-dupla",-100,140,100,140,null);
        Assert(AlignmentGuides.Nearby(far,new Point(0,0),120,3).Count==0,
            "Referências fora do raio local ficam ocultas");

        var crossing=new Sketchbook(catalog);
        add(crossing,"local-mao-dupla",-100,0,100,0,null);
        add(crossing,"local-mao-dupla",0,-100,0,100,null);
        references=AlignmentGuides.Nearby(crossing,new Point(5,5),120,3);
        Assert(references.Count==2,"Segmentos colineares compartilham uma referência");
        var guides=AlignmentGuides.ReferenceLines(references);
        var intersections=AlignmentGuides.Intersections(guides,new Point(5,5),10);
        Assert(intersections.Any(x=>(x.Position-new Point(0,0)).Length<1e-8),
            "Interseção das guias locais");
        Assert(AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(references.GetRange(0,1)),
            new Point(5,5),10).Count==0,"Uma referência não cria interseção global");
        Console.WriteLine("Alinhamento global: três referências próximas, deduplicação de eixos e interseções de guias.");
    }

    static void Diagnostics(Dictionary<string,Band[]> catalog)
    {
        const string local="local-mao-dupla";
        Alignment Make(string id,Point a,Point c,Point b,VerticalProfile grade=default)
        {
            Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(x=>x.width),grade,out var path,out var error),error);
            return path;
        }
        void Put(Sketchbook book,string id,Point a,Point c,Point b)
            =>Assert(book.Commit(book.Propose(id,Make(id,a,c,b),out var error)),id+" "+error);
        void Rejected(Sketchbook book,string id,Alignment path,SpatialDiagnosticKind kind,string name)
        {
            var before=book.Save();
            var change=book.Propose(id,path,out var error,out var diagnostic);
            Assert(change==null && diagnostic.HasValue && diagnostic.Value.Kind==kind &&
                diagnostic.Value.Location.Finite && before.SequenceEqual(book.Save()),name+"; "+error);
        }

        var overlap=new Sketchbook(catalog);
        Put(overlap,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var close=Make(local,new Point(-100,1),new Point(0,1),new Point(100,1));
        Rejected(overlap,local,close,SpatialDiagnosticKind.FootprintOverlap,"Sobreposição localizada");

        var grade=new Sketchbook(catalog);
        Put(grade,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var elevated=Make(local,new Point(0,-100),new Point(0,0),new Point(0,100),
            new VerticalProfile(2,2,0,0));
        Rejected(grade,local,elevated,SpatialDiagnosticKind.GradeConflict,"Conflito de nível localizado");

        var transition=new Sketchbook(catalog);
        Put(transition,"avenida-canteiro",new Point(-100,0),new Point(-50,0),new Point(0,0));
        const string single="one-way-collector";
        var continuation=Make(single,new Point(0,0),new Point(50,0),new Point(100,0));
        Rejected(transition,single,continuation,SpatialDiagnosticKind.ProfileDiscontinuity,"Sentidos incompatíveis");
        Rejected(transition,local,Make(local,new Point(0,0),new Point(3,0),new Point(6,0)),
            SpatialDiagnosticKind.JunctionSpacing,"Transição sem espaço");
        Put(transition,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Rejected(transition,"alley",Make("alley",new Point(2,10),new Point(17,10),new Point(32,10)),
            SpatialDiagnosticKind.FootprintOverlap,"Invasão da transição");

        var spacing=new Sketchbook(catalog);
        Put(spacing,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var shortBranch=Make(local,new Point(0,0),new Point(0,.5),new Point(0,1));
        Rejected(spacing,local,shortBranch,SpatialDiagnosticKind.JunctionSpacing,
            "Espaçamento insuficiente localizado");

        var minimum=new Sketchbook(catalog);
        Put(minimum,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        Put(minimum,local,new Point(0,0),new Point(0,8.5),new Point(0,17));
        Put(minimum,local,new Point(-100,17),new Point(0,17),new Point(100,17));
        Assert(minimum.Count>=3,"Junctions at 17 m accepted");

        var crossing=new Sketchbook(catalog);
        Put(crossing,local,new Point(-100,0),new Point(-25,0),new Point(50,0));
        Put(crossing,local,new Point(100,-100),new Point(100,0),new Point(100,100));
        var before=crossing.Save();
        var moved=crossing.Move(crossing[1].StartId,new Point(0,-100),out var moveError,out var moveDiagnostic);
        Assert(moved==null && moveDiagnostic.HasValue &&
            moveDiagnostic.Value.Kind==SpatialDiagnosticKind.UnintendedCrossing &&
            Math.Abs(moveDiagnostic.Value.Location.Z)<1e-6 && before.SequenceEqual(crossing.Save()),
            "Movimento mostra cruzamento não intencional sem mutação; mudança="+(moved!=null)+
            ", diagnóstico="+(moveDiagnostic.HasValue?moveDiagnostic.Value.Kind.ToString():"nenhum")+
            ", erro="+moveError);
        Console.WriteLine("Diagnósticos espaciais: sobreposição, nível, perfil, espaçamento e cruzamento localizados; sem mutação.");
    }

    // Edição da curva: mesma via, mesmas pontas, prévia isolada, recusa sem mutação,
    // histórico por operação e persistência no UWR1 sem mudança de formato.
    static void Reshaping(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"local-mao-dupla",0,0,200,0,null);
        add(city,"local-mao-dupla",200,0,200,100,null);
        add(city,"local-mao-dupla",60,-40,140,-40,null);
        var road=city[0];
        var saved=city.Save();
        var change=city.Reshape(road.Id,new Point(100,30),out var error);
        Assert(change!=null && city.Save().AsSpan().SequenceEqual(saved),"Prévia de curva isolada: "+error);
        Assert(city.Commit(change),"Aplicar curva");
        var shaped=city.Road(road.Id);
        Assert(shaped.StartId==road.StartId && shaped.EndId==road.EndId && city.Degree(road.EndId)==2 &&
            shaped.Path.Start.X==0 && shaped.Path.End.X==200 && Math.Abs(shaped.Path.Control.Z-30)<1e-12,"Curva preserva pontas e IDs");
        var curved=city.Save();
        var reopened=Sketchbook.Open(curved,catalog);
        Assert(Math.Abs(reopened.Road(road.Id).Path.Control.Z-30)<1e-12 && reopened.Save().AsSpan().SequenceEqual(curved),"Curva no UWR1");
        Assert(city.Reshape(road.Id,new Point(100,-90),out error)==null && error=="A curva criaria outro cruzamento" &&
            city.Save().AsSpan().SequenceEqual(curved),"Curva recusada sem mutação");
        var straight=city.Straighten(road.Id,out error);
        Assert(straight!=null && city.Commit(straight) && JunctionLayout.Straight(city.Road(road.Id).Path),"Retificar: "+error);
        // Desfazer não devolve IDs ao contador: compara-se a rede, não o cabeçalho.
        string Roads(Sketchbook book)=>string.Join("|",Enumerable.Range(0,book.Count).Select(i=>book[i]).Select(r=>
            $"{r.Id}:{r.ProfileId}:{r.Path.Start.X},{r.Path.Start.Z}:{r.Path.Control.X},{r.Path.Control.Z}:{r.Path.End.X},{r.Path.End.Z}:{string.Join(",",r.NodeIds)}"));
        city.Undo();
        Assert(Roads(city)==Roads(Sketchbook.Open(curved,catalog)),"Desfazer retificação");
        city.Undo();
        Assert(Roads(city)==Roads(Sketchbook.Open(saved,catalog)),"Desfazer curva");
        city.Redo();city.Redo();
        Assert(JunctionLayout.Straight(city.Road(road.Id).Path),"Refazer");
        Console.WriteLine("Edição de curva: prévia isolada, pontas e IDs preservados, UWR1, recusa, desfazer e refazer.");
    }

    // Seleção contextual: nó > junção > seção da via, sobre o estado canônico.
    static void Picking(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"avenida-canteiro",-100,0,100,0,null);
        add(city,"local-mao-dupla",0,0,0,-250,null);
        var node=city.Pick(new Point(.2,-.1),.5);
        Assert(node.Kind==PickKind.Node && node.Arms==3,"Seleção do nó em T");
        long localId=-1;
        for(int i=0;i<city.Count;i++)if(city[i].ProfileId=="local-mao-dupla")localId=city[i].Id;
        var local3=city.Road(localId);
        Assert(city.Pick(local3.Position(1),.5).Kind==PickKind.Road,"Passagem interna não é selecionável como nó");
        var lane=city.Pick(new Point(1.5,-200),.5);
        Assert(lane.Kind==PickKind.Road && lane.RoadId==localId && lane.Span==2 && lane.BandKind=="TravelLane" &&
            Math.Abs(lane.Station-200)<1e-6 && Math.Abs(lane.Offset-1.5)<1e-6,"Seleção de faixa e segmento");
        Assert(city.Pick(new Point(-5,-200),.5).BandKind=="Sidewalk","Calçada da via local");
        Assert(city.Pick(new Point(60,1),.5).BandKind=="Median","Canteiro central");
        Assert(city.Pick(new Point(60,-9),.5).BandKind=="BikeLane","Ciclovia");
        Assert(city.Pick(new Point(60,-12),.5).BandKind=="Sidewalk","Calçada da avenida");
        Assert(city.Pick(new Point(60,40),.5).IsEmpty,"Fora da rede");
        var patch=city.Layout.Groups.Single(g=>g.Count==3)[0].Patch;
        var corner=patch.Corners[0];
        int mid=corner.Curb.Length/2;
        var sidewalk=city.Pick((corner.Curb[mid]+corner.Back[mid])*.5,.5);
        Assert(sidewalk.Kind==PickKind.Junction && sidewalk.BandKind=="Sidewalk" && sidewalk.Arms==3,"Calçada da esquina");
        var common=city.Pick(new Point(1.5,-2.5),.5);
        Assert(common.Kind==PickKind.Junction && common.BandKind=="TravelLane","Leito da junção");
        long revision=city.Revision;
        city.Undo();
        var after=city.Pick(new Point(1.5,-2.5),.5);
        Assert(after.Kind==PickKind.Road && after.Revision!=revision,"Seleção após desfazer");
        city.Redo();
        Assert(city.Pick(new Point(1.5,-2.5),.5).SameTarget(common),"Seleção após refazer");
        Console.WriteLine("Seleção contextual: nó, junção, esquina, faixa, segmento, desfazer e refazer.");
    }
}
