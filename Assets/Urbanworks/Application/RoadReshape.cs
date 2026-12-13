using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public Change Reshape(long roadId,Point control,out string error)
            =>Reshape(roadId,control,out error,out _);

        // Edição não destrutiva da curva: pontas, perfil, greide e IDs das pontas
        // permanecem. Só a alça quadrática muda, o mesmo dado que o UWR1 já grava.
        // Como no arraste de pontas, a edição não cria cruzamentos novos.
        public Change Reshape(long roadId,Point control,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            error="Via indisponível";
            if(!control.Finite || !slots.TryGetValue(roadId,out int slot))return null;
            var road=roads[slot];
            var old=road.Path;
            if((control-old.Control).Length<1e-6){error="";return null;}
            if(!Alignment.TryCreate(old.Start,control,old.End,old.Width,old.Grade,out var path,out error))return null;
            long next=nextNode;
            var ids=Allocate(path,road.StartId,road.EndId,ref next,road);
            var shaped=new PhysicalRoad(road.Id,road.ProfileId,path,ids);
            if(Overlap(road.StartId,shaped.Outward(road.StartId),out long startConflict,road.Id))
            {
                error="Saída já ocupada";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,old.Start,
                    road.StartId,road.Id,startConflict);
                return null;
            }
            if(Overlap(road.EndId,shaped.Outward(road.EndId),out long endConflict,road.Id))
            {
                error="Saída já ocupada";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,old.End,
                    road.EndId,road.Id,endConflict);
                return null;
            }
            foreach(var other in roads)
                if(other.Id!=road.Id && NewContact(shaped,other,out var contact))
                {
                    error="A curva criaria outro cruzamento";
                    diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.UnintendedCrossing,contact,0,
                        road.Id,other.Id);
                    return null;
                }
            return CheckedChange(new[]{road},new[]{shaped},next,out error,0,out diagnostic);
        }

        public Change Straighten(long roadId,out string error)
        {
            var road=Road(roadId);
            if(road==null){error="Via indisponível";return null;}
            return Reshape(roadId,(road.Path.Start+road.Path.End)*.5,out error);
        }
    }
}
