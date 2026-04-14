
using System;
using UnityEngine.Serialization;

namespace JetInAir
{
    /// <summary>
    /// 保存数据类型枚举
    /// </summary>
    public enum SaveLoadDataType
    {
        PlayerData,     // 玩家数据
        GameSettings,   // 游戏设置
        Progress,       // 游戏进度
        Inventory,      // 背包数据
        Statistics,     // 统计信息
        Custom          // 自定义数据
    }
    
    [System.Serializable]
    public class SaveLoadData
    {
        public string saveId;
        public SaveLoadDataType loadDataType;
        public DateTime saveTime;
        public int version = 1;

        protected SaveLoadData(string id, SaveLoadDataType type)
        {
            saveId = id;
            loadDataType = type;
            saveTime = DateTime.Now;
        }
    }
}