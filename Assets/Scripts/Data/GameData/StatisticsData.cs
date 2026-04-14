using System;
using System.Collections.Generic;

namespace JetInAir.Data
{
    /// <summary>
    /// 统计数据
    /// </summary>
    [Serializable]
    public class StatisticsData : SaveLoadData
    {
        public int enemiesKilled;
        public int itemsCollected;
        public int deaths;
        public int gamesCompleted;
        public float distanceTraveled;
        public Dictionary<string, int> customStats;

        public StatisticsData() : base("game_statistics", SaveLoadDataType.Statistics)
        {
            enemiesKilled = 0;
            itemsCollected = 0;
            deaths = 0;
            gamesCompleted = 0;
            distanceTraveled = 0f;
            customStats = new Dictionary<string, int>();
        }
    }
}