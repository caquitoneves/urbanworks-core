using System;
using System.IO;
using System.Linq;
using Urbanworks.Application;
using Urbanworks.Domain;

static void Require(bool ok,string name)
{
    if(!ok)throw new InvalidOperationException(name);
}
static Alignment Line(Point a,Point b)
{
    if(!Alignment.TryCreate(a,(a+b)*.5,b,12,out var path,out string error))throw new Exception(error);
    return path;
}

var origin=new Point(0,0);
var elbow=new Point(350,0);
var first=Line(origin,elbow);
Require(first.Spans.Count==4 && first.Spans.All(x=>Math.Abs(x.Length-87.5)<1e-7),"350 m");
var grade=new VerticalProfile(10,20,0,0);
Require(Math.Abs(grade.Height(50,100)-15)<1e-9 && Math.Abs(grade.MaxAbsSlope(100)-.15)<1e-9,"Greide");
Require(Alignment.TryCreate(origin,new Point(60,155),elbow,20,grade,out var curve,out _),"Curva");
foreach(var span in curve.Spans)
{
    double length=0;
    var previous=curve.At(span.From);
    for(int j=1;j<=4096;j++)
    {
        var point=curve.At(span.From+(span.To-span.From)*j/4096);
        length+=(point-previous).Length;
        previous=point;
    }
    Require(Math.Abs(length-span.Length)<.0001,"Divisão por distância");
}
Require(!Alignment.TryCreate(origin,new Point(1,1),new Point(2,0),12,out _,out _),"Dobra interna");
var city=new Sketchbook();
const string local="local-mao-dupla";
var create=city.Propose(local,first,out _);
Require(city.Commit(create) && !city.Commit(create),"Revisão expirada");
Require(city.Commit(city.Propose(local,Line(elbow,new Point(350,90)),out _)),"Segunda via");
long shared=city[0].EndId;
Require(shared==city[1].StartId && city.Degree(shared)==2,"Ponta compartilhada");
var snapshot=city.Save();
Require(city.Move(shared,origin,out _)==null && snapshot.SequenceEqual(city.Save()),"Recusa atômica");
var move=city.Move(shared,new Point(345,5),out _);
Require(move!=null && move.After.Count==2 && snapshot.SequenceEqual(city.Save()),"Prévia isolada");
Require(city.Commit(move) && city[0].Path.End.X==345 && city[1].Path.Start.X==345,"Aplicar");
var changed=city.Save();
city.Undo();
Require(city[0].Path.End.X==350 && city[1].Path.Start.X==350,"Desfazer ambos");
city.Redo();
Require(changed.SequenceEqual(city.Save()),"Refazer");
var copy=Sketchbook.Open(changed);
Require(copy.Degree(shared)==2 && !copy.CanUndo && copy.Save().SequenceEqual(changed),"Reabertura");
changed[10]^=1;
try {Sketchbook.Open(changed);throw new Exception("Corrupção aceita");}
catch(InvalidDataException) {}
foreach(bool tee in new[]{true,false})
{
    var grid=new Sketchbook();
    var east=Line(new Point(-100,0),new Point(100,0));
    Require(grid.Commit(grid.Propose(local,east,out _)),"Eixo principal");
    Require(grid.SnapToRoad(new Point(0,1),2,out var projected) && projected.Length<1e-7,"Ímã sobre eixo");
    long passageId=grid[0].NodeIds[1];
    var north=Line(tee?projected:new Point(0,-100),new Point(0,100));
    var junction=grid.Propose(local,north,out _);
    Require(junction!=null && junction.Junctions.Count==1 &&
        junction.Junctions[0].Count==(tee?3:4) && grid.Count==1,"Prévia isolada de T e X");
    Require(grid.FindAxis(new Point(15,5),1,true,out var foot)==grid[0] &&
        (foot-new Point(15,0)).Length<1e-6 && !grid.SnapToRoad(new Point(15,5),1,out _),"Realce sem captura");
    Require(grid.Count==1 && grid.Commit(junction),"Encontro em nível");
    long node=grid[0].EndId;
    Require(node==passageId,"B-08 · promover a passagem sem trocar o ID");
    Require(grid.Count==(tee?3:4) && grid.Degree(node)==grid.Count,"Braços em nó único");
    var saved=grid.Save();
    Require(Sketchbook.Open(saved).Degree(node)==grid.Count,"Reabrir junção");
    grid.Undo();
    Require(grid.Count==1 && grid[0].Path==east,"Restaurar eixo original");
    grid.Redo();
    Require(saved.SequenceEqual(grid.Save()),"Refazer cortes em conjunto");
}

