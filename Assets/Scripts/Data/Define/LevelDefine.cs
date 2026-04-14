using System.Collections.Generic;
using JetInAir.Character;
using UnityEngine;

namespace JetInAir.Data
{
    [System.Serializable]
    public class WaveEnemyDefine
    {
        public int count;
        public int randomCount;
        public GameObject enemyPrefab;
    }
    [System.Serializable]
    public class WaveDefine
    {
        public List<WaveEnemyDefine> enemies;
        public bool hasBoss;
    }
    [CreateAssetMenu(fileName = "(Level) LevelDefine",menuName = "JetInAir/LevelDefine")]
    public class LevelDefine:ScriptableObject
    {
       public int waveCount;
       public List<WaveDefine> waves;
    }
}