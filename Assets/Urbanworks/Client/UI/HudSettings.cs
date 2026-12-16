using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Urbanworks.Client
{
    // Menu de Configurações do hub: salvar e abrir a cidade (UWR1 pelo NetworkFile, o
    // mesmo caminho do menu do editor), idioma persistido e gráficos (em breve).
    // Abre só por clique. Antes de abrir outra cidade com alterações não salvas, pede
    // confirmação num modal curto. "Não salvo" = revisão do Sketchbook diferente da
    // revisão do último salvamento ou abertura (nenhum indicador visível novo).
    public sealed partial class SketchView
    {
        private const string LanguageKey="Urbanworks.Language";
        private bool settingsOpen,modalOpen;
        private long savedRevision;
        private float feedbackUntil=-1;
        private VisualElement settingsMenu,modal;
        private Action modalConfirm;

        private bool Unsaved=>book.Revision!=savedRevision;

        private void LoadLanguage()=>portuguese=PlayerPrefs.GetString(LanguageKey,"en")=="pt";

        private void SetLanguage(bool pt)
        {
            if(portuguese==pt)return;
            portuguese=pt;
            PlayerPrefs.SetString(LanguageKey,pt?"pt":"en");
            PlayerPrefs.Save();
            noteRevision=-1;
            bool keepMenu=settingsOpen;
            BuildHud();
            settingsOpen=keepMenu;
        }

        private void BuildSettings()
        {
            settingsMenu=Q("settingsMenu");
            settingsMenu.Clear();
            string blocked=L("Finish the current tool first","Encerre a ferramenta atual primeiro");
            Row("save",L("Save city","Salvar cidade"),SaveFromHud,()=>CanTransfer,blocked);
            Row("folder",L("Open city","Abrir cidade"),OpenFromHud,()=>CanTransfer,blocked);
            var language=Row("language",L("Language","Idioma"),null,null,null);
            var pick=new VisualElement{pickingMode=PickingMode.Ignore};
            pick.AddToClassList("row");
            language.Add(pick);
            Command(pick,null,"PT",()=>SetLanguage(true),()=>portuguese).focusable=false;
            Command(pick,null,"EN",()=>SetLanguage(false),()=>!portuguese).focusable=false;
            var graphics=Row("monitor",L("Graphics","Gráficos"),null,()=>false,null);
            Text(graphics,L("soon","em breve")).AddToClassList("soon");
            Fade(settingsMenu,false);

            modal=Q("modal");
            modal.Clear();
            Fade(modal,false);

            VisualElement Row(string icon,string title,Action action,Func<bool> available,string reason)
            {
                var row=new VisualElement{name="setting-"+icon,focusable=false};
                row.AddToClassList("menu-row");
                settingsMenu.Add(row);
                Glyph(row,icon);
                Text(row,title);
                var spacer=new VisualElement{pickingMode=PickingMode.Ignore};
                spacer.AddToClassList("spacer");
                row.Add(spacer);
                if(available!=null)refresh.Add(()=>row.EnableInClassList("off",!available()));
                if(action==null)return row;
                void Run()
                {
                    if(available!=null && !available()){if(reason!=null)Feedback(reason);return;}
                    action();
                }
                row.RegisterCallback<ClickEvent>(e=>{if(e.button==0){Run();e.StopPropagation();}});
                row.RegisterCallback<KeyDownEvent>(e=>{
                    if(e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter || e.keyCode==KeyCode.Space){Run();e.StopPropagation();}
                });
                if(reason!=null)row.RegisterCallback<PointerEnterEvent>(_=>{if(!available())ShowPopup(row,reason);});
                row.RegisterCallback<PointerLeaveEvent>(_=>{if(popupSource==row)Fade(popup,false);});
                return row;
            }
        }

        private void SyncSettings()
        {
            if(settingsMenu==null)return;
            settingsOrb.Root.EnableInClassList("active",settingsOpen);
            if(settingsMenu.ClassListContains("shown")!=settingsOpen)
            {
                Fade(settingsMenu,settingsOpen);
                foreach(var e in settingsMenu.Query<VisualElement>().ToList())
                    if(e.ClassListContains("menu-row") || e.ClassListContains("command"))e.focusable=settingsOpen;
            }
            if(modal.ClassListContains("shown")!=modalOpen)Fade(modal,modalOpen);
        }

        private void TickSettings(float now)
        {
            if(feedbackUntil>0 && now>feedbackUntil)
            {
                feedbackUntil=-1;
                if(popupSource==settingsOrb.Root)Fade(popup,false);
            }
        }

        // Confirmação ou erro no popup existente, junto ao orb de configurações.
        private void Feedback(string text,float seconds=3.5f)
        {
            ShowPopup(settingsOrb.Root,text);
            feedbackUntil=Time.unscaledTime+seconds;
        }

        private void SaveFromHud()
        {
            if(!CanTransfer){Feedback(L("Finish the current tool first","Encerre a ferramenta atual primeiro"));return;}
            string path=NetworkFile.PickPath!=null?NetworkFile.PickPath(true):NetworkFile.DefaultPath;
            if(string.IsNullOrEmpty(path))return;
            try
            {
                NetworkFile.WriteAtomic(path,SaveNetwork());
                settingsOpen=false;
                Feedback(L("City saved · ","Cidade salva · ")+Path.GetFileName(path));
            }
            catch(Exception e){Feedback(L("Could not save: ","Não foi possível salvar: ")+e.Message,6);}
        }

        private void OpenFromHud()
        {
            if(!CanTransfer){Feedback(L("Finish the current tool first","Encerre a ferramenta atual primeiro"));return;}
            if(Unsaved)
            {
                AskModal(L("The current city has unsaved changes. Open another one anyway?",
                    "A cidade atual tem alterações não salvas. Abrir outra mesmo assim?"),L("Open","Abrir"),PickAndOpen);
                return;
            }
            PickAndOpen();
        }

        private void PickAndOpen()
        {
            string path=NetworkFile.PickPath!=null?NetworkFile.PickPath(false):NetworkFile.DefaultPath;
            if(string.IsNullOrEmpty(path))return;
            if(!File.Exists(path)){Feedback(L("No saved city at ","Nenhuma cidade salva em ")+path,6);return;}
            try
            {
                OpenNetwork(NetworkFile.ReadChecked(path));
                settingsOpen=false;
                Feedback(L("City opened · ","Cidade aberta · ")+Path.GetFileName(path));
            }
            catch(Exception e){Feedback(L("Could not open: ","Não foi possível abrir: ")+e.Message,6);}
        }

        private void AskModal(string question,string confirm,Action onConfirm)
        {
            modal.Clear();
            var text=Text(modal,question);
            text.AddToClassList("modal-text");
            var actions=new VisualElement{pickingMode=PickingMode.Ignore};
            actions.AddToClassList("modal-actions");
            modal.Add(actions);
            Command(actions,null,L("Cancel","Cancelar"),CancelModal);
            Command(actions,null,confirm,()=>{var next=modalConfirm;CancelModal();next?.Invoke();});
            modalConfirm=onConfirm;
            modalOpen=true;
            settingsOpen=false;
        }

        private void CancelModal()
        {
            modalOpen=false;
            modalConfirm=null;
        }
    }
}
