using System;
using System.Collections;
using System.Collections.Generic;
using JetInAir.Character;
using JetInAir.Data;
using JetInAir.Factory;
using UnityEngine;

namespace JetInAir.Wave
{
    public class WaveManager:MonoBehaviour
    {
        [Header("波次配置")]
        public List<EnemyWave> waves = new List<EnemyWave>();
        public bool infiniteWaves = false;
        public int maxWaves = 10;
        
        [Header("生成点设置")]
        public List<SpawnPoint> spawnPoints = new List<SpawnPoint>();
        public SpawnPointSelection spawnPointSelection = SpawnPointSelection.WeightedRandom;
        
        [Header("生成区域设置")]
        public Vector2 defaultSpawnAreaSize = new Vector2(3f, 2f);
        public float defaultSpawnMargin = 1f;
        public bool useScreenBounds = true;
        
        [Header("难度设置")]
        public float difficultyMultiplier = 1f;
        public AnimationCurve difficultyCurve = AnimationCurve.Linear(0, 1, 1, 2);
        public bool autoScaleDifficulty = true;
        
        [Header("波次状态")]
        [SerializeField] private int currentWaveIndex = 0;
        [SerializeField] private bool isWaveActive = false;
        [SerializeField] private int enemiesRemaining = 0;
        [SerializeField] private int enemiesKilledThisWave = 0;
        [SerializeField] private float waveTimer = 0f;
        
        [Header("调试设置")]
        public bool showDebugInfo = true;
        public bool showSpawnGizmos = true;
        public bool enableWaveSkip = true;
        
        // 事件
        public event Action<EnemyWave> OnWaveStart;
        public event Action<EnemyWave> OnWaveComplete;
        public event Action<EnemyWave> OnWaveFailed;
        public event Action<int, int> OnEnemyCountChanged;
        public event Action<float> OnWaveProgressUpdate;
        public event Action OnAllWavesComplete;
        
        // 运行时变量
        private EnemyWave currentWave;
        private Coroutine currentWaveCoroutine;
        private List<GameObject> activeEnemies = new List<GameObject>();
        private List<GameObject> wavePowerUps = new List<GameObject>();
        private bool isPaused = false;
        private float difficultyProgress = 0f;
        
        // 属性
        public int CurrentWaveNumber => currentWaveIndex + 1;
        public int TotalWaves => waves.Count;
        public bool IsWaveActive => isWaveActive;
        public int EnemiesRemaining => enemiesRemaining;
        public List<GameObject> ActiveEnemies=> activeEnemies;
        public int EnemiesKilledThisWave => enemiesKilledThisWave;
        public float WaveProgress => currentWave != null ? waveTimer / currentWave.waveDuration : 0f;
        
        public EnemyWave CurrentWave => currentWave;
        
        // 单例模式
        private static WaveManager _instance;
        public static WaveManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<WaveManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("WaveManager");
                        _instance = go.AddComponent<WaveManager>();
                    }
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
            
