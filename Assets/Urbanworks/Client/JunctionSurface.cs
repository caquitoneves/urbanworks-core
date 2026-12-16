using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Domain;
using Arm=Urbanworks.Domain.JunctionLayout.Arm;

namespace Urbanworks.Client
{
    internal sealed partial class StripBuffers
    {
        public void Junctions(IEnumerable<IReadOnlyList<Arm>> groups)
        {
            foreach(var arms in groups)
                if(arms.Count>1 && arms[0].Patch!=null)AppendPatch(arms[0].Patch,true);
        }

        // U04.3a: as linhas da transição seguem as divisas expostas pelo domínio. Cada metade
        // usa a mesma marcação resolvida no domínio que a via do seu lado; uma linha só
        // existe onde as duas bandas vizinhas existem naquele lado. Nenhuma regra nova.
        public void TransitionLines(JunctionPatch patch,System.Func<long,PhysicalRoad> road,
            System.Func<string,Band[]> bandsOf,MarkingChains chains)
        {
            if(markingPiece==null || patch==null || !patch.IsTransition || patch.Rows.Count<2)return;
            var transitionSlot=(0,0);
            if(arcWork==null)
            {
                foreach(var part in markingPiece.SlicesAt(transitionSlot))
                    StrokeRibbon(part,true);
                return;
            }
            var ra=road(patch.RoadA);var rb=road(patch.RoadB);
            if(ra==null || rb==null)return;
            // A decisão (inclusive o canteiro que nasce) é do resolvedor; aqui só se desenha.
            var markings=resolver.ResolveTransitionMarkings(patch,ra,rb,bandsOf(ra.ProfileId),bandsOf(rb.ProfileId));
            int n=patch.Strips.Count;
            var boundaries=chains?.Boundaries;
            double Coordinate(JunctionPatch.TransitionRow row)=>chains==null?row.Station:chains.Coordinate(row.RoadId==patch.RoadA?ra:rb,row.Station);
            List<StrokeGroup> Drawn(IReadOnlyList<MarkingResult> results)
            {
                var groups=new List<StrokeGroup>();
                foreach(var r in results){var g=Drawable(r);if(g!=null)groups.Add(g);}
                return groups;
            }
            for(int k=1;k<n;k++)
            {
                var drawnA=Drawn(markings.SideA[k]);var drawnB=Drawn(markings.SideB[k]);
                // Um traçado por resultado desenhado (cada função candidata desenhada tem o seu).
                for(int slot=0;slot<System.Math.Max(drawnA.Count,drawnB.Count);slot++)
                {
                    var keyA=slot<drawnA.Count?drawnA[slot]:null;
                    var keyB=slot<drawnB.Count?drawnB[slot]:null;
                    var target=(markings.SideA[k].Count>0?markings.SideA[k][0]:markings.SideB[k][0]).Target;
                    markingPiece.Add(transitionSlot,StrokeBuilder.OnTransition(patch,k,keyA,keyB,target,
                        Coordinate,boundaries,arcWork:arcWork));
                }
            }
        }

        // Garante a normal para +Y independentemente do sentido das divisas.
        private void Upward(int a,int b,int c)
        {
            var normal=Vector3.Cross(vertices[b]-vertices[a],vertices[c]-vertices[a]);
            triangles.Add(a);
            if(normal.y>=0){triangles.Add(b);triangles.Add(c);}
            else{triangles.Add(c);triangles.Add(b);}
        }

        public void AppendPatch(JunctionPatch patch,bool draft=false)
        {
            foreach(var face in patch.Faces)
            {
                Color color=Tint(face.Kind);
                var style=draft?new Vector2(face.Kind=="LaneMark"?-3:face.Kind=="Median"?-4:
                    face.Kind=="Sidewalk"?-2:face.Kind=="Curb"?-5:-1,0):Vector2.zero;
                // Inverter a ordem do plano XZ para orientar a normal para +Y na Unity.
                Add(face.A);Add(face.C);Add(face.B);
                void Add(JunctionPatch.Vertex v)
                {
                    triangles.Add(vertices.Count);
                    vertices.Add(new Vector3((float)v.P.X,(float)v.Height+(draft?.24f:0),(float)v.P.Z));
                    uv.Add(Vector2.zero);paint.Add(style);colors.Add(color);
                }
            }
        }
    }
}
