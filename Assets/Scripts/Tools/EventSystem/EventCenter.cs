using System;
using UnityEngine;
using System.Collections.Generic;
using JetInAir.Character;

namespace JetInAir
{
    public class EventCenter:PersistentSingleton<EventCenter>
    {
        // 事件委托定义
        public delegate void EventHandler(EventArgs args);
        // 事件字典
        private Dictionary<EventType, EventHandler> eventHandlers;
        // 调试模式
        [Header("调试设置")]
        public bool enableLogging = false;
        protected override void Awake()
        {
            base.Awake();
            eventHandlers = new Dictionary<EventType, EventHandler>();
        }
        /// <summary>
        /// 注册事件监听器
        /// </summary>
        public void AddListener(EventType eventType, EventHandler handler)
        {
            if (eventHandlers.ContainsKey(eventType))
            {
                eventHandlers[eventType] += handler;
            }
            else
            {
                eventHandlers[eventType] = handler;
            }
            
            if (enableLogging)
            {
                Debug.Log($"Added listener for {eventType}");
            }
        }
        /// <summary>
        /// 移除事件监听器
        /// </summary>
        public void RemoveListener(EventType eventType, EventHandler handler)
        {
            if (eventHandlers.ContainsKey(eventType))
            {
                eventHandlers[eventType] -= handler;
                
                // 如果没有监听器了，移除该事件
                if (eventHandlers[eventType] == null)
                {
                    eventHandlers.Remove(eventType);
                }
                
                if (enableLogging)
                {
                    Debug.Log($"Removed listener for {eventType}");
                }
            }
        }
        /// <summary>
        /// 触发事件
        /// </summary>
        public void TriggerEvent(EventType eventType, EventArgs args = null)
        {
            if (eventHandlers.ContainsKey(eventType))
            {
                if (args == null)
                {
                    args = new EventArgs(eventType);
                }
                
                try
                {
                    eventHandlers[eventType]?.Invoke(args);
                    
                    if (enableLogging)
                    {
                        Debug.Log($"Triggered event: {eventType}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error triggering event {eventType}: {e.Message}");
                }
            }
            else if (enableLogging)
            {
                Debug.LogWarning($"No listeners for event: {eventType}");
            }
        }
        /// <summary>
        /// 检查是否有指定事件的监听器
        /// </summary>
        public bool HasListener(EventType eventType)
        {
            return eventHandlers.ContainsKey(eventType) && eventHandlers[eventType] != null;
        }

        /// <summary>
        /// 清空所有事件监听器
        /// </summary>
        public void ClearAllListeners()
        {
            eventHandlers.Clear();
            
            if (enableLogging)
            {
                Debug.Log("Cleared all event listeners");
            }
        }

        /// <summary>
        /// 清空指定类型的所有监听器
        /// </summary>
        public void ClearListeners(EventType eventType)
        {
            if (eventHandlers.ContainsKey(eventType))
            {
                eventHandlers.Remove(eventType);
                
                if (enableLogging)
                {
                    Debug.Log($"Cleared all listeners for {eventType}");
                }
            }
        }

        /// <summary>
        /// 获取指定事件的监听器数量
        /// </summary>
        public int GetListenerCount(EventType eventType)
        {
            if (eventHandlers.ContainsKey(eventType) && eventHandlers[eventType] != null)
            {
                return eventHandlers[eventType].GetInvocationList().Length;
            }
            return 0;
        }
        public void TriggerWaveStart(int waveNumber, int totalWaves, string waveName = "")
        {
            TriggerEvent(EventType.WaveStart, new WaveEventArgs(EventType.WaveStart, waveNumber, totalWaves, waveName));
        }

        public void TriggerWaveComplete(int waveNumber, int totalWaves, string waveName = "", int enemiesRemaining = 0)
        {
            TriggerEvent(EventType.WaveComplete, new WaveEventArgs(EventType.WaveComplete, waveNumber, totalWaves, waveName, enemiesRemaining));
        }
        public void TriggerPlayerDie(Vector3 position, string cause = "Unknown", int score = 0)
        {
            TriggerEvent(EventType.PlayerDie, new PlayerDieEventArgs(position, cause, score));
        }
        public void TriggerEnemySpawn(GameObject enemy, EnemyType enemyType, Vector3 position)
        {
            TriggerEvent(EventType.EnemySpawn, new EnemyEventArgs(EventType.EnemySpawn, enemy, enemyType, position));
        }
        public void TriggerEnemyDie(GameObject enemy, EnemyType enemyType, Vector3 position, int scoreValue)
        {
            TriggerEvent(EventType.EnemyDie, new EnemyEventArgs(EventType.EnemyDie, enemy, enemyType, position, scoreValue));
        }
        public void TriggerGameStart()
        {
            TriggerEvent(EventType.GameStart);
        }

        public void TriggerGamePause()
        {
            TriggerEvent(EventType.GamePause);
        }

        public void TriggerGameFinish()
        {
            TriggerEvent(EventType.GameFinish);
        }

        public void TriggerGameOver()
        {
            TriggerEvent(EventType.GameOver);
        }
        private void OnDestroy()
        {
            if (m_instance != null)
            {
                m_instance.ClearAllListeners();
                m_instance = null;
            }
        }
    }
}