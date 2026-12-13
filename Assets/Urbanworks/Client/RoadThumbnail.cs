using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private readonly string[] families={"","Local","Collector","Arterial","Highway"};
        private int family,lastProfile=-1;
        private VisualElement[] cards,quick;
        private Label catalogError;

        private string CardName(Profile p)=>p.id switch
        {
            "alley"=>L("Alley","Beco"),
            "suburban-street"=>L("Suburban","Suburbana"),
            "local-mao-dupla"=>"Local",
            "tree-lined-local"=>L("Tree-lined","Arborizada"),
            "shared-street"=>L("Shared","Partilhada"),
            "bike-collector"=>L("Cycleway","Ciclovia"),
            "main-street"=>L("Main St.","Comercial"),
            "one-way-collector"=>L("One-way","Mão única"),
            "four-lane-arterial"=>L("4 lanes","4 faixas"),
            "five-lane-stroad"=>L("5 lanes","5 faixas"),
            "avenida-canteiro"=>L("Divided","Canteiro"),
            "transit-avenue"=>L("Transit","Corredor"),
            "grand-boulevard"=>L("Boulevard","Bulevar"),
            "one-way-arterial"=>L("One-way art.","Arterial 1→"),
            "urban-expressway"=>L("Express","Expressa"),
            "two-lane-highway"=>L("Highway","Rodovia"),
            "interstate-freeway"=>L("Interstate","Interestadual"),
            _=>NameOf(p)
        };

        private string ProfileInfo(Profile p)
        {
            var counts=new Dictionary<string,int>();
            int forward=0,backward=0;
            foreach(var b in p.elements)
            {
                counts.TryGetValue(b.kind,out int n);counts[b.kind]=n+1;
                if(b.kind=="TravelLane"){if(b.direction=="Backward")backward++;else forward++;}
            }
            string info=NameOf(p)+"   ·   "+Meters(p.width)+"\n"+L("Travel lanes","Faixas")+
                "   "+forward+" →   "+backward+" ←";
            foreach(var item in counts)if(item.Key!="TravelLane")info+="\n"+item.Value+" × "+BandName(item.Key);
            info+="\n"+L("Lot access","Acesso a lotes")+"   "+(!p.lotAccess?L("Restricted","Restrito"):
                L("Not specified","Não especificado"));
            if(ringTool)
            {
                if(Roundabout.TryFromProfile(p.id,p.elements,ringSpec.Radius,out var r,out var reason))
                    info+="\n"+L("Ring","Anel")+"   "+r.Lanes+" × "+Meters(r.LaneWidth);
                else info+="\n"+LocalMessage(reason);
            }
            return info;
        }

        private void ChooseForTool(int index)
        {
            if(ringTool && !Roundabout.TryFromProfile(profiles[index].id,profiles[index].elements,ringSpec.Radius,out _,out var reason))
            {catalogOpen=true;catalogError.text=LocalMessage(reason);return;}
            Choose(index);
            catalogError.text="";
            if(ringTool)ApplyRingProfile(index);
            else if(!drawing && selected.IsEmpty)BeginRoadMode(curve);
        }

        private void BuildCatalog()
        {
            lastProfile=-1;
            string[] names={L("All","Todas"),L("Local","Locais"),L("Collectors","Coletoras"),
                L("Arterials","Arteriais"),L("Expressways","Expressas")};
            for(int i=0;i<families.Length;i++)
            {
                int k=i;
                Command(Q("tabs"),null,names[i],()=>family=k,()=>family==k);
            }
            catalogError=Q("drawer").Q<Label>("catalog-error")??Text(Q("drawer"),"");
            catalogError.name="catalog-error";
            Command(Q("recent"),"plus",L("Road catalog","Catálogo de vias"),()=>{catalogOpen=!catalogOpen;catalogError.text="";},()=>catalogOpen);
            VisualElement Thumbnail(VisualElement parent,int index,bool small)
            {
                var p=profiles[index];
                var button=Command(parent,null,null,()=>ChooseForTool(index),()=>profile==index);
                button.name=(small?"quick-":"card-")+p.id;
                button.AddToClassList(small?"shortcut":"card");
                var image=new VisualElement{pickingMode=PickingMode.Ignore};
                image.style.backgroundImage=Background.FromVectorImage(Vector("Profiles/"+p.id));
                image.AddToClassList("thumb");button.Add(image);
                if(!small)
                {
                    Text(button,CardName(p)).AddToClassList("shortname");
                    Text(button,Meters(p.width)).AddToClassList("badge");
                }
                button.RegisterCallback<PointerEnterEvent>(_=>ShowPopup(button,ProfileInfo(p)));
                return button;
            }
            cards=new VisualElement[profiles.Length];quick=new VisualElement[profiles.Length];
            for(int i=0;i<profiles.Length;i++)
            {
                cards[i]=Thumbnail(Q("cards"),i,false);
                quick[i]=Thumbnail(Q("recent"),i,true);
            }
        }

        private void SyncCatalog()
        {
            if(lastProfile!=profile)
            {
                lastProfile=profile;
                for(int i=0;i<profiles.Length;i++)Visible(quick[i],shortcuts.Contains(i) || i==profile);
            }
            if(!catalogOpen)return;
            Visible(catalogError,!string.IsNullOrEmpty(catalogError.text));
            int count=0;
            for(int i=0;i<profiles.Length;i++)
            {
                bool matchFamily=family==0 || profiles[i].family==families[family];
                Visible(cards[i],matchFamily);
                if(matchFamily)count++;
            }
            Q("cards").style.width=Math.Min(6,count)*128;
        }
    }
}