            InitializeSpawnPoints();
        }

        private void Start()
        {
            // 如果没有配置波次，创建默认波次
            if (waves.Count == 0)
            {
                CreateDefaultWave();
            }
            
            // 注册事件
            RegisterEvents();
            
            // 准备第一个波次
            if (waves.Count > 0)
            {
                PrepareNextWave();
            }
        }

        private void Update()
        {
            if (isWaveActive && currentWave != null && !isPaused)
            {
                waveTimer += Time.deltaTime;
                OnWaveProgressUpdate?.Invoke(WaveProgress);
                
                // 检查时间结束条件
                if (currentWave.completionCondition == WaveCompletionCondition.TimeElapsed && 
                    waveTimer >= currentWave.waveDuration)
                {
                    CompleteWave(true);
                }
                
                // 检查击杀数条件
                if (currentWave.completionCondition == WaveCompletionCondition.RequiredKills && 
                    enemiesKilledThisWave >= currentWave.requiredKills)
                {
                    CompleteWave(true);
                }
            }
        }

        private void InitializeSpawnPoints()
        {
            // 如果没有手动设置生成点，自动创建基于屏幕边界的生成点
            if (spawnPoints.Count == 0 && useScreenBounds)
            {
                CreateScreenBoundarySpawnPoints();
            }
            
            // 验证生成点
            foreach (var spawnPoint in spawnPoints)
            {
                if (spawnPoint.pointTransform == null)
                {
                    Debug.LogWarning($"生成点 {spawnPoint.pointType} 没有设置Transform！");
                }
            }
        }

        private void CreateScreenBoundarySpawnPoints()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null) return;

            float zPosition = 0f;
            Vector3[] screenCorners = new Vector3[4];
            
            // 获取屏幕边界的世界坐标
            screenCorners[0] = mainCamera.ScreenToWorldPoint(new Vector3(0, 0, zPosition)); // 左下
            screenCorners[1] = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 0, zPosition)); // 右下
            screenCorners[2] = mainCamera.ScreenToWorldPoint(new Vector3(0, Screen.height, zPosition)); // 左上
            screenCorners[3] = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, zPosition)); // 右上

            // 创建边界生成点
            CreateSpawnPoint("TopSpawn", new Vector3(0, screenCorners[2].y + 1, zPosition), SpawnPointType.Top);
            CreateSpawnPoint("BottomSpawn", new Vector3(0, screenCorners[0].y - 1, zPosition), SpawnPointType.Bottom);
            CreateSpawnPoint("LeftSpawn", new Vector3(screenCorners[0].x - 1, 0, zPosition), SpawnPointType.Left);
            CreateSpawnPoint("RightSpawn", new Vector3(screenCorners[1].x + 1, 0, zPosition), SpawnPointType.Right);
            
            // 创建角落生成点
            CreateSpawnPoint("TopLeft", new Vector3(screenCorners[0].x - 1, screenCorners[2].y + 1, zPosition), SpawnPointType.Corner);
            CreateSpawnPoint("TopRight", new Vector3(screenCorners[1].x + 1, screenCorners[3].y + 1, zPosition), SpawnPointType.Corner);
            CreateSpawnPoint("BottomLeft", new Vector3(screenCorners[0].x - 1, screenCorners[0].y - 1, zPosition), SpawnPointType.Corner);
            CreateSpawnPoint("BottomRight", new Vector3(screenCorners[1].x + 1, screenCorners[1].y - 1, zPosition), SpawnPointType.Corner);
        }

        private void CreateSpawnPoint(string name, Vector3 position, SpawnPointType type)
        {
            GameObject spawnPointObj = new GameObject(name);
            spawnPointObj.transform.position = position;
            spawnPointObj.transform.SetParent(transform);
            
            SpawnPoint spawnPoint = new SpawnPoint
            {
                pointTransform = spawnPointObj.transform,
                pointType = type,
                weight = 1f,
                isActive = true,
                spawnAreaSize = defaultSpawnAreaSize,
                spawnMargin = defaultSpawnMargin
            };
            
            spawnPoints.Add(spawnPoint);
        }

        private void RegisterEvents()
        {
            // 注册敌人死亡事件
            if (EventCenter.Instance != null)
            {
                EventCenter.Instance.AddListener(EventType.EnemyDie, OnEnemyDeathEvent);
            }
        }

        private void OnEnemyDeathEvent(EventArgs args)
        {
            if (args is EnemyEventArgs enemyArgs && enemyArgs.enemy != null)
            {
                OnEnemyDeath(enemyArgs.enemy);
            }
        }

        /// <summary>
        /// 开始下一波
        /// </summary>
        public void StartNextWave()
        {
            if (currentWaveIndex >= waves.Count)
            {
                if (infiniteWaves)
                {
                    GenerateInfiniteWave();
                }
                else
                {
                    Debug.Log("所有波次已完成！");
                    OnAllWavesComplete?.Invoke();
                    if (EventCenter.Instance != null)
                    {
                        EventCenter.Instance.TriggerGameFinish();
                    }
                    return;
                }
            }

            currentWave = waves[currentWaveIndex];
            isWaveActive = true;
            waveTimer = 0f;
            enemiesKilledThisWave = 0;
            
            // 计算难度进度
            difficultyProgress = (float)currentWaveIndex / Mathf.Max(1, waves.Count - 1);
            
            // 应用难度缩放
            if (autoScaleDifficulty)
            {
                ApplyDifficultyScaling(currentWave);
            }
            
            // 计算总敌人数
            enemiesRemaining = CalculateTotalEnemies(currentWave);
            OnEnemyCountChanged?.Invoke(enemiesRemaining, enemiesKilledThisWave);
            
            // 触发波次开始事件
            OnWaveStart?.Invoke(currentWave);
            if (EventCenter.Instance != null)
            {
                EventCenter.Instance.TriggerWaveStart(CurrentWaveNumber, TotalWaves, currentWave.waveName);
            }
            
            // 显示波次信息
            ShowWaveMessage();
            
            // 开始生成敌人
            currentWaveCoroutine = StartCoroutine(SpawnWaveCoroutine(currentWave));
            
            Debug.Log($"开始波次 {CurrentWaveNumber}: {currentWave.waveName}");
        }

        /// <summary>
        /// 准备下一波（延迟开始）
        /// </summary>
        public void PrepareNextWave()
        {
            if (currentWaveIndex < waves.Count || infiniteWaves)
            {
                StartCoroutine(PrepareWaveCoroutine());
            }
        }

        private IEnumerator PrepareWaveCoroutine()
        {
            float delay = currentWave != null ? currentWave.preWaveDelay : 3f;
            
            // 显示准备信息
            if (showDebugInfo)
            {
                Debug.Log($"准备波次 {CurrentWaveNumber}... ({delay}秒后开始)");
            }
            
            yield return new WaitForSeconds(delay);
            StartNextWave();
        }

        /// <summary>
        /// 生成波次协程
        /// </summary>
        private IEnumerator SpawnWaveCoroutine(EnemyWave wave)
        {
            // 等待波次开始延迟
            yield return new WaitForSeconds(wave.preWaveDelay);

            foreach (var group in wave.enemyGroups)
            {
                // 等待组生成延迟
                if (group.groupSpawnDelay > 0)
                {
                    yield return new WaitForSeconds(group.groupSpawnDelay);
                }

                // 生成该组所有敌人
                for (int i = 0; i < group.count; i++)
                {
                    if (isPaused) yield return new WaitUntil(() => !isPaused);
                    
                    SpawnEnemyGroup(group, i);
                    
                    // 等待生成间隔
                    if (i < group.count - 1)
                    {
                        yield return new WaitForSeconds(wave.spawnInterval);
                    }
                }
            }
        }

        /// <summary>
        /// 生成敌人组
        /// </summary>
        private void SpawnEnemyGroup(EnemySpawnGroup group, int indexInGroup)
        {
            Vector3 spawnPosition = CalculateSpawnPosition(group.spawnPattern, group.formation, indexInGroup, group.count);
            Quaternion spawnRotation = CalculateSpawnRotation(group.spawnPattern, spawnPosition);
            
            // 使用EnemyFactory生成敌人
            EnemyBase enemy = ObjectFactory.Instance.ProductionEnemy(
                spawnPosition,
                spawnRotation,
                Vector3.zero,
                group.enemyType
            );
            
            if (enemy != null)
            {
                // 应用难度缩放
                ApplyEnemyModifiers(enemy, group);
                
                // 注册敌人死亡事件
                enemy.OnDeath += OnEnemyDeath;
                
                activeEnemies.Add(enemy.gameObject);
                
                // 触发敌人生成事件
                if (EventCenter.Instance != null)
                {
                    EventCenter.Instance.TriggerEnemySpawn(enemy.gameObject, group.enemyType, spawnPosition);
                }
            }
        }

        /// <summary>
        /// 应用敌人属性修改器
        /// </summary>
        private void ApplyEnemyModifiers(EnemyBase enemy, EnemySpawnGroup group)
        {
            // 应用组级别的修改器
            enemy.curSpeed *= group.speedMultiplier;
            enemy.maxSpeed *= group.speedMultiplier;
            
            // 应用全局难度修改器
            float difficultyScale = difficultyCurve.Evaluate(difficultyProgress) * difficultyMultiplier;
            enemy.curSpeed *= difficultyScale;
            enemy.maxSpeed *= difficultyScale;
        }

        /// <summary>
        /// 计算生成位置
        /// </summary>
        private Vector3 CalculateSpawnPosition(SpawnPattern pattern, FormationType formation, int index, int totalCount)
        {
            SpawnPoint spawnPoint = GetSpawnPoint(pattern);
            if (spawnPoint == null || spawnPoint.pointTransform == null)
            {
                Debug.LogError("没有可用的生成点！");
                return Vector3.zero;
            }

            Vector3 basePosition = spawnPoint.pointTransform.position;
            Vector2 areaSize = spawnPoint.spawnAreaSize;
            float margin = spawnPoint.spawnMargin;

            switch (pattern)
            {
                case SpawnPattern.Random:
                    return GetRandomSpawnPosition(basePosition, areaSize, margin);
                    
                case SpawnPattern.LineHorizontal:
                    return GetLineSpawnPosition(basePosition, areaSize, margin, index, totalCount, true);
                    
                case SpawnPattern.LineVertical:
                    return GetLineSpawnPosition(basePosition, areaSize, margin, index, totalCount, false);
                    
                case SpawnPattern.Circle:
                    return GetCircleSpawnPosition(basePosition, areaSize, margin, index, totalCount);
                    
                case SpawnPattern.VFormation:
                    return GetVFormationSpawnPosition(basePosition, areaSize, margin, index, totalCount);
                    
                case SpawnPattern.Grid:
                    return GetGridSpawnPosition(basePosition, areaSize, margin, index, totalCount);
                    
                case SpawnPattern.Spiral:
                    return GetSpiralSpawnPosition(basePosition, areaSize, margin, index, totalCount);
                    
                default:
                    return GetRandomSpawnPosition(basePosition, areaSize, margin);
            }
        }

        /// <summary>
        /// 计算生成旋转
        /// </summary>
        private Quaternion CalculateSpawnRotation(SpawnPattern pattern, Vector3 spawnPosition)
        {
            switch (pattern)
            {
                case SpawnPattern.LineHorizontal:
                case SpawnPattern.LineVertical:
                case SpawnPattern.VFormation:
                    // 朝向屏幕中心
                    Vector3 directionToCenter = (Vector3.zero - spawnPosition).normalized;
                    float angle = Mathf.Atan2(directionToCenter.y, directionToCenter.x) * Mathf.Rad2Deg;
                    return Quaternion.Euler(0, 0, angle);
                    
                default:
                    return Quaternion.identity;
            }
        }

        #region 生成位置计算方法

        private Vector3 GetRandomSpawnPosition(Vector3 center, Vector2 areaSize, float margin)
        {
            float x = center.x + UnityEngine.Random.Range(-areaSize.x / 2 + margin, areaSize.x / 2 - margin);
            float y = center.y + UnityEngine.Random.Range(-areaSize.y / 2 + margin, areaSize.y / 2 - margin);
            return new Vector3(x, y, center.z);
        }

        private Vector3 GetLineSpawnPosition(Vector3 center, Vector2 areaSize, float margin, int index, int total, bool horizontal)
        {
            float spacing = (horizontal ? areaSize.x : areaSize.y) - margin * 2;
            spacing /= Mathf.Max(1, total - 1);
            
            float position = -spacing * (total - 1) / 2 + spacing * index;
            
            if (horizontal)
            {
                return new Vector3(center.x + position, center.y, center.z);
            }
            else
            {
                return new Vector3(center.x, center.y + position, center.z);
            }
        }

        private Vector3 GetCircleSpawnPosition(Vector3 center, Vector2 areaSize, float margin, int index, int total)
        {
            float radius = Mathf.Min(areaSize.x, areaSize.y) / 2 - margin;
            float angle = index * (360f / total) * Mathf.Deg2Rad;
            
            float x = center.x + Mathf.Cos(angle) * radius;
            float y = center.y + Mathf.Sin(angle) * radius;
            return new Vector3(x, y, center.z);
        }

        private Vector3 GetVFormationSpawnPosition(Vector3 center, Vector2 areaSize, float margin, int index, int total)
        {
            int middleIndex = total / 2;
            float offset = Mathf.Abs(index - middleIndex);
            float xSpacing = (areaSize.x - margin * 2) / total;
            float ySpacing = (areaSize.y - margin * 2) / (middleIndex + 1);
            
            float x = center.x + (index - middleIndex) * xSpacing;
            float y = center.y - offset * ySpacing;
            
            return new Vector3(x, y, center.z);
        }

        private Vector3 GetGridSpawnPosition(Vector3 center, Vector2 areaSize, float margin, int index, int total)
        {
            int columns = Mathf.CeilToInt(Mathf.Sqrt(total));
            int rows = Mathf.CeilToInt((float)total / columns);
            
            int row = index / columns;
            int col = index % columns;
            
            float xSpacing = (areaSize.x - margin * 2) / (columns - 1);
            float ySpacing = (areaSize.y - margin * 2) / (rows - 1);
            
            float x = center.x - areaSize.x / 2 + margin + col * xSpacing;
            float y = center.y + areaSize.y / 2 - margin - row * ySpacing;
            
            return new Vector3(x, y, center.z);
        }

        private Vector3 GetSpiralSpawnPosition(Vector3 center, Vector2 areaSize, float margin, int index, int total)
        {
            float maxRadius = Mathf.Min(areaSize.x, areaSize.y) / 2 - margin;
            float angle = index * 137.5f * Mathf.Deg2Rad; // 黄金角度
            float radius = maxRadius * Mathf.Sqrt((float)index / total);
            
            float x = center.x + Mathf.Cos(angle) * radius;
            float y = center.y + Mathf.Sin(angle) * radius;
            return new Vector3(x, y, center.z);
        }

        #endregion

        /// <summary>
        /// 获取生成点
        /// </summary>
        private SpawnPoint GetSpawnPoint(SpawnPattern pattern)
        {
            if (spawnPoints.Count == 0) return null;

            List<SpawnPoint> availablePoints = spawnPoints.FindAll(p => p.isActive);
            if (availablePoints.Count == 0) return spawnPoints[0];

            switch (spawnPointSelection)
            {
                case SpawnPointSelection.Random:
                    return availablePoints[UnityEngine.Random.Range(0, availablePoints.Count)];
                    
                case SpawnPointSelection.WeightedRandom:
                    return GetWeightedRandomSpawnPoint(availablePoints);
                    
                case SpawnPointSelection.RoundRobin:
                    return GetRoundRobinSpawnPoint(availablePoints);
                    
                case SpawnPointSelection.PatternBased:
                    return GetPatternBasedSpawnPoint(availablePoints, pattern);
                    
                default:
                    return availablePoints[0];
            }
        }

        private SpawnPoint GetWeightedRandomSpawnPoint(List<SpawnPoint> points)
        {
            float totalWeight = 0f;
            foreach (var point in points)
            {
                totalWeight += point.weight;
            }
            
            float randomValue = UnityEngine.Random.Range(0f, totalWeight);
            float currentWeight = 0f;
            
            foreach (var point in points)
            {
                currentWeight += point.weight;
                if (randomValue <= currentWeight)
                {
                    return point;
                }
            }
            
            return points[0];
        }

        private int roundRobinIndex = 0;
        private SpawnPoint GetRoundRobinSpawnPoint(List<SpawnPoint> points)
        {
            SpawnPoint point = points[roundRobinIndex % points.Count];
            roundRobinIndex++;
            return point;
        }

        private SpawnPoint GetPatternBasedSpawnPoint(List<SpawnPoint> points, SpawnPattern pattern)
        {
            // 根据生成模式选择合适的生成点类型
            SpawnPointType preferredType = SpawnPointType.Default;
            
            switch (pattern)
            {
                case SpawnPattern.LineHorizontal:
                    preferredType = SpawnPointType.Top;
                    break;
                case SpawnPattern.LineVertical:
                    preferredType = SpawnPointType.Left;
                    break;
                case SpawnPattern.Circle:
                case SpawnPattern.Spiral:
                    preferredType = SpawnPointType.Default;
                    break;
                case SpawnPattern.VFormation:
                    preferredType = SpawnPointType.Top;
                    break;
            }
            
            // 优先选择匹配类型的生成点
            SpawnPoint matchedPoint = points.Find(p => p.pointType == preferredType);
            if (matchedPoint != null) return matchedPoint;
            
            // 如果没有匹配的，返回第一个可用的
            return points[0];
        }

        /// <summary>
        /// 敌人死亡回调
        /// </summary>
        private void OnEnemyDeath(GameObject enemy)
        {
            if (activeEnemies.Contains(enemy))
            {
                activeEnemies.Remove(enemy);
                enemiesRemaining--;
                enemiesKilledThisWave++;
                
                OnEnemyCountChanged?.Invoke(enemiesRemaining, enemiesKilledThisWave);
                
                // 检查波次完成条件
                if (isWaveActive && CheckWaveCompletion())
                {
                    CompleteWave(true);
                }
            }
        }

        /// <summary>
        /// 检查波次是否完成
        /// </summary>
        private bool CheckWaveCompletion()
        {
            if (currentWave == null) return false;

            switch (currentWave.completionCondition)
            {
                case WaveCompletionCondition.AllEnemiesDefeated:
                    return enemiesRemaining <= 0;
                    
                case WaveCompletionCondition.TimeElapsed:
                    return waveTimer >= currentWave.waveDuration;
                    
                case WaveCompletionCondition.RequiredKills:
                    return enemiesKilledThisWave >= currentWave.requiredKills;
                    
                case WaveCompletionCondition.BossDefeated:
                    // 需要检查是否有Boss敌人存活
                    return !IsBossAlive();
                    
                default:
                    return enemiesRemaining <= 0;
            }
        }

        private bool IsBossAlive()
        {
            foreach (var enemy in activeEnemies)
            {
                var enemyBase = enemy.GetComponent<EnemyBase>();
                if (enemyBase != null && enemyBase.enemyType == EnemyType.Boss)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 完成当前波次
        /// </summary>
        private void CompleteWave(bool success)
        {
            if (!isWaveActive) return;

            isWaveActive = false;
            
            // 停止生成协程
            if (currentWaveCoroutine != null)
            {
                StopCoroutine(currentWaveCoroutine);
                currentWaveCoroutine = null;
            }
            
            if (success)
            {
                // 发放奖励
                GrantWaveRewards();
                
                // 触发波次完成事件
                OnWaveComplete?.Invoke(currentWave);
                if (EventCenter.Instance != null)
                {
                    EventCenter.Instance.TriggerWaveComplete(CurrentWaveNumber, TotalWaves, currentWave.waveName, enemiesRemaining);
                }
                
                Debug.Log($"波次 {CurrentWaveNumber} 完成！");
            }
            else
            {
                // 波次失败
                OnWaveFailed?.Invoke(currentWave);
                Debug.Log($"波次 {CurrentWaveNumber} 失败！");
            }
            
            // 清理
            StartCoroutine(CleanupWave(success));
        }

        /// <summary>
        /// 发放波次奖励
        /// </summary>
        private void GrantWaveRewards()
        {
            if (currentWave == null) return;

            // 发放分数
            GameManager.Instance?.AddScore(currentWave.scoreReward);
            
            // 生成强化道具
            if (currentWave.grantPowerUp && currentWave.powerUpPrefab != null)
            {
                SpawnPowerUp();
            }
        }

        private void SpawnPowerUp()
        {
            Vector3 spawnPosition = GetRandomSpawnPosition(
                Vector3.zero, 
                new Vector2(5f, 3f), 
                1f
            );
            
            GameObject powerUp = Instantiate(currentWave.powerUpPrefab, spawnPosition, Quaternion.identity);
            wavePowerUps.Add(powerUp);
        }

        private IEnumerator CleanupWave(bool success)
        {
            // 等待波次结束延迟
            if (success && currentWave != null)
            {
                yield return new WaitForSeconds(currentWave.postWaveDelay);
            }
            
            // 清理未收集的强化道具
            foreach (var powerUp in wavePowerUps)
            {
                if (powerUp != null)
                {
                    Destroy(powerUp);
                }
            }
            wavePowerUps.Clear();
            
            // 移动到下一波
            currentWaveIndex++;
            
            // 准备下一波或结束游戏
            if (currentWaveIndex < waves.Count || infiniteWaves)
            {
                PrepareNextWave();
            }
            else
            {
                Debug.Log("游戏完成！所有波次已清除！");
                OnAllWavesComplete?.Invoke();
                if (EventCenter.Instance != null)
                {
                    EventCenter.Instance.TriggerGameFinish();
                }
            }
        }

        /// <summary>
        /// 应用难度缩放
        /// </summary>
        private void ApplyDifficultyScaling(EnemyWave wave)
        {
            float scale = difficultyCurve.Evaluate(difficultyProgress) * difficultyMultiplier;
            
            foreach (var group in wave.enemyGroups)
            {
                group.count = Mathf.RoundToInt(group.count * scale);
                group.speedMultiplier *= scale;
                group.healthMultiplier *= scale;
                group.damageMultiplier *= scale;
            }
            
            wave.spawnInterval = Mathf.Max(0.1f, wave.spawnInterval / scale);
        }

        /// <summary>
        /// 生成无限波次
        /// </summary>
        private void GenerateInfiniteWave()
        {
            EnemyWave newWave = new EnemyWave();
            newWave.waveName = $"无限波次 {CurrentWaveNumber}";
            newWave.waveNumber = CurrentWaveNumber;
            newWave.difficulty = GetDifficultyForWave(CurrentWaveNumber);
            
            // 根据波次数增加难度
            int baseEnemies = 3 + (CurrentWaveNumber / 2);
            float difficultyScale = 1f + (CurrentWaveNumber * 0.1f);
            
            // 创建敌人生成组
            EnemySpawnGroup group = new EnemySpawnGroup();
            group.enemyType = GetRandomEnemyType(CurrentWaveNumber);
            group.count = Mathf.RoundToInt(baseEnemies * difficultyScale);
            group.spawnPattern = GetRandomSpawnPattern();
            group.speedMultiplier = difficultyScale;
            group.healthMultiplier = difficultyScale;
            group.damageMultiplier = difficultyScale;
            
            newWave.enemyGroups.Add(group);
            newWave.spawnInterval = Mathf.Max(0.3f, 2f - (CurrentWaveNumber * 0.05f));
            newWave.waveDuration = 25f + (CurrentWaveNumber * 3f);
            newWave.preWaveDelay = 2f;
            newWave.postWaveDelay = 2f;
            newWave.completionCondition = WaveCompletionCondition.AllEnemiesDefeated;
            newWave.scoreReward = 50 + (CurrentWaveNumber * 10);
            newWave.grantPowerUp = (CurrentWaveNumber % 5 == 0); // 每5波给一个强化道具
            
            waves.Add(newWave);
        }

        private EnemyType GetRandomEnemyType(int waveNumber)
        {
            // 随着波次增加，出现更强大的敌人类型
            if (waveNumber >= 20) return EnemyType.Boss;
            if (waveNumber >= 15) return (EnemyType)UnityEngine.Random.Range(0, 4);
            if (waveNumber >= 10) return (EnemyType)UnityEngine.Random.Range(0, 3);
            if (waveNumber >= 5) return (EnemyType)UnityEngine.Random.Range(0, 2);
            return EnemyType.Basic;
        }

        private SpawnPattern GetRandomSpawnPattern()
        {
            Array patterns = Enum.GetValues(typeof(SpawnPattern));
            return (SpawnPattern)patterns.GetValue(UnityEngine.Random.Range(0, patterns.Length));
        }

        private WaveDifficulty GetDifficultyForWave(int waveNumber)
        {
            if (waveNumber >= 20) return WaveDifficulty.Boss;
            if (waveNumber >= 15) return WaveDifficulty.Expert;
            if (waveNumber >= 10) return WaveDifficulty.Hard;
            if (waveNumber >= 5) return WaveDifficulty.Normal;
            return WaveDifficulty.Easy;
        }

        /// <summary>
        /// 创建默认波次（用于测试）
        /// </summary>
        private void CreateDefaultWave()
        {
            EnemyWave defaultWave = new EnemyWave();
            defaultWave.waveName = "训练波次";
            defaultWave.waveNumber = 1;
            defaultWave.difficulty = WaveDifficulty.Easy;
            
            EnemySpawnGroup group = new EnemySpawnGroup();
            group.enemyType = EnemyType.Basic;
            group.count = 3;
            group.spawnPattern = SpawnPattern.Random;
            
            defaultWave.enemyGroups.Add(group);
            defaultWave.spawnInterval = 2f;
            defaultWave.waveDuration = 30f;
            defaultWave.preWaveDelay = 3f;
            defaultWave.postWaveDelay = 2f;
            defaultWave.completionCondition = WaveCompletionCondition.AllEnemiesDefeated;
            defaultWave.scoreReward = 100;
            defaultWave.grantPowerUp = false;
            
            waves.Add(defaultWave);
        }

        /// <summary>
        /// 显示波次信息
        /// </summary>
        private void ShowWaveMessage()
        {
            if (currentWave == null) return;

            string message = $"波次 {CurrentWaveNumber}: {currentWave.waveName}";
            if (!string.IsNullOrEmpty(currentWave.waveMessage))
            {
                message += $"\n{currentWave.waveMessage}";
            }
            
            // 这里可以调用UI管理器显示消息
            Debug.Log(message);
            
            // 触发UI事件
            if (EventCenter.Instance != null)
            {
                // EventCenter.Instance.TriggerWaveMessage(message, currentWave.waveColor);
            }
        }

        /// <summary>
        /// 计算波次总敌人数
        /// </summary>
        private int CalculateTotalEnemies(EnemyWave wave)
        {
            int total = 0;
            foreach (var group in wave.enemyGroups)
            {
                total += group.count;
            }
            return total;
        }

        #region 公共方法

        /// <summary>
        /// 跳过当前波次（用于调试）
        /// </summary>
        public void SkipCurrentWave()
        {
            if (isWaveActive && enableWaveSkip)
            {
                // 清除所有活跃敌人
                foreach (var enemy in activeEnemies)
                {
                    if (enemy != null)
                    {
                        Destroy(enemy);
                    }
                }
                activeEnemies.Clear();
                
                CompleteWave(true);
            }
        }

        /// <summary>
        /// 重新开始波次系统
        /// </summary>
        public void RestartWaves()
        {
            // 清除所有活跃敌人
            foreach (var enemy in activeEnemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }
            activeEnemies.Clear();
            
            // 停止所有协程
            if (currentWaveCoroutine != null)
            {
                StopCoroutine(currentWaveCoroutine);
                currentWaveCoroutine = null;
            }
            
            // 重置状态
            currentWaveIndex = 0;
            isWaveActive = false;
            enemiesRemaining = 0;
            enemiesKilledThisWave = 0;
            waveTimer = 0f;
            
            // 重新开始
            PrepareNextWave();
        }

        /// <summary>
        /// 暂停波次
        /// </summary>
        public void PauseWave()
        {
            isPaused = true;
        }

        /// <summary>
        /// 恢复波次
        /// </summary>
        public void ResumeWave()
        {
            isPaused = false;
        }

        /// <summary>
        /// 添加生成点
        /// </summary>
        public void AddSpawnPoint(Transform pointTransform, SpawnPointType type = SpawnPointType.Default, float weight = 1f)
        {
            SpawnPoint newPoint = new SpawnPoint
            {
                pointTransform = pointTransform,
                pointType = type,
                weight = weight,
                isActive = true,
                spawnAreaSize = defaultSpawnAreaSize,
                spawnMargin = defaultSpawnMargin
            };
            
            spawnPoints.Add(newPoint);
        }

        /// <summary>
        /// 移除生成点
        /// </summary>
        public void RemoveSpawnPoint(Transform pointTransform)
        {
            spawnPoints.RemoveAll(p => p.pointTransform == pointTransform);
        }

        /// <summary>
        /// 设置生成点激活状态
        /// </summary>
        public void SetSpawnPointActive(Transform pointTransform, bool active)
        {
            SpawnPoint point = spawnPoints.Find(p => p.pointTransform == pointTransform);
            if (point != null)
            {
                point.isActive = active;
            }
        }

        #endregion

        private void OnDrawGizmosSelected()
        {
            if (!showSpawnGizmos) return;

            // 绘制生成点
            foreach (var spawnPoint in spawnPoints)
            {
                if (spawnPoint.pointTransform == null || !spawnPoint.isActive) continue;

                Gizmos.color = GetSpawnPointColor(spawnPoint.pointType);
                Gizmos.DrawWireCube(spawnPoint.pointTransform.position, 
                    new Vector3(spawnPoint.spawnAreaSize.x, spawnPoint.spawnAreaSize.y, 0.1f));
                
                // 绘制生成点图标
                Gizmos.DrawIcon(spawnPoint.pointTransform.position, "SpawnPoint.png", true);
            }
        }

        private Color GetSpawnPointColor(SpawnPointType type)
        {
            switch (type)
            {
                case SpawnPointType.Top: return Color.red;
                case SpawnPointType.Bottom: return Color.blue;
                case SpawnPointType.Left: return Color.green;
                case SpawnPointType.Right: return Color.yellow;
                case SpawnPointType.Corner: return Color.magenta;
                case SpawnPointType.BossSpawn: return Color.white;
                default: return Color.gray;
            }
        }
    }
}