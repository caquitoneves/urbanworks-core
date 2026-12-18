using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private static readonly string[] SurveyPanels=
            {"drawer","details","notice","hint","modal","settingsMenu","RoadHoverPopup"};
        private readonly List<Rect> surveyOccluders=new List<Rect>();

        private void BeginSurveyOcclusion()
        {
            surveyOccluders.Clear();
            if(hud?.panel==null)return;
            var origin=RuntimePanelUtils.ScreenToPanel(hud.panel,Vector2.zero);
            var panelSpan=RuntimePanelUtils.ScreenToPanel(hud.panel,new Vector2(Screen.width,Screen.height))-origin;
            if(panelSpan.x<=0 || panelSpan.y<=0)return;
            var scale=new Vector2(Screen.width/panelSpan.x,Screen.height/panelSpan.y);
            if(lotMode)
            {
                Add(lotStatus);Add(lotTools);Add(lotCatalog);Add(lotReview);Add(lotDefinitionPanel);Add(lotRowHint);
            }
            foreach(string name in SurveyPanels)Add(hud.Q(name));

            void Add(VisualElement element)
            {
                if(element==null || element.resolvedStyle.display==DisplayStyle.None ||
                    element.resolvedStyle.opacity<=.04f)return;
                var rect=element.worldBound;
                if(!(rect.width>0 && rect.height>0))return;
                var min=Vector2.Scale(rect.min-origin,scale);
                var max=Vector2.Scale(rect.max-origin,scale);
                surveyOccluders.Add(Rect.MinMaxRect(min.x,min.y,max.x,max.y));
            }
        }

        private bool SurveyCovered(Rect rect)
        {
            foreach(var panel in surveyOccluders)
                if(rect.Overlaps(panel))return true;
            return false;
        }

        private void SurveyLine(Vector2 start,Vector2 end,Color color,float width,bool dashed,
            Texture2D texture,int firstPanel=0)
        {
            var delta=end-start;
            float length=delta.magnitude;
            if(!(length>.01f && length<100000))return;
            for(int i=firstPanel;i<surveyOccluders.Count;i++)
            {
                var panel=surveyOccluders[i];
                panel.min-=Vector2.one*(width*.5f);
                panel.max+=Vector2.one*(width*.5f);
                float entry=0,exit=1;
                if(!ClipAxis(start.x,delta.x,panel.xMin,panel.xMax,ref entry,ref exit) ||
                    !ClipAxis(start.y,delta.y,panel.yMin,panel.yMax,ref entry,ref exit))continue;
                if(entry>0)SurveyLine(start,start+delta*entry,color,width,dashed,texture,i+1);
                if(exit<1)SurveyLine(start+delta*exit,end,color,width,dashed,texture,i+1);
                return;
            }
            var matrix=GUI.matrix;
            var tint=GUI.color;
            GUI.color=color;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,start);
            if(dashed)
                for(float x=0;x<length;x+=11)
                    GUI.DrawTexture(new Rect(start.x+x,start.y-width*.5f,Mathf.Min(6,length-x),width),texture);
            else GUI.DrawTexture(new Rect(start.x,start.y-width*.5f,length,width),texture);
            GUI.matrix=matrix;
            GUI.color=tint;
        }

        private static bool ClipAxis(float start,float delta,float min,float max,ref float entry,ref float exit)
        {
            if(Mathf.Abs(delta)<.00001f)return start>=min && start<=max;
            float a=(min-start)/delta,b=(max-start)/delta;
            entry=Mathf.Max(entry,Mathf.Min(a,b));
            exit=Mathf.Min(exit,Mathf.Max(a,b));
            return entry<exit;
        }
    }
}
