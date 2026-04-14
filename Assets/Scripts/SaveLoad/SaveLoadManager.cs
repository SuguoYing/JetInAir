using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JetInAir.Data;
namespace JetInAir
{
    public sealed class SaveLoadManager:PersistentSingleton<SaveLoadManager>
    {
        [Header("保存设置")]
        [SerializeField] private SaveMethod currentSaveMethod = SaveMethod.Json;
        [SerializeField] private bool autoSave = true;
        [SerializeField] private float autoSaveInterval = 60f; // 自动保存间隔（秒）
        [SerializeField] private bool showDebugInfo = true;
        
        [Header("备份设置")]
        [SerializeField] private bool enableBackup = true;
        [SerializeField] private int maxBackupCount = 3;
        
        private ISaveLoadMethod currentMethod;
        private Dictionary<SaveMethod, ISaveLoadMethod> methods;
        private Coroutine autoSaveCoroutine;
        
        private ProgressData _currentProgressData;
        private StatisticsData _currentStatisticsData;
        
        public ProgressData CurrentProgressData => _currentProgressData;
        public StatisticsData CurrentStatisticsData => _currentStatisticsData;
        
        public event Action<SaveLoadDataType> OnDataSaved;
        public event Action<SaveLoadDataType> OnDataLoaded;
        public event Action<float> OnAutoSave;
    
    }
}