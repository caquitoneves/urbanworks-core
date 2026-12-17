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
        [Serializable] private sealed class Profile { public string id="", name="", family=""; public bool lotAccess=true; public double width=0; public Band[] elements=Array.Empty<Band>(); }

        private Sketchbook book=new Sketchbook();
        private Camera view;
        private Profile[] profiles;
        private int profile, clicks;
        private bool curve, drawing;
        private bool constructionHintActive,constructionHintSeen;
        private Point start, control;
        private Alignment candidate;
        private string message="";
        private Material surface, draftMaterial;
        private Mesh preview, ground;
        private readonly Dictionary<string,Band[]> sections=new Dictionary<string,Band[]>();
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

        // Ground queries go through the city's terrain (ADR 0002). Only flat terrain exists in Phase 1;
        // relief needs a ray-surface intersection and arrives with the first non-flat terrain (U07.1).
        private ITerrain Terrain=>book?.Terrain??FlatTerrain.Zero;
        private static FlatTerrain Flat(ITerrain terrain)=>terrain as FlatTerrain??
            throw new NotSupportedException("Only flat terrain is supported by the client in Phase 1.");
        private float GroundAt(Point p)=>(float)Terrain.HeightAt(p);

        // Ground surface drawn 10 cm below the terrain, as before, so surfaces at grade stay on top.
        private void BuildGround()
        {
            float y=(float)Flat(Terrain).Height-.1f;
            ground=new Mesh();
            ground.vertices=new[]{new Vector3(-5000,y,-5000),new Vector3(-5000,y,5000),
                new Vector3(5000,y,-5000),new Vector3(5000,y,5000)};
            ground.triangles=new[]{0,1,2,2,1,3};
        }

        private Point Project(Vector2 pixel)
        {
            var ray=view.ScreenPointToRay(new Vector3(pixel.x,Screen.height-pixel.y,0));
            var plane=new Plane(Vector3.up,new Vector3(0,(float)Flat(Terrain).Height,0));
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
            BuildGround();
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
                // Seleção pelo manifesto: semântico com files.markings (validação completa), senão esquema 1.
                markings=MarkingResolvers.Load(Path.Combine(root,"packs"),"usa",sections).Resolver;
                PrepareHud();MountHud();
#if UNITY_EDITOR
                LoadRoadExamples();
#endif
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
            var face=Resources.Load<Font>("UrbanHud/Figtree-Regular")??Resources.Load<Font>("UrbanHud/Figtree");
            if(face)normal.font=active.font=caption.font=face;
        }

        private void OnGUI()
        {
            if(!view || profiles==null){ GUI.Box(new Rect(16,16,440,80),message); return; }
            Styles();
            if(Event.current.type!=EventType.Repaint)return;
            roadAnchorVisuals.Clear();
            BeginPills();
            DrawTerritory();
            var point=WorldCursor();
            ProcessWorld(new WorldEvent{type=EventType.Repaint,mousePosition=point},point);
            DrawSurveyDiscs();
        }

        private void ProcessWorld(WorldEvent ev,Vector2 mouse)
        {
            bool blocked=mouse.x<0 || mouse.y<0 || mouse.x>=Screen.width || mouse.y>=Screen.height || OverHud(mouse);
            bool navigation=ev.type==EventType.ScrollWheel ||
                ev.type==EventType.MouseDown && (ev.button==2 || ev.button==1 && ev.alt);
            if(navigation)
            {
                if(!CameraLeftGesture)CameraGesture(ev,mouse,blocked);
                return;
            }
            if(cameraButton>=0 && ev.button==0 &&
                (ev.type==EventType.MouseDown || ev.type==EventType.MouseDrag || ev.type==EventType.MouseUp))return;
            if(frozen)
            {
                if(ev.type==EventType.MouseDown && ev.button==1 && !blocked)
                {EndMove();return;}
                if(ev.type==EventType.KeyDown && ev.keyCode==KeyCode.Escape){EndMove();return;}
                ReviewMove(ev);
                return;
            }
            RefreshSelection();
            if(ev.type==EventType.Repaint)DrawSelection();
            // Clique no mapa recolhe os orbs e continua chegando ao mapa (não é consumido).
            if(ev.type==EventType.MouseDown && !blocked && AnyOrbOpen)CollapseOrbs();
            if(catalogOpen && !blocked && ev.type==EventType.MouseDown)
            {catalogOpen=false;ev.Use();return;}
            if(ev.type==EventType.KeyDown)
            {
                if(ev.control && ev.keyCode==KeyCode.Z)
                {UndoNetwork(ev.shift);ev.Use();return;}
                if(ev.control && ev.keyCode==KeyCode.Y)
                {UndoNetwork(true);ev.Use();return;}
                // Tempo: Espaço pausa/retoma; + e − mudam a velocidade (incluindo o teclado numérico).
                if(ev.keyCode==KeyCode.Space){TogglePause();ev.Use();return;}
                if(ev.keyCode==KeyCode.Equals || ev.keyCode==KeyCode.KeypadPlus){StepSpeed(1);ev.Use();return;}
                if(ev.keyCode==KeyCode.Minus || ev.keyCode==KeyCode.KeypadMinus){StepSpeed(-1);ev.Use();return;}
                if(ev.keyCode==KeyCode.Delete && RemoveSelectedLotVertex()){ev.Use();return;}
                if(ev.keyCode==KeyCode.Delete && !selected.IsEmpty)
                {DeleteSelection();ev.Use();return;}
                if(ev.keyCode==KeyCode.Escape)
                {
                    if(modalOpen){CancelModal();ev.Use();return;}
                    if(settingsOpen){settingsOpen=false;ev.Use();return;}
                    if(AnyOrbOpen){CollapseOrbs();ev.Use();return;}
                    if(catalogOpen){catalogOpen=false;ev.Use();return;}
                    if(lotMode){if(LotBusy)ClearLotDraft();else LeaveLots();return;}
                    if(ringTool){if(ringPlaced)CancelCirclePreview();else StopDrawing();ev.Use();return;}
                    if(drawing){if(clicks==0)StopDrawing();else ResetDraft();ev.Use();return;}
                    if(!selected.IsEmpty){ClearSelection();ev.Use();return;}
                }
                if(!blocked && category==Category.Infrastructure)
                {
                    if(ev.keyCode==KeyCode.Alpha1){BeginRoadMode(false);ev.Use();return;}
                    if(ev.keyCode==KeyCode.Alpha2){BeginRoadMode(true);ev.Use();return;}
                    if(ev.keyCode==KeyCode.Alpha3){BeginCircle();ev.Use();return;}
                }
            }
            if(lotMode && !orbitMode){LotInput(ev,mouse,blocked);return;}
            if(ringTool){RingInput(ev,mouse,blocked);return;}
            if(displaced && ev.type==EventType.Repaint)CrossingFeedback();
            if(frozen)return;
            hideDraft=drawing && (blocked || moving || rotating || orbitMode);
            if(orbitMode){CameraGesture(ev,mouse,blocked);return;}
            if(multi){GroupInput(ev,blocked,mouse);return;}
            if(!blocked && !drawing && draggedNode==0 && shapingRoad==0 && cameraButton<0 && ev.type==EventType.Repaint)
                Pointer(mouse,false,out _,ev.type);
            if(!drawing && HandleCurve(ev,blocked))return;
            if(!drawing && HandleEndpoints(ev,blocked))return;
            var p=profiles[profile];

            if(drawing && clicks>0 && ev.type==EventType.MouseDown && ev.button==1 && !blocked)
            {ResetDraft();ev.Use();return;}
            if(CameraGesture(ev,mouse,blocked))return;

            if(!drawing)return;
            bool click=ev.type==EventType.MouseDown && ev.button==0;
            if(!click && ev.type!=EventType.MouseMove && ev.type!=EventType.Repaint)return;
            bool endpoint=clicks==0 || !curve || clicks==2;
            var cursor=Pointer(mouse,endpoint,out _,ev.type);
            if(click)ev.Use();

            if(clicks==0)
            {
                if(!click)return;
                start=cursor;clicks=1;message="";ResetInteraction();
                incoming=book.DrawingDirection(start);
                return;
            }
            if((cursor-start).Length<1e-6 && (!curve || clicks==1))
            {
                candidate=null;proposal=null;message="";diagnostic=null;preview.Clear();
                return;
            }
            Point guideAnchor=curve && clicks==2?control:start;
            bool held=guideHeld;

            if(curve && clicks==1 && click){control=cursor;clicks=2;candidate=null;proposal=null;preview.Clear();return;}
            Point handle=curve && clicks==2?control:(start+cursor)*.5;
            if(candidate==null || candidate.End.X!=cursor.X || candidate.End.Z!=cursor.Z ||
                candidate.Control.X!=handle.X || candidate.Control.Z!=handle.Z)
            {
                preview.Clear();
                proposal=null;
                diagnostic=null;
                if(!Alignment.TryCreate(start,handle,cursor,p.width,out candidate,out message))
                {
                    if(ev.type==EventType.Repaint)DrawGuides(cursor,held,guideAnchor);
                    return;
                }
                if(!curve || clicks==2)
                {
                    long from=book.RimAt(start,1e-6,out _),to=book.RimAt(cursor,1e-6,out _);
                    proposal=from!=0 || to!=0
                        ?book.FromRim(from!=0?from:to,p.id,candidate,from!=0,out message,out diagnostic)
                        :book.Propose(p.id,candidate,out message,out diagnostic);
                }
                if(proposal!=null)RenderProposal();
                else {var buffers=new StripBuffers();buffers.Append(candidate,p.elements,true);buffers.Apply(preview);}

                if(proposal!=null)
                    message="";
            }
            if(ev.type==EventType.Repaint)
            {
                DrawGuides(cursor,held,guideAnchor);
                if(candidate!=null)DrawPathDimensions(candidate);
                DrawSpatialDiagnostic();
                CrossingFeedback();
                JunctionMarkers();
            }
            if(!click || proposal==null)return;
            bool finishOnRing=book.RimAt(cursor,1e-6,out _)!=0;
            Point arrival=cursor-handle;
            if(!book.Commit(proposal)){ResetDraft();return;}
            Bake();
            FinishConstructionHint();
            ResetDraft();
            if(finishOnRing)return;
            incoming=arrival;
            start=cursor;
            clicks=1;
        }

        // Os atalhos e o catálogo compartilham a mesma seleção de perfil.

        private void ResetDraft(){ diagnostic=null;proposal=null;incoming=null; clicks=0;candidate=null;message="";preview.Clear();ClearGuideState();ResetInteraction(); }

        private void BeginRoadMode(bool curved)
        {
            LeaveLots();
            drawing=true;ringTool=orbitMode=catalogOpen=hideDraft=false;
            curve=curved;
            ClearSelection();ClearGroup();ResetDraft();
            constructionHintActive=!constructionHintSeen;
        }

        private void FinishConstructionHint()
        {
            constructionHintSeen=true;
            constructionHintActive=false;
        }

        private void UndoNetwork(bool redo)
        {
            bool groupMode=multi;
            ClearGroup();multi=groupMode;ClearSelection();ResetDraft();
            ClearLotDraft();
            if(redo)book.Redo();else book.Undo();
            Bake();
            if(ringTool)BeginCircle();
        }
        public bool CanTransfer => !ringTool && profiles!=null && draggedNode==0 && shapingRoad==0 && !drawing && !frozen && !groupDown && !LotBusy;

        public void SaveTerritoryFile(string path)
        {
            if(!CanTransfer)throw new InvalidOperationException("Encerre a ferramenta primeiro.");
            book.WriteTerritory(path);
            savedRevision=book.Revision;
        }

        public void OpenNetwork(byte[] bytes)
        {
            if(!CanTransfer)throw new InvalidOperationException("Encerre a ferramenta primeiro.");
            var loaded=Sketchbook.OpenTerritory(bytes,sections);
            for(int i=0;i<loaded.Count;i++)
            {
                var road=loaded[i];
                var preset=Array.Find(profiles,p=>p.id==road.ProfileId);
                if(preset==null || Math.Abs(preset.width-road.Path.Width)>1e-6)
                    throw new InvalidDataException("Perfil ausente ou largura incompatível: "+road.ProfileId);
            }
            bool groundChanged=Flat(loaded.Terrain).Height!=Flat(Terrain).Height;
            ClearGroup();ClearSelection();LeaveLots();book=loaded;savedRevision=book.Revision;
            if(groundChanged)
            {
                if(ground)Destroy(ground);
                BuildGround();
            }
            ResetDraft();
            Bake();
        }

        private sealed class Piece
        {
            public object Source;
            public Crosswalk First,Last;
            public double Start,End;
            public (double,bool,double,bool) Phase;
            public MarkingArcPlan.Piece Paint;
            public readonly Mesh Mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        }
        private readonly Dictionary<(bool node,long id),Piece> pieces=new Dictionary<(bool,long),Piece>();
        private readonly HashSet<(bool node,long id)> visible=new HashSet<(bool,long)>();

        private MarkingArcPlan arcPlan;
        private IMarkingResolver markings;

        private void Bake()
        {
            visible.Clear();
            var layout=book.Layout;
            arcPlan=new MarkingArcPlan(layout,id=>sections[id],markings,arcPlan);
            for(int i=0;i<book.Count;i++)
            {
                var road=book[i];
                UpdatePiece((false,road.Id),road,layout.Trim(road.Id,true),layout.Trim(road.Id,false));
            }
            foreach(var pair in layout.Isolated)UpdatePiece((true,pair.Key),pair.Value,0,0);
            foreach(var pair in layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch!=null)UpdatePiece((true,pair.Key),patch,0,0);
            }
            foreach(var key in new List<(bool,long)>(pieces.Keys))
                if(!visible.Contains(key)){Destroy(pieces[key].Mesh);pieces.Remove(key);}
        }

        private void UpdatePiece((bool,long) key,object source,double startTrim,double endTrim)
        {
            visible.Add(key);
            if(!pieces.TryGetValue(key,out var piece))pieces.Add(key,piece=new Piece());
            var first=key.Item1?null:book.Layout.Crossing(key.Item2,true);
            var last=key.Item1?null:book.Layout.Crossing(key.Item2,false);
            // A fase do tracejado depende da cadeia: refazer quando ela muda.
            var phase=Phase(source);
            var paint=arcPlan.At(key);
            if(piece.Source==source && piece.Start==startTrim && piece.End==endTrim &&
                piece.First==first && piece.Last==last && piece.Phase==phase && MarkingArcPlan.Piece.SameArc(piece.Paint,paint))
            {
                // M4.5c: a malha continua válida; o cache passa a apontar para os dados da geração
                // vigente, que compartilham os vetores de arco e fase, e libera a anterior.
                piece.Paint=paint;
                return;
            }
            piece.Phase=phase;
            piece.Paint=paint;
            piece.First=first;piece.Last=last;
            var buffers=new StripBuffers(paint);
            if(source is PhysicalRoad road)
                buffers.AppendRoad(road,sections[road.ProfileId],book.Layout,false,arcPlan.Chains);
            else
            {
                var patch=(JunctionPatch)source;
                buffers.AppendPatch(patch);
                buffers.TransitionLines(patch,book.Road,id=>sections[id],arcPlan.Chains);
            }
            buffers.Apply(piece.Mesh);
            piece.Source=source;piece.Start=startTrim;piece.End=endTrim;
        }

        private (double,bool,double,bool) Phase(object source)
        {
            var chains=arcPlan.Chains;
            if(source is PhysicalRoad road){var p=chains.Phase(road.Id);return (p.offset,p.forward,0,true);}
            if(source is JunctionPatch patch && patch.IsTransition)
            {var a=chains.Phase(patch.RoadA);var b=chains.Phase(patch.RoadB);return (a.offset,a.forward,b.offset,b.forward);}
            return default;
        }

        private void Update()
        {
            if(cameraButton>=0)TrackCamera();
            if(view && profiles!=null)ReadWorldInput();
            TickOrbs();
            SyncHud();
            Draw(ground,0);
            foreach(var key in visible)
                if(hideDraft || proposal==null || !masked.Contains(key))Draw(pieces[key].Mesh,1);
            if(!hideDraft && proposal!=null)Draw(approaches,1);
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
            if(settings)Destroy(settings);
            foreach(var piece in pieces.Values)Destroy(piece.Mesh);
            Destroy(approaches);Destroy(draftMaterial);Destroy(ground);Destroy(preview);Destroy(surface);
            Destroy(panel);Destroy(hover);Destroy(accent);Destroy(node);Destroy(lightDot);Destroy(beamFade);
            Destroy(lotAnchorQuad);Destroy(lotAnchorMaterial);
            if(anchorBloom)Destroy(anchorBloom);
            Destroy(roadStrokeTexture);
            Destroy(solidDisc);Destroy(conflictDisc);Destroy(discWall);
            Destroy(discLight);Destroy(discRim);Destroy(snapRim);
        }
    }
}
