using System;
using System.Collections.Generic;
using UnityEngine;
namespace JetInAir
{
    /// <summary>
    /// 对象池管理器
    /// </summary>
    public sealed class ObjectPoolManager : PersistentSingleton<ObjectPoolManager>
    {
        private Dictionary<string, ObjectPoolBase> pools = new Dictionary<string, ObjectPoolBase>();
        private Dictionary<GameObject, string> objectToPoolName = new Dictionary<GameObject, string>();
        
        [Header("调试信息")]
        [SerializeField] private bool showDebugInfo = true;
        [SerializeField] private List<PoolDebugInfo> poolDebugInfos = new List<PoolDebugInfo>();
        
        [Serializable]
        private class PoolDebugInfo
        {
            public string poolName;
            public int totalCount;
            public int activeCount;
            public int inactiveCount;
        }

        private void Update()
        {
            if (showDebugInfo)
                UpdateDebugInfo();
        }
        
        /// <summary>
        /// 创建对象池
        /// </summary>
        public ObjectPool<T> CreatePool<T>(PoolParameter parameter) where T : IPoolObject
        {
            if (pools.ContainsKey(parameter.poolName))
            {
                Debug.LogWarning($"ObjectPool {parameter.poolName} already exists");
                return pools[parameter.poolName] as ObjectPool<T>;
            }
            
            var pool = new ObjectPool<T>(parameter);
            pools.Add(parameter.poolName, pool);
            
            return pool;
        }
        
        /// <summary>
        /// 快速创建对象池
        /// </summary>
        public ObjectPool<T> CreatePool<T>(string poolName, GameObject prefab, int initialSize = 10, int maxSize = 50) where T : IPoolObject
        {
            var parameter = new PoolParameter(poolName, prefab, initialSize, maxSize);
            return CreatePool<T>(parameter);
        }
        
        /// <summary>
        /// 从池中获取对象
        /// </summary>
        public GameObject Get(string poolName)
        {
            if (pools.TryGetValue(poolName, out ObjectPoolBase pool))
            {
                var obj = pool.Get();
                if (obj != null)
                    objectToPoolName[obj] = poolName;
                return obj;
            }
            
            Debug.LogError($"ObjectPool {poolName} not found");
            return null;
        }
        
        /// <summary>
        /// 获取对象并返回组件
        /// </summary>
        public T Get<T>(string poolName) where T : IPoolObject
        {
            var obj = Get(poolName);
            return obj != null ? obj.GetComponent<T>() : default(T);
        }
        
        /// <summary>
        /// 释放对象回池
        /// </summary>
        public void Release(GameObject obj)
        {
            if (obj == null) return;
            
            if (objectToPoolName.TryGetValue(obj, out string poolName))
            {
                if (pools.TryGetValue(poolName, out ObjectPoolBase pool))
                {
                    pool.Release(obj);
                    objectToPoolName.Remove(obj);
                }
            }
            else
            {
                Debug.LogWarning($"Object {obj.name} doesn't belong to any pool, destroying it");
                GameObject.Destroy(obj);
            }
        }
        
        /// <summary>
        /// 获取对象池
        /// </summary>
        public ObjectPool<T> GetPool<T>(string poolName) where T : IPoolObject
        {
            if (pools.TryGetValue(poolName, out ObjectPoolBase pool))
            {
                return pool as ObjectPool<T>;
            }
            return null;
        }
        
        /// <summary>
        /// 销毁对象池
        /// </summary>
        public void DestroyPool(string poolName)
        {
            if (pools.TryGetValue(poolName, out ObjectPoolBase pool))
            {
                pool.Clear();
                pools.Remove(poolName);
            }
        }
        
        /// <summary>
        /// 清空所有对象池
        /// </summary>
        public void ClearAllPools()
        {
            foreach (var pool in pools.Values)
            {
                pool.Clear();
            }
            pools.Clear();
            objectToPoolName.Clear();
        }
        
        /// <summary>
        /// 更新调试信息
        /// </summary>
        private void UpdateDebugInfo()
        {
            poolDebugInfos.Clear();
            foreach (var kvp in pools)
            {
                poolDebugInfos.Add(new PoolDebugInfo
                {
                    poolName = kvp.Key,
                    totalCount = kvp.Value.CountAll,
                    activeCount = kvp.Value.CountActive,
                    inactiveCount = kvp.Value.CountInactive
                });
            }
        }
        
        void OnGUI()
        {
            if (!showDebugInfo) return;
            
            GUILayout.BeginArea(new Rect(10, 10, 300, 600));
            GUILayout.Label("=== Object Pool Manager ===");
            
            foreach (var info in poolDebugInfos)
            {
                GUILayout.Label($"{info.poolName}: Total={info.totalCount}, Active={info.activeCount}, Inactive={info.inactiveCount}");
            }
            
            GUILayout.EndArea();
        }
    }
}