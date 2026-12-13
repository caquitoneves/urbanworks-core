using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Relação proposta entre a ponta em edição e uma ponta livre de referência.
    public enum EndRelationKind
    {
        // Sobre o prolongamento do eixo da referência.
        Extension=0,
        // Sobre o prolongamento, chegando em sentido oposto: as duas pontas ficam frente a frente.
        Facing=1,
        // Na perpendicular da referência, com direções paralelas: as pontas terminam lado a lado.
        Abeam=2,
        // Tangente da curva na ponta paralela ao eixo da referência.
        TangentParallel=3,
        // Tangente da curva na ponta sobre o próprio eixo da referência.
        TangentContinuous=4,
        // Eixo perpendicular (90°/270°) projetado da ponta, sem exigir direções paralelas.
        Perpendicular=5,
        // Eixo longitudinal para trás (180°), além da extensão da própria via.
        Rearward=6
    }

    // Linha de referência derivada de uma ponta livre. Anchor: 0 = a própria ponta de referência;
    // 1 e 2 = início e fim da curva editada, quando a linha passa pela ponta editada.
    public readonly struct EndReference
    {
        public readonly long Node;
        public readonly Point Origin, Exit, LineOrigin, Direction;
        public readonly EndRelationKind Kind;
        public readonly int Anchor;
        internal readonly double Min, Max;
        // Linha que só participa de cruzamentos: direção da construção incompatível com ela isolada.
        public readonly bool CrossOnly;
        public bool Ray=>Kind==EndRelationKind.Extension || Kind==EndRelationKind.Facing || Kind==EndRelationKind.Rearward;

        internal EndReference(long node,Point origin,Point exit,Point lineOrigin,Point direction,
            EndRelationKind kind,int anchor,double min,double max,bool crossOnly=false)
        {
            Node=node;Origin=origin;Exit=exit;LineOrigin=lineOrigin;Direction=direction;
            Kind=kind;Anchor=anchor;Min=min;Max=max;CrossOnly=crossOnly;
        }
    }

    // Identidade estável de uma sugestão, usada para histerese entre quadros.
    public readonly struct EndAlignmentKey : IEquatable<EndAlignmentKey>
    {
        public readonly long FirstNode, SecondNode, GuideRoad;
        public readonly int First, Second, Guide;

        internal EndAlignmentKey(long firstNode,int first,long secondNode,int second,long guideRoad,int guide)
        {FirstNode=firstNode;First=first;SecondNode=secondNode;Second=second;GuideRoad=guideRoad;Guide=guide;}

        public bool IsEmpty=>FirstNode==0;
        public bool Equals(EndAlignmentKey o)=>FirstNode==o.FirstNode && First==o.First &&
            SecondNode==o.SecondNode && Second==o.Second && GuideRoad==o.GuideRoad && Guide==o.Guide;
        public override bool Equals(object obj)=>obj is EndAlignmentKey k && Equals(k);
        public override int GetHashCode()=>
            (((FirstNode.GetHashCode()*31+First)*31+SecondNode.GetHashCode())*31+Second)*31+Guide;
    }

    public readonly struct EndAlignment
    {
        public readonly Point Position;
        public readonly EndReference First, Second;
        public readonly bool HasSecond, HasGuide;
        public readonly AlignmentGuide Guide;
        public readonly double Offset;
        public readonly EndAlignmentKey Key;
        // Cruzamento entre linhas perpendiculares: canto a 90°.
        public readonly bool Square;
        public bool Crossing=>HasSecond || HasGuide;

        internal EndAlignment(Point position,EndReference first,EndReference second,bool hasSecond,
            AlignmentGuide guide,bool hasGuide,double offset)
        {
            Position=position;First=first;Second=second;HasSecond=hasSecond;Guide=guide;HasGuide=hasGuide;Offset=offset;
            Square=(hasSecond || hasGuide) &&
                Math.Abs(first.Direction.Dot(hasSecond?second.Direction:guide.Direction))<1e-9;
            Key=new EndAlignmentKey(first.Node,Code(first),hasSecond?second.Node:0,hasSecond?Code(second):0,
                hasGuide?guide.RoadId:0,hasGuide?GuideCode(guide):0);
        }

        // Disputa dentro do nível das interseções: um cruzamento relacional fixo vence a interseção
        // que desliza com o cursor, a sugestão mantida e a interseção mais distante.
        public static bool Precedes(in EndAlignment relation,in AlignmentGuideIntersection intersection,Point cursor,
            EndAlignmentKey previous)
        {
            if(!relation.Crossing)return false;
            if(intersection.Sliding)return true;
            if(!previous.IsEmpty && relation.Key.Equals(previous))return true;
            return relation.Offset<=(intersection.Position-cursor).Length+1e-6;
        }

        private static int Code(EndReference r)=>1+(int)r.Kind*4+r.Anchor;
        private static int GuideCode(AlignmentGuide g)
        {
            int heading=(int)Math.Round(Math.Atan2(g.Direction.Z,g.Direction.X)*180/Math.PI);
            return 1+g.Angle*1000+((heading%180)+180)%180;
        }
    }

    // Consulta de alinhamento relacional para a ponta em edição.
    public struct EndAlignmentQuery
    {
        public Point Cursor;
        public double Tolerance;
        // Tangente local de chegada da geometria editada na ponta; null quando ainda indefinida.
        public Point? Approach;
        // Ponta arrastada e ponta inicial do traçado: nenhuma das duas serve de referência,
        // nem as vias incidentes à ponta arrastada.
        public long MovingNode, AnchorNode, ExcludedRoad;
        public IReadOnlyList<AlignmentGuide> Guides;
        public EndAlignmentKey Previous;
        // Só prolongamentos (SnapToExtension): sem eixos perpendiculares nem para trás.
        public bool ExtensionsOnly;
    }

    public sealed partial class Sketchbook
    {
        // Parâmetros de interface deste laboratório, não norma: tolerância angular de compatibilidade
        // entre direções e fator de histerese da sugestão mantida entre quadros.
        public const double RelationAngle=12;
        public const double RelationHysteresis=1.5;
        private static readonly double CompatibleSine=Math.Sin(RelationAngle*Math.PI/180);
        private static readonly double CompatibleCosine=Math.Cos(RelationAngle*Math.PI/180);
        private readonly List<EndReference> relations=new List<EndReference>();

        private static readonly Comparison<EndReference> ReferenceOrder=(a,b)=>
        {
            int c=a.Node.CompareTo(b.Node);
            if(c!=0)return c;
            c=a.Anchor.CompareTo(b.Anchor);
            return c!=0?c:((int)a.Kind).CompareTo((int)b.Kind);
        };

        // Sugestão relacional para a ponta de uma reta, de uma curva ou de uma ponta arrastada.
        // Cede a nós e eixos existentes; dentro dela, cruzamentos precedem linhas isoladas.
        public bool AlignEnd(in EndAlignmentQuery query,out EndAlignment result)
        {
            result=default;
            if(!Ready(query.Cursor,query.Tolerance,query.MovingNode,query.ExcludedRoad))return false;
            Point? approach=null;
            if(query.Approach.HasValue && query.Approach.Value.Finite && query.Approach.Value.Length>1e-9)
                approach=query.Approach.Value*(1/query.Approach.Value.Length);

            relations.Clear();
            foreach(var pair in NodesNear(query.Cursor,ExtensionReach+query.Tolerance))
            {
                if(pair.Key==query.AnchorNode)continue;
                if(!Reference(pair.Key,pair.Value,query.Cursor,query.Tolerance,query.MovingNode,query.ExcludedRoad,
                    out long road,out var exit))continue;
                var origin=pair.Value.Point;
                var kind=approach.HasValue && approach.Value.Dot(exit)<=-CompatibleCosine?
                    EndRelationKind.Facing:EndRelationKind.Extension;
                relations.Add(new EndReference(pair.Key,origin,exit,origin,exit,kind,0,query.Tolerance,ExtensionReach));
                if(query.ExtensionsOnly)continue;
                // Para trás, o eixo só vale além da própria via; na via da ponta inicial ele repetiria
                // a continuação do traçado, já coberta pela tangente de chegada.
                // Sem direção de chegada, ou com chegada incompatível, as novas projeções só entram nos
                // cruzamentos (canto); isoladas, valem com a chegada alinhada a elas.
                bool parallel=approach.HasValue && Math.Abs(Cross(approach.Value,exit))<=CompatibleSine;
                bool along=approach.HasValue && Math.Abs(approach.Value.Dot(exit))<=CompatibleSine;
                double behind=roads[slots[road]].Path.Length+query.Tolerance;
                if(behind<ExtensionReach && !Incident(query.AnchorNode,road))
                    relations.Add(new EndReference(pair.Key,origin,exit,origin,exit*-1,EndRelationKind.Rearward,0,
                        behind,ExtensionReach,!parallel));
                // Perpendicular: lado a lado com chegada paralela, ao longo dela com chegada perpendicular.
                relations.Add(new EndReference(pair.Key,origin,exit,origin,exit.Left,
                    parallel?EndRelationKind.Abeam:EndRelationKind.Perpendicular,0,query.Tolerance,ExtensionReach,
                    !parallel && !along));
            }
            return Select(query.Cursor,query.Tolerance,query.Guides,query.Previous,out result);
        }

        // Sentido de chegada na ponta de grau 1 se ela fosse levada a target, como em Move:
        // reta continua reta; curva preserva o controle.
        public bool ArrivalAt(long node,Point target,out Point approach)
        {
            approach=default;
            if(!target.Finite || !ends.TryGetValue(node,out var joint) || joint.Arms.Count!=1)return false;
            long id=0;
            foreach(long arm in joint.Arms)id=arm;
            var road=roads[slots[id]];
            var path=road.Path;
            bool straight=(path.Control-(path.Start+path.End)*.5).Length<1e-8;
            var from=straight?(node==road.StartId?path.End:path.Start):path.Control;
            approach=target-from;
            return approach.Length>1e-9;
        }

        // Ponto fixo da via da ponta arrastada (ponta oposta na reta, controle na curva) e a chegada
        // da via vizinha nele: âncora das linhas de construção do arraste.
        public bool Pivot(long node,out Point pivot,out Point? arrival)
        {
            pivot=default;arrival=null;
            if(!ends.TryGetValue(node,out var joint) || joint.Arms.Count!=1)return false;
            long id=0;
            foreach(long arm in joint.Arms)id=arm;
            var road=roads[slots[id]];
            var path=road.Path;
            if((path.Control-(path.Start+path.End)*.5).Length>=1e-8){pivot=path.Control;return true;}
            long far=node==road.StartId?road.EndId:road.StartId;
            pivot=node==road.StartId?path.End:path.Start;
            if(ends.TryGetValue(far,out var hub) && hub.Arms.Count==2)
                foreach(long arm in hub.Arms)
                    if(arm!=id)arrival=roads[slots[arm]].Outward(far)*-1;
            return true;
        }

        // Sugestão relacional para a alça de uma Bézier: a tangente local em cada ponta da curva
        // (End-Control ou Control-Start) passa a coincidir com o eixo de uma ponta livre próxima.
        public bool AlignHandle(Point cursor,double tolerance,Point start,Point? end,long excludedRoad,
            IReadOnlyList<AlignmentGuide> guides,EndAlignmentKey previous,out EndAlignment result)
        {
            result=default;
            if(!start.Finite || (end.HasValue && !end.Value.Finite))return false;
            if(!Ready(cursor,tolerance,0,excludedRoad))return false;
            relations.Clear();
            foreach(var pair in NodesNear(cursor,ExtensionReach+tolerance))
            {
                if(!Reference(pair.Key,pair.Value,cursor,tolerance,0,excludedRoad,out _,out var exit))continue;
                AddHandle(pair.Key,pair.Value.Point,exit,start,1,tolerance);
                if(end.HasValue)AddHandle(pair.Key,pair.Value.Point,exit,end.Value,2,tolerance);
            }
            return Select(cursor,tolerance,guides,previous,out result);
        }

        private void AddHandle(long node,Point origin,Point exit,Point anchor,int side,double tolerance)
        {
            if((origin-anchor).Length<1e-6)return;
            bool onAxis=Math.Abs(Cross(anchor-origin,exit))<1e-6;
            relations.Add(new EndReference(node,origin,exit,anchor,exit,
                onAxis?EndRelationKind.TangentContinuous:EndRelationKind.TangentParallel,side,tolerance,ExtensionReach));
        }

        private bool Ready(Point cursor,double tolerance,long movingNode,long excludedRoad)
        {
            if(!cursor.Finite || !Point.IsFinite(tolerance) || tolerance<=0)return false;
            // Nó e eixo existentes têm precedência sobre qualquer referência virtual.
            if(NearestEndpoint(cursor,0,tolerance,out _,movingNode)!=0)return false;
            return FindAxis(cursor,tolerance,false,out _,movingNode,excludedRoad)==null;
        }

        private bool Reference(long node,Junction joint,Point cursor,double tolerance,long movingNode,long excludedRoad,
            out long road,out Point exit)
        {
            road=0;exit=default;
            if(Layout.CircleAt(node)!=null || node==movingNode || joint.Arms.Count!=1 || Math.Abs(joint.Height)>1e-6)return false;
            if((joint.Point-cursor).Length>ExtensionReach+tolerance)return false;
            foreach(long id in joint.Arms)road=id;
            if(road==excludedRoad || Incident(movingNode,road))return false;
            exit=roads[slots[road]].Outward(node)*-1;
            return true;
        }

        private bool Incident(long node,long road)=>
            node!=0 && ends.TryGetValue(node,out var joint) && joint.Arms.Contains(road);

        private bool Select(Point cursor,double tolerance,IReadOnlyList<AlignmentGuide> guides,
            EndAlignmentKey previous,out EndAlignment result)
        {
            result=default;
            if(relations.Count==0)return false;
            relations.Sort(ReferenceOrder);
            // Entre linhas equivalentes fica a utilizável isoladamente e, depois, o tipo mais simples.
            for(int i=relations.Count-1;i>0;i--)
                for(int j=0;j<i;j++)
                {
                    if(!Equivalent(relations[j],relations[i]))continue;
                    var a=relations[j];var b=relations[i];
                    if(a.CrossOnly && !b.CrossOnly || a.CrossOnly==b.CrossOnly && b.Kind<a.Kind)relations[j]=b;
                    relations.RemoveAt(i);
                    break;
                }

            double wide=tolerance*RelationHysteresis;
            double best=double.PositiveInfinity;
            bool found=false;
            // Cruzamentos: duas relações, ou uma relação com uma guia angular.
            for(int i=0;i<relations.Count;i++)
            {
                var a=relations[i];
                for(int j=i+1;j<relations.Count;j++)
                {
                    var b=relations[j];
                    if(a.Node==b.Node && a.Anchor==b.Anchor)continue;
                    if((a.LineOrigin-b.LineOrigin).Length<1e-6)continue;
                    if(!Meet(a,b.LineOrigin,b.Direction,out double s,out double u))continue;
                    if(!Within(a,s) || !Within(b,u))continue;
                    Consider(new EndAlignment(a.LineOrigin+a.Direction*s,a,b,true,default,false,0),
                        cursor,tolerance,wide,previous,ref best,ref found,ref result);
                }
                if(guides==null)continue;
                for(int g=0;g<guides.Count;g++)
                {
                    var guide=guides[g];
                    if(!Meet(a,guide.Origin,guide.Direction,out double s,out _) || !Within(a,s))continue;
                    Consider(new EndAlignment(a.LineOrigin+a.Direction*s,a,default,false,guide,true,0),
                        cursor,tolerance,wide,previous,ref best,ref found,ref result);
                }
            }
            if(found)return true;
            foreach(var line in relations)
            {
                if(line.CrossOnly)continue;
                double s=(cursor-line.LineOrigin).Dot(line.Direction);
                if(!Within(line,s))continue;
                Consider(new EndAlignment(line.LineOrigin+line.Direction*s,line,default,false,default,false,0),
                    cursor,tolerance,wide,previous,ref best,ref found,ref result);
            }
            return found;
        }

        private static void Consider(EndAlignment candidate,Point cursor,double tolerance,double wide,
            EndAlignmentKey previous,ref double best,ref bool found,ref EndAlignment result)
        {
            if(!candidate.Position.Finite)return;
            double d=(candidate.Position-cursor).Length;
            bool kept=!previous.IsEmpty && candidate.Key.Equals(previous);
            if(d>(kept?wide:tolerance))return;
            // A sugestão atual recebe vantagem para não alternar entre candidatos quase empatados.
            double score=kept?d-tolerance*.5:d;
            if(found && score>=best-1e-9)return;
            best=score;found=true;
            result=new EndAlignment(candidate.Position,candidate.First,candidate.Second,candidate.HasSecond,
                candidate.Guide,candidate.HasGuide,d);
        }

        private static bool Within(EndReference r,double s)
        {
            if(r.Ray)return s>r.Min && s<=r.Max;
            double a=Math.Abs(s);
            return a<=r.Max && (r.Kind==EndRelationKind.Abeam || a>r.Min);
        }

        private static bool Meet(EndReference a,Point origin,Point direction,out double s,out double u)
        {
            s=u=0;
            double det=Cross(a.Direction,direction);
            if(Math.Abs(det)<1e-6)return false;
            var w=origin-a.LineOrigin;
            s=Cross(w,direction)/det;
            u=Cross(w,a.Direction)/det;
            return true;
        }

        // Mesma linha infinita; prolongamentos só se equivalem no mesmo sentido.
        private static bool Equivalent(EndReference a,EndReference b)
        {
            if(a.Ray!=b.Ray || Math.Abs(Cross(a.Direction,b.Direction))>1e-8)return false;
            if(Math.Abs(Cross(b.LineOrigin-a.LineOrigin,a.Direction))>1e-6)return false;
            return !a.Ray || a.Direction.Dot(b.Direction)>0;
        }

        private static double Cross(Point a,Point b)=>a.X*b.Z-a.Z*b.X;
    }
}
