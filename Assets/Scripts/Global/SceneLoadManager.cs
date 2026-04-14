using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
namespace JetInAir
{
    /// <summary>
    /// 场景加载事件
    /// </summary>
    [Serializable]
    public class SceneLoadEvent : UnityEvent<string> { }
    
    /// <summary>
    /// 场景加载参数
    /// </summary>
    public  class SceneLoadParameter
    {
        public string sceneName;
        public bool useLoadingScene = true;
        public float minLoadingTime = 1f; // 最小加载显示时间（秒）
        public LoadSceneMode loadMode = LoadSceneMode.Single;
        public object userData; // 用户自定义数据
    
        public SceneLoadParameter(string sceneName, bool useLoadingScene = true, float minLoadingTime = 1f)
        {
            this.sceneName = sceneName;
            this.useLoadingScene = useLoadingScene;
            this.minLoadingTime = minLoadingTime;
        }
    }
    
    public sealed class SceneLoadManager:PersistentSingleton<SceneLoadManager>
    {
        [Header("场景配置")]
        [SerializeField] private string loadingSceneName = "LoadingScene";
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string gameSceneName = "GameScene";
    
        [Header("加载设置")]
        [SerializeField] private float defaultMinLoadingTime = 1f;
        [SerializeField] private bool showDebugInfo = true;
    
        [Header("事件")]
        public SceneLoadEvent OnLoadStart = new SceneLoadEvent();
        public SceneLoadEvent OnLoadComplete = new SceneLoadEvent();
        public UnityEvent<float> OnLoadProgress = new UnityEvent<float>();
        
        // 加载状态
        private bool isLoading = false;
        private string currentSceneName;
        private string targetSceneName;
        private AsyncOperation currentAsyncOperation;
        private Coroutine currentLoadCoroutine;
    
        // 加载数据传递
        private static object sceneTransitionData;
    
        public bool IsLoading => isLoading;
        public string CurrentSceneName => currentSceneName;
        public string TargetSceneName => targetSceneName;
        public float LoadProgress => currentAsyncOperation?.progress ?? 0f;

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }
        private void Initialize()
        {
            currentSceneName = SceneManager.GetActiveScene().name;
        }
         /// <summary>
    /// 加载主菜单场景
    /// </summary>
    public void LoadMainMenu(bool useLoadingScene = true, float minLoadingTime = -1f)
    {
        var parameter = new SceneLoadParameter(mainMenuSceneName, useLoadingScene, 
            minLoadingTime >= 0 ? minLoadingTime : defaultMinLoadingTime);
        LoadScene(parameter);
    }
    
    /// <summary>
    /// 加载游戏场景
    /// </summary>
    public void LoadGameScene(bool useLoadingScene = true, float minLoadingTime = -1f)
    {
        var parameter = new SceneLoadParameter(gameSceneName, useLoadingScene, 
            minLoadingTime >= 0 ? minLoadingTime : defaultMinLoadingTime);
        LoadScene(parameter);
    }
    
    /// <summary>
    /// 加载场景
    /// </summary>
    public void LoadScene(string sceneName, bool useLoadingScene = true, float minLoadingTime = -1f)
    {
        var parameter = new SceneLoadParameter(sceneName, useLoadingScene, 
            minLoadingTime >= 0 ? minLoadingTime : defaultMinLoadingTime);
        LoadScene(parameter);
    }
    
    /// <summary>
    /// 加载场景（使用参数）
    /// </summary>
    public void LoadScene(SceneLoadParameter parameter)
    {
        if (isLoading)
        {
            Debug.LogWarning($"SceneLoadManager: Already loading scene, current target: {targetSceneName}");
            return;
        }
        
        if (string.IsNullOrEmpty(parameter.sceneName))
        {
            Debug.LogError("SceneLoadManager: Scene name is null or empty");
            return;
        }
        
        // 检查场景是否存在
        if (!SceneExists(parameter.sceneName))
        {
            Debug.LogError($"SceneLoadManager: Scene '{parameter.sceneName}' does not exist in build settings");
            return;
        }
        
        targetSceneName = parameter.sceneName;
        
        if (parameter.useLoadingScene)
        {
            // 使用加载场景过渡
            if (currentLoadCoroutine != null)
                StopCoroutine(currentLoadCoroutine);
            
            currentLoadCoroutine = StartCoroutine(LoadSceneWithLoading(parameter));
        }
        else
        {
            // 直接加载场景
            if (currentLoadCoroutine != null)
                StopCoroutine(currentLoadCoroutine);
            
            currentLoadCoroutine = StartCoroutine(LoadSceneDirectly(parameter));
        }
    }
    
    /// <summary>
    /// 重新加载当前场景
    /// </summary>
    public void ReloadCurrentScene(bool useLoadingScene = true, float minLoadingTime = -1f)
    {
        var parameter = new SceneLoadParameter(currentSceneName, useLoadingScene, 
            minLoadingTime >= 0 ? minLoadingTime : defaultMinLoadingTime);
        LoadScene(parameter);
    }
    
