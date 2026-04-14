using System;
using System.Collections.Generic;

namespace JetInAir.UISystem
{
    public enum UIPanelType
    {
        MainMenu,
        InGame,
        Pause,
        SelectMap,
    }

    public enum UIPanelRenderType
    {
        Static,
        Dynamic
    }

    public enum UIPanelSortType
    {
        Front,
        Middle,
        Back,
    }
    public sealed class UIManager:PersistentSingleton<UIManager>
    {
        
        public Dictionary<UIPanelType, UIPanelBase> panels = new();//所有的面板
        public Dictionary<UIPanelType, UIPanelBase> curScenePanel = new();//当前场景面板

        public void Initialize()
        { 
            
        }

        public void ShowPanel()
        {
            
        }
        public void HidePanel()
        {
            
        }
        private void Update()
        {
            foreach (var panelBase in curScenePanel)
            {
                panelBase.Value.OnUpdate();
            }
        }
    }
}