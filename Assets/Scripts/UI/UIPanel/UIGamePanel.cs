using System.Collections.Generic;
using JetInAir.Character;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

namespace JetInAir.UISystem
{
    public class UIGamePanel:UIPanelBase
    {
        public Image heatProgress;//积热条
        public Image skillProgress;//技能进度条
        public Image waveProgress;

        public List<Image> enemyIndicatePoints;
        public PlayerController playerController;
        public CanvasGroup playerCanvasGroup;

        public override void OnUpdate()
        {
            base.OnUpdate();
            //TODO:跟新enemyIndicatePoints的位置
        }
        
        //
        public void UpdateHeatProgress(float value)
        {

        }
        //
        public void UpdateSkillProgress()
        {
            
        }
        //
        public void UpdateWaveProgress()
        {
            
        }
        //
        public void UpdateSmallSkillProgress()
        {
            
        }
    }
}