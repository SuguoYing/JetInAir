using UnityEngine;
using UnityEngine.UI;
namespace JetInAir
{
    /// <summary>
    /// 主菜单UI控制器
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI引用")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Slider loadingTimeSlider;
        [SerializeField] private Toggle useLoadingToggle;
        
        void Start()
        {
            InitializeUI();
            
            // 订阅场景加载完成事件
            SceneLoadManager.Instance.OnLoadComplete.AddListener(OnSceneLoadComplete);
        }
        
        private void InitializeUI()
        {
            if (startButton != null)
                startButton.onClick.AddListener(OnStartButtonClick);
            
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitButtonClick);
            
            if (loadingTimeSlider != null)
            {
                loadingTimeSlider.minValue = 0.5f;
                loadingTimeSlider.maxValue = 5f;
                loadingTimeSlider.value = 2f;
            }
        }
        
        private void OnStartButtonClick()
        {
            // 设置一些过渡数据
            var gameData = new { playerName = "Player1", difficulty = "Normal" };
            SceneLoadManager.SetTransitionData(gameData);
            
            // 开始加载游戏场景
            bool useLoading = useLoadingToggle != null ? useLoadingToggle.isOn : true;
            float minLoadingTime = loadingTimeSlider != null ? loadingTimeSlider.value : 1f;
            
            SceneLoadManager.Instance.LoadGameScene(useLoading, minLoadingTime);
            
            // 禁用按钮防止重复点击
            if (startButton != null)
                startButton.interactable = false;
        }
        
        private void OnQuitButtonClick()
        {
            Application.Quit();
            
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
        
        private void OnSceneLoadComplete(string sceneName)
        {
            Debug.Log($"MainMenu: Scene {sceneName} loaded successfully");
            
            // 重新启用按钮（如果还在主菜单场景）
            if (startButton != null && SceneLoadManager.Instance.CurrentSceneName == "MainMenu")
            {
                startButton.interactable = true;
            }
        }
        
        void OnDestroy()
        {
            if (SceneLoadManager.Instance != null)
            {
                SceneLoadManager.Instance.OnLoadComplete.RemoveListener(OnSceneLoadComplete);
            }
        }
    }
}