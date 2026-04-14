using System;
using System.Collections.Generic;

namespace JetInAir.Data
{
    /// <summary>
    /// 游戏进度数据
    /// </summary>
    [Serializable]
    public class ProgressData : SaveLoadData
    {
        public string currentScene;
        public int currentLevel;
        public List<string> completedLevels;
        public List<string> unlockedAchievements;
        public float playTime;
        public DateTime lastPlayed;

        public ProgressData() : base("game_progress", SaveLoadDataType.Progress)
        {
            currentScene = "MainMenu";
            currentLevel = 1;
            completedLevels = new List<string>();
            unlockedAchievements = new List<string>();
            playTime = 0f;
            lastPlayed = DateTime.Now;
        }
    }
}