var triangle=new Sketchbook();
var corner=new Point(180,0);
var top=new Point(180,85);
foreach(var side in new[]{Line(origin,corner),Line(corner,top),Line(top,origin)})
    Require(triangle.Commit(triangle.Propose(local,side,out _)),"Fechar triângulo");
Require(JunctionLayout.TryPlan(new[]{triangle[0],triangle[1],triangle[2]},out var layout,out _) &&
    layout.Trim(triangle[0].Id,true)>layout.Trim(triangle[0].Id,false),"Recorte maior na ponta aguda");
Require(triangle.Propose(local,Line(new Point(175,-50),new Point(175,50)),out _)==null &&
    triangle.Count==3,"Recusar recortes sem espaço");

var curved=new Sketchbook();
Require(Alignment.TryCreate(origin,curve.Control,elbow,12,out var flat,out _) &&
    curved.Commit(curved.Propose(local,flat,out _)),"Aceitar curva em nível");
var middle=flat.At(.5);
Require(curved.Commit(curved.Propose(local,Line(middle,middle+new Point(0,100)),out _)) &&
    curved.Degree(curved[0].EndId)==3 && (curved[0].Path.At(.5)-flat.At(.25)).Length<1e-6,
    "T preserva o eixo curvo");
var parallels=new Sketchbook();
Require(parallels.Commit(parallels.Propose(local,Line(origin,new Point(120,0)),out _)),"Referência de paralelas");
var beforeConflict=parallels.Save();
Require(parallels.Propose(local,Line(new Point(100,11),new Point(20,11)),out _)==null &&
    parallels.Save().SequenceEqual(beforeConflict),"B-05 · recusar sobreposição em sentido inverso");
Require(parallels.Commit(parallels.Propose(local,Line(new Point(20,12),new Point(100,12)),out _)),
    "B-05 · aceitar contato de bordas");
Require(parallels.Move(parallels[1].EndId,new Point(100,10),out _)==null,"Recusar invasão no arraste");
var curvedConflict=new Sketchbook();
Require(curvedConflict.Commit(curvedConflict.Propose(local,Line(origin,new Point(120,0)),out _)),"Base reta");
Require(Alignment.TryCreate(new Point(0,24),new Point(60,-4),new Point(120,24),12,
    out var bow,out _),"Arco sem cruzar eixo");
var original=curvedConflict.Save();
Require(curvedConflict.Propose(local,bow,out _,out var invasion)==null && invasion.HasValue &&
    invasion.Value.Location.Z>3.9 && invasion.Value.Location.Z<6.01 &&
    original.SequenceEqual(curvedConflict.Save()),"B-05 · localizar invasão de borda curva");
Require(Alignment.TryCreate(new Point(0,26),new Point(60,0),new Point(120,26),12,
    out var clearArc,out _) && curvedConflict.Commit(curvedConflict.Propose(local,clearArc,out _)),
    "B-05 · aceitar curva com folga");
Console.WriteLine("U02/U03, junções e paralelas · verificações concluídas");

JunctionChecks.Run();
// Relógio do HUD: avança pelo tempo real × velocidade, pausa e limita saltos por quadro.
var clock=new SimulationClock(new DateTime(2026,1,1,8,0,0));
clock.Advance(.2);
Require(Math.Abs((clock.Now-new DateTime(2026,1,1,8,0,0)).TotalMinutes-.2)<1e-9,"Relógio 1×");
clock.SetSpeed(3);clock.Advance(.2);
Require(Math.Abs((clock.Now-new DateTime(2026,1,1,8,0,0)).TotalMinutes-.8)<1e-9,"Relógio 3×");
var paused=clock.Now;clock.SetSpeed(0);clock.Advance(5);
Require(clock.Now==paused,"Relógio pausado");
clock.SetSpeed(1);clock.Advance(3600);
Require(Math.Abs((clock.Now-paused).TotalMinutes-.25)<1e-9,"Relógio limita salto por quadro");
try{clock.SetSpeed(7);throw new Exception("Velocidade inválida aceita");}catch(ArgumentOutOfRangeException){}
Console.WriteLine("Relógio do HUD: 1×, 3×, pausa, limite por quadro e velocidade inválida recusada");
SpatialChecks.Run();
TerrainChecks.Run();
LotPolygonChecks.Run();
LotBookChecks.Run();
NetworkDeltaChecks.Run();
TerritorialChecks.Run();
BuildableAreaChecks.Run();
TerritorySnapshotChecks.Run();
