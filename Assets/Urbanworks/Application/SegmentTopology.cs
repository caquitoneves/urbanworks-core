using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Divisão e fusão são transformações topológicas sobre a mesma geometria.
    // A divisão usa a subdivisão exata da Bézier quadrática e do greide de Hermite;
    // a fusão só é aceita quando os dois trechos são, exatamente, uma única curva.
    public sealed partial class Sketchbook
    {
        // Distância mínima de cada parte, em metros. Parâmetro do laboratório, não norma.
        public const double MinimumPiece=1;
        // Tolerância geométrica da fusão: abaixo da precisão de corda do eixo (2,5 cm).
        public const double MergeTolerance=1e-6;

        // Passagens internas são derivadas dos segmentos. Mantém o ID de uma passagem
        // antiga quando a nova cai no mesmo ponto; as demais recebem IDs novos.
        private static long[] Passages(Alignment path,long a,long b,List<(long id,Point at)> pool,ref long next)
        {
            var ids=new long[path.Spans.Count+1];
            ids[0]=a;ids[ids.Length-1]=b;
            for(int i=1;i<ids.Length-1;i++)
            {
                var p=path.At(path.Spans[i].From);
                int k=pool.FindIndex(c=>(c.at-p).Length<MergeTolerance);
                if(k>=0){ids[i]=pool[k].id;pool.RemoveAt(k);}
                else ids[i]=next++;
            }
            return ids;
        }

        private static List<(long id,Point at)> InteriorOf(PhysicalRoad road)
        {
            var list=new List<(long,Point)>();
            for(int i=1;i<road.NodeIds.Count-1;i++)list.Add((road.NodeIds[i],road.Position(i)));
            return list;
        }

        public Change Split(long roadId,Point at,out string error)=>Split(roadId,at,out error,out _);

        private bool TryReverse(PhysicalRoad road,out PhysicalRoad reversed,out string error)
        {
            reversed=null;
            error="Perfil ausente";
            if(profiles==null || !profiles.TryGetValue(road.ProfileId,out var bands) || bands==null)return false;
            for(int i=0;i<bands.Length;i++)
            {
                var a=bands[i];
                var b=bands[bands.Length-1-i];
                string direction=b.direction=="Forward"?"Backward":b.direction=="Backward"?"Forward":b.direction;
                if(a.kind!=b.kind || Math.Abs(a.width-b.width)>1e-6 || a.direction!=direction)
                {
                    error="Perfil assimétrico ao espelhamento. A inversão mudaria as faixas e o sentido de tráfego.";
                    return false;
                }
            }

            var old=road.Path;
            var grade=new VerticalProfile(old.Grade.EndHeight,old.Grade.StartHeight,
                -old.Grade.EndSlope,-old.Grade.StartSlope);
            if(!Alignment.TryCreate(old.End,old.Control,old.Start,old.Width,grade,out var path,out error))return false;
            var ids=new long[road.NodeIds.Count];
            for(int i=0;i<ids.Length;i++)ids[i]=road.NodeIds[ids.Length-1-i];
            reversed=new PhysicalRoad(road.Id,road.ProfileId,path,ids);
            return true;
        }

        public Change Reverse(long roadId,out string error)=>Reverse(roadId,out error,out _);

        public Change Reverse(long roadId,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            error="Via indisponível";
            if(!slots.TryGetValue(roadId,out int slot))return null;
            var road=roads[slot];
            if(!TryReverse(road,out var reversed,out error))return null;
            return CheckedChange(new[]{road},new[]{reversed},nextNode,out error,0,out diagnostic);
        }

        // A primeira parte mantém o ID da via; a segunda recebe o próximo ID de via.
        // O nó de divisão é a passagem existente no ponto ou um ID de nó novo.
        public Change Split(long roadId,Point at,out string error,out SpatialDiagnostic? diagnostic,Roundabout circle=null)
        {
            diagnostic=null;
            error="Via indisponível";
            if(!at.Finite || !slots.TryGetValue(roadId,out int slot))return null;
            var road=roads[slot];
            var path=road.Path;
            double t=path.Project(at);
            var point=path.At(t);
            if((point-at).Length>path.Width*.5+1e-9){error="Escolha um ponto sobre a via";return null;}
            var pool=InteriorOf(road);
            long next=nextNode;
            long node=0;
            int existing=pool.FindIndex(c=>(c.at-point).Length<1e-6);
            if(existing>=0){node=pool[existing].id;point=pool[existing].at;t=path.Project(point);pool.RemoveAt(existing);}
            double station=path.DistanceAt(t);
            if(station<MinimumPiece || station>path.Length-MinimumPiece)
            {error="Divida a mais de 1 m das pontas";return null;}
            if(!path.Slice(0,t,path.Start,point,out var first,out error) ||
                !path.Slice(t,1,point,path.End,out var second,out error))return null;
            if(node==0)node=next++;
            var a=new PhysicalRoad(road.Id,road.ProfileId,first,Passages(first,road.StartId,node,pool,ref next));
            var b=new PhysicalRoad(nextRoad,road.ProfileId,second,Passages(second,node,road.EndId,pool,ref next));
            var rings=circle==null?null:new Dictionary<long,Roundabout>(Layout.Rings){[node]=circle.Located(point)};
            var splits=new Dictionary<long,RoadLineage>
            {
                {a.Id,new RoadLineage(a,RoadLineageKind.Split,road.Id,0,station)},
                {b.Id,new RoadLineage(b,RoadLineageKind.Split,road.Id,station,path.Length)}
            };
            var change=CheckedChange(new[]{road},new[]{a,b},next,out error,0,out diagnostic,null,rings,splits);
            if(change==null && error=="Espaço insuficiente entre esquinas")
                error="Ponto muito próximo de uma junção. Divida mais longe da esquina.";
            return change;
        }

        public Change Merge(long node,out string error)=>Merge(node,out error,out _);

        // Funde as duas vias de um nó de grau 2. Sobrevive o menor ID de via; o outro
        // é removido e a substituição fica registrada na operação (Change.Replaced).
        public Change Merge(long node,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            error="Nó indisponível";
            if(!ends.TryGetValue(node,out var joint))return null;
            if(joint.Arms.Count<2){error="Ponta livre: não há o que fundir";return null;}
            if(joint.Arms.Count>2){error="O nó tem ramificação. A fusão eliminaria uma conexão.";return null;}
            var ids=new List<long>(joint.Arms);
            ids.Sort();
            var keep=roads[slots[ids[0]]];
            var drop=roads[slots[ids[1]]];
            if(keep.Id==drop.Id){error="Via fechada sobre si mesma";return null;}
            if(keep.ProfileId!=drop.ProfileId || Math.Abs(keep.Path.Width-drop.Path.Width)>1e-9)
            {error="Perfis diferentes. A fusão exige o mesmo perfil.";return null;}
            // A fusão segue o sentido de traçado da via sobrevivente.
            bool keepFirst=keep.EndId==node;
            var lead=keepFirst?keep:drop;
            var tail=keepFirst?drop:keep;
            bool aligned=lead.EndId==node && tail.StartId==node;
            if(!aligned)
            {
                if(!TryReverse(drop,out var reversed,out error))return null;
                if(keepFirst)tail=reversed;else lead=reversed;
                aligned=lead.EndId==node && tail.StartId==node;
                if(!aligned){error="Sentidos de traçado opostos.";return null;}
            }
            if(lead.StartId==tail.EndId){error="As vias formam um anel; a fusão eliminaria o nó de fechamento.";return null;}

            var p0=lead.Path.Start;var p2=tail.Path.End;var m=lead.Path.End;
            Point control;
            bool straight=JunctionLayout.Straight(lead.Path) && JunctionLayout.Straight(tail.Path);
            var u=lead.Path.TangentAt(1);var v=tail.Path.TangentAt(0);
            if((u-v).Length>1e-9){error="Há um ângulo no nó. A fusão alteraria o traçado.";return null;}
            if(straight)control=(p0+p2)*.5;
            else
            {
                // Reconstrução da alça única: interseção das tangentes das pontas externas.
                var q0=lead.Path.Control;var q1=tail.Path.Control;
                var d0=q0-p0;var d1=q1-p2;
                double det=d0.X*d1.Z-d0.Z*d1.X;
                if(Math.Abs(det)<1e-12){error="Os trechos não formam uma única curva.";return null;}
                var w=p2-p0;
                double s=(w.X*d1.Z-w.Z*d1.X)/det;
                control=p0+d0*s;
            }
            var grade=new VerticalProfile(lead.Path.Grade.StartHeight,tail.Path.Grade.EndHeight,
                lead.Path.Grade.StartSlope,tail.Path.Grade.EndSlope);
            if(!Alignment.TryCreate(p0,control,p2,keep.Path.Width,grade,out var merged,out error))
            {error="Os trechos não formam uma única curva.";return null;}
            // Sem alteração perceptível: os dois trechos precisam coincidir com a curva única.
            double Deviation(Alignment piece)
            {
                double worst=0;
                foreach(var q in piece.Axis)
                {
                    double t=merged.Project(q);
                    worst=Math.Max(worst,(merged.At(t)-q).Length);
                    double h=merged.HeightAt(merged.DistanceAt(t));
                    worst=Math.Max(worst,Math.Abs(h-piece.HeightAt(piece.DistanceAt(piece.Project(q)))));
                }
                return worst;
            }
            double offset=Math.Max(Deviation(lead.Path),Deviation(tail.Path));
            if(offset>MergeTolerance || Math.Abs(merged.Length-lead.Path.Length-tail.Path.Length)>1e-6)
            {error="Os trechos não formam uma única curva. A fusão alteraria o traçado.";return null;}

            long next=nextNode;
            var pool=InteriorOf(lead);
            pool.AddRange(InteriorOf(tail));
            pool.Add((node,m));
            var result=new PhysicalRoad(keep.Id,keep.ProfileId,merged,Passages(merged,lead.StartId,tail.EndId,pool,ref next));
            return CheckedChange(new[]{keep},new[]{result},next,out error,0,out diagnostic,new[]{drop},
                replaced:new Dictionary<long,long>{{drop.Id,keep.Id}});
        }

        // Segue as fusões do histórico aplicado: um ID removido aponta para o sobrevivente.
        public long Successor(long roadId)
        {
            long id=roadId;
            for(int i=0;i<cursor;i++)
                if(history[i].Network!=null && history[i].Network.Replaced.TryGetValue(id,out long survivor))id=survivor;
            return id;
        }
    }
}