    /// <summary>
    /// 设置场景过渡数据
    /// </summary>
    public static void SetTransitionData(object data)
    {
        sceneTransitionData = data;
    }
    
    /// <summary>
    /// 获取场景过渡数据
    /// </summary>
    public static T GetTransitionData<T>()
    {
        if (sceneTransitionData is T)
        {
            return (T)sceneTransitionData;
        }
        return default(T);
    }
    
    /// <summary>
    /// 清除场景过渡数据
    /// </summary>
    public static void ClearTransitionData()
    {
        sceneTransitionData = null;
    }
    
    /// <summary>
    /// 通过加载场景过渡加载目标场景
    /// </summary>
    private IEnumerator LoadSceneWithLoading(SceneLoadParameter parameter)
    {
        isLoading = true;
        OnLoadStart?.Invoke(parameter.sceneName);
        
        // 第一步：加载加载场景
        var loadLoadingOp = SceneManager.LoadSceneAsync(loadingSceneName, LoadSceneMode.Single);
        loadLoadingOp.allowSceneActivation = true;
        
        while (!loadLoadingOp.isDone)
        {
            yield return null;
        }
        
        // 等待一帧确保加载场景已完全激活
        yield return null;
        
        // 第二步：在加载场景中异步加载目标场景
        currentAsyncOperation = SceneManager.LoadSceneAsync(parameter.sceneName, parameter.loadMode);
        currentAsyncOperation.allowSceneActivation = false;
        
        float timer = 0f;
        bool minTimeReached = false;
        
        // 等待加载完成并满足最小显示时间
        while (!currentAsyncOperation.isDone || timer < parameter.minLoadingTime)
        {
            timer += Time.deltaTime;
            
            // 更新进度（0-0.9范围，因为allowSceneActivation=false）
            float progress = Mathf.Clamp01(currentAsyncOperation.progress / 0.9f);
            OnLoadProgress?.Invoke(progress);
            
            // 检查是否达到最小显示时间
            if (timer >= parameter.minLoadingTime && !minTimeReached)
            {
                minTimeReached = true;
                currentAsyncOperation.allowSceneActivation = true;
            }
            
            yield return null;
        }
        
        CompleteLoad(parameter.sceneName);
    }
    
    /// <summary>
    /// 直接加载场景（无加载场景过渡）
    /// </summary>
    private IEnumerator LoadSceneDirectly(SceneLoadParameter parameter)
    {
        isLoading = true;
        OnLoadStart?.Invoke(parameter.sceneName);
        
        currentAsyncOperation = SceneManager.LoadSceneAsync(parameter.sceneName, parameter.loadMode);
        currentAsyncOperation.allowSceneActivation = true;
        
        while (!currentAsyncOperation.isDone)
        {
            float progress = Mathf.Clamp01(currentAsyncOperation.progress / 0.9f);
            OnLoadProgress?.Invoke(progress);
            yield return null;
        }
        
        CompleteLoad(parameter.sceneName);
    }
    
    /// <summary>
    /// 完成加载
    /// </summary>
    private void CompleteLoad(string sceneName)
    {
        currentSceneName = sceneName;
        isLoading = false;
        currentAsyncOperation = null;
        currentLoadCoroutine = null;
        
        OnLoadComplete?.Invoke(sceneName);
        
        if (showDebugInfo)
        {
            Debug.Log($"SceneLoadManager: Successfully loaded scene '{sceneName}'");
        }
    }
    
    /// <summary>
    /// 检查场景是否存在于构建设置中
    /// </summary>
    private bool SceneExists(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string scene = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            
            if (scene == sceneName)
                return true;
        }
        return false;
    }
    
    /// <summary>
    /// 获取所有可用场景名称
    /// </summary>
    public List<string> GetAvailableSceneNames()
    {
        List<string> sceneNames = new List<string>();
        
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            sceneNames.Add(sceneName);
        }
        
        return sceneNames;
    }
    
    /// <summary>
    /// 取消当前加载
    /// </summary>
    public void CancelLoad()
    {
        if (isLoading && currentLoadCoroutine != null)
        {
            StopCoroutine(currentLoadCoroutine);
            isLoading = false;
            currentAsyncOperation = null;
            currentLoadCoroutine = null;
            
            Debug.Log("SceneLoadManager: Load cancelled");
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 50, 300, 200));
        GUILayout.Label("=== Scene Load Manager ===");
        GUILayout.Label($"Current Scene: {currentSceneName}");
        GUILayout.Label($"Is Loading: {isLoading}");
        
        if (isLoading)
        {
            GUILayout.Label($"Target Scene: {targetSceneName}");
            GUILayout.Label($"Progress: {LoadProgress:P0}");
        }
        
        GUILayout.Space(10);
        GUILayout.Label("Available Scenes:");
        foreach (var sceneName in GetAvailableSceneNames())
        {
            GUILayout.Label($"  - {sceneName}");
        }
        
        GUILayout.EndArea();
    }
    }
}