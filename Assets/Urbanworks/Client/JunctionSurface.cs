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
