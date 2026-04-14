using System;
using UnityEngine;
using UnityEngine.UI;
namespace JetInAir.UISystem
{
    public class UIMainMenuPanel:UIPanelBase
    {
        public MainMenuController mainMenuController;
        public Button startButton;        // 主菜单界面的开始游戏按钮控件引用
        public Button quitButton;         // 主菜单界面的退出游戏按钮控件引用
        public Button newGameButton;      // 新游戏按钮控件引用，用于创建新的游戏存档
        public Button loadGameButton;     // 读取游戏按钮控件引用，用于加载已有的游戏存档
        public Button optionsButton;      // 设置按钮控件引用，用于访问游戏选项和配置
        public Button creditsButton;      // 制作人员信息按钮控件引用，用于显示游戏开发团队信息
        public Button backButton;         // 返回按钮控件引用，用于返回到上一级菜单

        //注册事件
        public void OnEnable()
        {
            startButton.onClick.AddListener(OnStartGame);
        }
        //卸载事件
        public void OnDisable()
        {
            
        }

        public void OnStartGame()
        {
            
        }
    }
}