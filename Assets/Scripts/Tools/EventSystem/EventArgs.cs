using JetInAir.Character;
using UnityEngine;
namespace JetInAir
{
    [System.Serializable]
    public class EventArgs
    {
        public EventType eventType;
        public object sender;
        
        public EventArgs(EventType type, object sender = null)
        {
            this.eventType = type;
            this.sender = sender;
        }
    }
    
    /// <summary>
    /// 玩家死亡事件参数
    /// </summary>
    public class PlayerDieEventArgs : EventArgs
    {
        public Vector3 deathPosition;
        public string deathCause;
        public int finalScore;
        
        public PlayerDieEventArgs(Vector3 position, string cause = "Unknown", int score = 0) 
            : base(EventType.PlayerDie)
        {
            deathPosition = position;
            deathCause = cause;
            finalScore = score;
        }
    }
    /// <summary>
    /// 敌人相关事件参数
    /// </summary>
    public class EnemyEventArgs : EventArgs
    {
        public GameObject enemy;
        public EnemyType enemyType;
        public Vector3 position;
        public int scoreValue;
        
        public EnemyEventArgs(EventType type, GameObject enemyObj, EnemyType typeEnum, Vector3 pos, int score = 0) 
            : base(type)
        {
            enemy = enemyObj;
            enemyType = typeEnum;
            position = pos;
            scoreValue = score;
        }
    }
    
    /// <summary>
    /// 波次事件参数
    /// </summary>
    public class WaveEventArgs : EventArgs
    {
        public int waveNumber;
        public int totalWaves;
        public string waveName;
        public int enemiesRemaining;
        
        public WaveEventArgs(EventType type, int waveNum, int total, string name = "", int enemies = 0) 
            : base(type)
        {
            waveNumber = waveNum;
            totalWaves = total;
            waveName = name;
            enemiesRemaining = enemies;
        }
    }
}