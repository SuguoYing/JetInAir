using UnityEngine;

namespace JetInAir
{
    public class LoadingController:MonoBehaviour
    {
        [Header("UI引用")]
        [SerializeField] private UnityEngine.UI.Slider progressBar;
        [SerializeField] private UnityEngine.UI.Text progressText;
        [SerializeField] private UnityEngine.UI.Text loadingText;
        [SerializeField] private GameObject loadingPanel;
        
        [Header("加载提示")]
        [SerializeField] private string[] loadingTips = 
        {
            "提示：探索每一个角落可能会有意外发现！",
            "提示：记得经常保存你的游戏进度",
            "提示：尝试与所有NPC对话获取线索",
            "提示：注意管理你的资源和物品"
        };
        
        [Header("动画设置")]
        [SerializeField] private float textAnimationSpeed = 0.5f;
        [SerializeField] private float tipChangeInterval = 3f;
        
        private int dotCount = 0;
        private float textTimer = 0f;
        private float tipTimer = 0f;
        private int currentTipIndex = 0;
        
        void Start()
        {
            Initialize();
            ShowRandomTip();
        }
        
        void Update()
        {
            UpdateProgressDisplay();
            UpdateLoadingTextAnimation();
            UpdateTips();
        }
        
        private void Initialize()
        {
            // 订阅加载事件
            SceneLoadManager.Instance.OnLoadProgress.AddListener(OnLoadProgress);
            
            // 初始化UI
            if (progressBar != null)
                progressBar.value = 0f;
            
            if (progressText != null)
                progressText.text = "0%";
            
            if (loadingText != null)
                loadingText.text = "加载中";
        }
        
        private void OnLoadProgress(float progress)
        {
            // 更新进度条
            if (progressBar != null)
                progressBar.value = progress;
            
            // 更新进度文本
            if (progressText != null)
                progressText.text = $"{(progress * 100):F0}%";
            
            // 加载完成时自动隐藏（进度为1时）
            if (progress >= 1f && loadingPanel != null)
            {
                loadingPanel.SetActive(false);
            }
        }
        
        private void UpdateProgressDisplay()
        {
            // 直接从SceneLoadManager获取进度
            float progress = SceneLoadManager.Instance.LoadProgress;
            
            if (progressBar != null)
                progressBar.value = progress;
            
            if (progressText != null)
                progressText.text = $"{(progress * 100):F0}%";
        }
        
        private void UpdateLoadingTextAnimation()
        {
            textTimer += Time.deltaTime;
            
            if (textTimer >= textAnimationSpeed)
            {
                textTimer = 0f;
                dotCount = (dotCount + 1) % 4;
                
                if (loadingText != null)
                {
                    string dots = new string('.', dotCount);
                    loadingText.text = $"加载中{dots}";
                }
            }
        }
        
        private void UpdateTips()
        {
            tipTimer += Time.deltaTime;
            
            if (tipTimer >= tipChangeInterval && loadingTips.Length > 0)
            {
                tipTimer = 0f;
                ShowRandomTip();
            }
        }
        
        private void ShowRandomTip()
        {
            if (loadingTips.Length == 0) return;
            
            // 确保不重复显示相同的提示
            int newIndex;
            do
            {
                newIndex = UnityEngine.Random.Range(0, loadingTips.Length);
            } while (newIndex == currentTipIndex && loadingTips.Length > 1);
            
            currentTipIndex = newIndex;
            
            // 在实际项目中，这里可以更新提示文本UI
            // Debug.Log($"Loading Tip: {loadingTips[currentTipIndex]}");
        }

        private void OnDestroy()
        {
            // 取消订阅事件
            if (SceneLoadManager.Instance != null)
            {
                SceneLoadManager.Instance.OnLoadProgress.RemoveListener(OnLoadProgress);
            }
        }
    }
}