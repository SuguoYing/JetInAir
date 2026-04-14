using System.Collections.Generic;

namespace JetInAir.Data
{
    [System.Serializable]
    public class LevelData
    {
        public int levelId;
        public string levelName;
        public string levelDescription;
        public bool hasUnlock;
        public bool hasPass;
        public string levelConfigureName;
        public int levelScore;
        public int levelTime;
    }
    [System.Serializable]
    public class LevelListData : SaveLoadData
    {
        public List<LevelData> levels;
        protected LevelListData(string id, SaveLoadDataType type) : base(id, type)
        {
        }
    }
}