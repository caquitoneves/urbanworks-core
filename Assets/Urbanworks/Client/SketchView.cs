using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    // Laboratório de geometria. Nenhum objeto do Unity é usado pelo modelo.
    public sealed partial class SketchView : MonoBehaviour
    {
        [Serializable] private sealed class Catalog { public Profile[] profiles=Array.Empty<Profile>(); }
        [Serializable] private sealed class Profile { public string id="", name="", family=""; public double width=0; public Band[] elements=Array.Empty<Band>(); }

        private Sketchbook book=new Sketchbook();
        private Camera view;
        private Profile[] profiles;
        private int profile, clicks;
        private bool curve, drawing;
        private Point start, control;
        private Alignment candidate;
        private string message="";
        private Material surface, draftMaterial;
        private Mesh preview, ground;
        private readonly Dictionary<string,Band[]> sections=new Dictionary<string,Band[]>();
        private readonly Plane plane=new Plane(Vector3.up,Vector3.zero);
        private bool moving, rotated, rotating;
        private Vector2 press,previousPointer;
        private int cameraButton=-1;
        private Vector3 focus;
        private float yaw, pitch=56;
        private GUIStyle normal, active, caption;
        private Texture2D panel, accent, hover, node;
        private static readonly Color Cyan=new Color32(56,189,248,255);
        private void PositionCamera()
        {
            view.transform.rotation=Quaternion.Euler(view.orthographic?90:pitch,yaw,0);
            float distance=view.orthographic?1100:view.orthographicSize/Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
            view.transform.position=focus-view.transform.forward*distance;
        }

        private Point Project(Vector2 pixel)
        {
            var ray=view.ScreenPointToRay(new Vector3(pixel.x,Screen.height-pixel.y,0));
            if(!plane.Raycast(ray,out float distance))return new Point(focus.x,focus.z);
            var hit=ray.GetPoint(distance);
            return new Point(hit.x,hit.z);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OpenLab()
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.name!="Urbanworks" && scene.name!="Untitled" && !string.IsNullOrEmpty(scene.path)) return;
            new GameObject("Urbanworks • Estudo viário").AddComponent<SketchView>();
        }

        private void Start()
        {
            colors=new MaterialPropertyBlock();
            view=Camera.main;
            if(!view) view=new GameObject("Câmera").AddComponent<Camera>();
            view.orthographic=false;
            view.fieldOfView=36;
            view.orthographicSize=110;
            view.nearClipPlane=1;
            view.farClipPlane=2600;
            PositionCamera();
            view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=new Color(.13f,.20f,.21f);
            surface=new Material(Shader.Find("Urbanworks/Landscape"));
            draftMaterial=new Material(surface){renderQueue=3000};
            ground=new Mesh();
            ground.vertices=new[]{new Vector3(-5000,-.1f,-5000),new Vector3(-5000,-.1f,5000),
                new Vector3(5000,-.1f,-5000),new Vector3(5000,-.1f,5000)};
            ground.triangles=new[]{0,1,2,2,1,3};
            preview=new Mesh {name="Prévia",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            try
            {
                string root=ApplicationPath();
                var data=JsonUtility.FromJson<Catalog>(File.ReadAllText(Path.Combine(root,"packs","usa","roads.json")));
                profiles=Array.FindAll(data.profiles,p=>p!=null && p.width>0 && !string.IsNullOrEmpty(p.id));
                if(profiles.Length==0)throw new InvalidDataException("Catálogo vazio");
                foreach(var item in profiles)sections.Add(item.id,item.elements);
                book=new Sketchbook(sections);
                profile=Math.Max(0,Array.FindIndex(profiles,p=>p.id=="local-mao-dupla"));
            }
            catch(Exception e){ message=e.Message; profiles=null; }
        }

        private static string ApplicationPath() => Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,".."));

        private static Texture2D Tile(Color fill,int radius)
        {
            int size=2*radius+2;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<size;y++)
                for(int x=0;x<size;x++)
                {
                    float d=new Vector2(x-radius-.5f,y-radius-.5f).magnitude;
                    Color c=fill; c.a*=Mathf.Clamp01(radius+1-d);
                    texture.SetPixel(x,y,c);
                }
            texture.Apply();
            return texture;
        }

        private void Styles()
        {
            if(normal!=null)return;
            panel=Tile(new Color(.149f,.114f,.086f,.82f),12);
            accent=Tile(Cyan,9);
            hover=Tile(new Color(.21f,.33f,.39f),9);
            node=RingTexture();
            CreateMarkerLight();
            normal=new GUIStyle(GUI.skin.label){fontSize=13,alignment=TextAnchor.MiddleCenter,
                border=new RectOffset(9,9,9,9),clipping=TextClipping.Clip};
            normal.normal.textColor=Color.white;
            normal.hover.background=hover;
            normal.hover.textColor=Color.white;
            normal.active.background=accent;
            normal.active.textColor=Color.black;
            active=new GUIStyle(normal){fontStyle=FontStyle.Bold};
            active.normal.background=active.hover.background=accent;
            active.normal.textColor=active.hover.textColor=new Color(.025f,.12f,.17f);
            caption=new GUIStyle(normal){fontSize=12,border=new RectOffset(12,12,12,12)};
            caption.normal.background=caption.hover.background=panel;
            PrepareHud();
        }

        private void OnGUI()
        {
            if(!view || profiles==null){ GUI.Box(new Rect(16,16,440,80),message); return; }
            Styles();
            var ev=Event.current;
            var mouse=ev.mousePosition;
            if(frozen)
            {
                bool reviewPanel=new Rect(Screen.width*.5f-156,14,312,52).Contains(mouse);
                CameraGesture(ev,mouse,reviewPanel);
                ReviewMove();
                return;
            }
            bool outside=mouse.x<0 || mouse.y<0 || mouse.x>=Screen.width || mouse.y>=Screen.height;
            RefreshSelection();
            DrawSelection();
            if(ev.type==EventType.KeyDown && ev.keyCode==KeyCode.Escape && !drawing && !selected.IsEmpty){ClearSelection();ev.Use();}
            bool blocked=DrawHud(mouse) || outside;
            hideDraft=drawing && (blocked || moving || rotating || orbitMode);
            if(orbitMode){CameraGesture(ev,mouse,blocked);return;}
            if(!blocked && !drawing && draggedNode==0 && cameraButton<0 && ev.type==EventType.Repaint)
                Pointer(mouse,false,out _);
            if(!drawing && HandleCurve(ev,blocked))return;
            if(!drawing && HandleEndpoints(ev,blocked))return;
            var p=profiles[profile];

            if(CameraGesture(ev,mouse,blocked))return;

            if(!drawing)return;
            bool click=ev.type==EventType.MouseDown && ev.button==0;
            if(!click && ev.type!=EventType.MouseMove && ev.type!=EventType.Repaint)return;
            bool endpoint=clicks==0 || !curve || clicks==2;
            var cursor=Pointer(mouse,endpoint,out bool snapped);
            if(click)ev.Use();

            if(clicks==0)
            {
                if(!click)return;
                start=cursor;clicks=1;message="";
                // Partir de uma ponta livre herda a tangente de chegada: continuidade tangencial.
                long free=book.NearestEndpoint(cursor,0,1e-6,out _);
                if(free!=0 && book.FreeEnd(free,out var tangent))incoming=tangent;
                return;
            }
            bool held=false;
            guideAxis=guideFoot=null;
            if(!snapped && (!curve || clicks==1))cursor=Guide(cursor,out held);
            if(curve && clicks==1 && click){control=cursor;clicks=2;candidate=null;proposal=null;preview.Clear();return;}
            Point handle=curve && clicks==2?control:(start+cursor)*.5;
            if(candidate==null || candidate.End.X!=cursor.X || candidate.End.Z!=cursor.Z ||
                candidate.Control.X!=handle.X || candidate.Control.Z!=handle.Z)
            {
                preview.Clear();
                proposal=null;
                overlap=null;
                if(!Alignment.TryCreate(start,handle,cursor,p.width,out candidate,out message))
                {
                    if(ev.type==EventType.Repaint)DrawGuides(cursor,false);
                    return;
                }
                var buffers=new StripBuffers();
                buffers.Append(candidate,p.elements,true);
                if(!curve || clicks==2)
                {
                    proposal=book.Propose(p.id,candidate,out message,out overlap);
                    if(proposal!=null)buffers.Junctions(proposal.Junctions);
                }
                buffers.Apply(preview);

                if(proposal!=null)
                {
                    message=Number(candidate.Length)+" m";
                    if(candidate.Spans.Count>1)message+="  ·  "+candidate.Spans.Count+" × "+Number(candidate.Spans[0].Length)+" m";
                    // A flecha da Bézier quadrática é metade do afastamento da alça da corda.
                    var chord=candidate.End-candidate.Start;
                    double sagitta=Math.Abs((candidate.Control-candidate.Start).Dot(chord.Left))/(2*chord.Length);
                    if(curve && sagitta>Alignment.ChordTolerance && !double.IsInfinity(candidate.MinimumRadius))
                        message+=L("  ·  Min R ","  ·  R mín ")+Number(candidate.MinimumRadius)+" m";
                }
            }
            if(ev.type==EventType.Repaint)
            {
                DrawGuides(cursor,held);
                DrawOverlap();
                JunctionMarkers();
            }
            if(!click || proposal==null)return;
            Point arrival=cursor-handle;
            if(!book.Commit(proposal)){ResetDraft();return;}
            Bake();
            ResetDraft();
            incoming=arrival;
            start=cursor;
            clicks=1;
        }

        // Os atalhos e o catálogo compartilham a mesma seleção de perfil.

        private void ResetDraft(){ overlap=null;proposal=null;incoming=null; clicks=0;candidate=null;message="";preview.Clear(); }
        public bool CanTransfer => profiles!=null && draggedNode==0 && shapingRoad==0 && !drawing && !frozen;

        public byte[] SaveNetwork()
        {
            if(!CanTransfer)throw new InvalidOperationException("Encerre a ferramenta primeiro.");
            return book.Save();
        }

        public void OpenNetwork(byte[] bytes)
        {
            if(!CanTransfer)throw new InvalidOperationException("Encerre a ferramenta primeiro.");
            var loaded=Sketchbook.Open(bytes,sections);
            for(int i=0;i<loaded.Count;i++)
            {
                var road=loaded[i];
                var preset=Array.Find(profiles,p=>p.id==road.ProfileId);
                if(preset==null || Math.Abs(preset.width-road.Path.Width)>1e-6)
                    throw new InvalidDataException("Perfil ausente ou largura incompatível: "+road.ProfileId);
            }
            book=loaded;
            ResetDraft();
            Bake();
        }

        private sealed class Piece
        {
            public object Source;
            public double Start,End;
            public readonly Mesh Mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        }
        private readonly Dictionary<(bool node,long id),Piece> pieces=new Dictionary<(bool,long),Piece>();
        private readonly HashSet<(bool node,long id)> visible=new HashSet<(bool,long)>();

        private void Bake(long excludeNode=0,long excludeRoad=0)
        {
            visible.Clear();
            var layout=book.Layout;
            var hidden=new HashSet<long>();
            for(int i=0;i<book.Count;i++)
            {
                var road=book[i];
                if(road.StartId==excludeNode || road.EndId==excludeNode || road.Id==excludeRoad)
                {hidden.Add(road.StartId);hidden.Add(road.EndId);continue;}
                UpdatePiece((false,road.Id),road,layout.Trim(road.Id,true),layout.Trim(road.Id,false));
            }
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch!=null && !hidden.Contains(pair.Key))UpdatePiece((true,pair.Key),patch,0,0);
            }
            if(excludeNode!=0 || excludeRoad!=0)return;
            foreach(var key in new List<(bool,long)>(pieces.Keys))
                if(!visible.Contains(key)){Destroy(pieces[key].Mesh);pieces.Remove(key);}
        }

        private void UpdatePiece((bool,long) key,object source,double startTrim,double endTrim)
        {
            visible.Add(key);
            if(!pieces.TryGetValue(key,out var piece))pieces.Add(key,piece=new Piece());
            if(piece.Source==source && piece.Start==startTrim && piece.End==endTrim)return;
            var buffers=new StripBuffers();
            if(source is PhysicalRoad road)
                buffers.Append(road.Path,sections[road.ProfileId],false,startTrim,endTrim);
            else buffers.AppendPatch((JunctionPatch)source);
            buffers.Apply(piece.Mesh);
            piece.Source=source;piece.Start=startTrim;piece.End=endTrim;
        }

        private void Update()
        {
            if(cameraButton>=0)TrackCamera();
            Draw(ground,0);
            foreach(var key in visible)Draw(pieces[key].Mesh,1);
            if(!hideDraft)Draw(preview,drawing && proposal==null && (!curve || clicks==2)?3:2);
        }
        private MaterialPropertyBlock colors;
        private void Draw(Mesh mesh,float mode)
        {
            if(!mesh || mesh.vertexCount==0)return;
            colors.SetFloat("_Mode",mode);
            Graphics.DrawMesh(mesh,Matrix4x4.identity,mode>=2?draftMaterial:surface,0,view,0,colors);
        }
        private void OnDestroy()
        {
            foreach(var piece in pieces.Values)Destroy(piece.Mesh);
            Destroy(draftMaterial);Destroy(ground);Destroy(preview);Destroy(surface);
            Destroy(panel);Destroy(hover);Destroy(accent);Destroy(node);Destroy(lightDot);Destroy(beamFade);
        }
    }
}
