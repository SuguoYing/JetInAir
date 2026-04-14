using System.Collections.Generic;
using JetInAir.Character;
using UnityEngine;
namespace JetInAir.Wave
{
    [System.Serializable]
    public class EnemyWave
    {
        [Header("波次基本信息")]
        public string waveName = "Wave";
        public int waveNumber = 1;
        public WaveDifficulty difficulty = WaveDifficulty.Normal;
        
        [Header("敌人生成设置")]
        public List<EnemySpawnGroup> enemyGroups = new List<EnemySpawnGroup>();
        public float spawnInterval = 2f;
        public float waveDuration = 30f;
        public float preWaveDelay = 3f;
        public float postWaveDelay = 2f;
        
        [Header("波次完成条件")]
        public WaveCompletionCondition completionCondition = WaveCompletionCondition.AllEnemiesDefeated;
        public int requiredKills = 0; // 如果条件是击杀数，则使用这个
        
        [Header("奖励设置")]
        public int scoreReward = 100;
        public bool grantPowerUp = false;
        public PowerUpType powerUpType = PowerUpType.Health;
        public GameObject powerUpPrefab;
        
        [Header("特殊效果")]
        public bool enableSpecialEffects = false;
        public Color waveColor = Color.white;
        public string waveMessage = "";
    }

    [System.Serializable]
    public class EnemySpawnGroup
    {
        public EnemyType enemyType = EnemyType.Basic;
        public int count = 5;
        public SpawnPattern spawnPattern = SpawnPattern.Random;
        public float groupSpawnDelay = 0f;
        public FormationType formation = FormationType.None;
        
        [Header("高级设置")]
        public float speedMultiplier = 1f;
        public float healthMultiplier = 1f;
        public float damageMultiplier = 1f;
    }
    [System.Serializable]
    public class SpawnPoint
    {
        public Transform pointTransform;
        public SpawnPointType pointType = SpawnPointType.Default;
        public float weight = 1f; // 用于随机选择时的权重
        public bool isActive = true;
        
        [Header("生成区域")]
        public Vector2 spawnAreaSize = Vector2.one;
        public float spawnMargin = 0.5f;
    }

    public enum WaveDifficulty
    {
        Easy,
        Normal,
        Hard,
        Expert,
        Boss

    }
    
    public enum WaveCompletionCondition
    {
        AllEnemiesDefeated,
        TimeElapsed,
        RequiredKills,
        BossDefeated
    }
    
    public enum SpawnPattern
    {
        Random,
        LineHorizontal,
        LineVertical,
        Circle,
        VFormation,
        Grid,
        Spiral
    }
    
    public enum FormationType
    {
        None,
        Line,
        Circle,
        Square,
        Triangle
    }
    
    public enum SpawnPointType
    {
        Default,
        Top,
        Bottom,
        Left,
        Right,
        Corner,
        BossSpawn
    }
    
    public enum PowerUpType
    {
        Health,
        Speed,
        Damage,
        Shield,
        Special
    }
    
    public enum SpawnPointSelection
    {
        Random,
        WeightedRandom,
        RoundRobin,
        PatternBased
    }
}