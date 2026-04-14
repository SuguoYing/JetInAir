using System;
using UnityEngine;
namespace JetInAir
{
    /// <summary>
    /// 对象池参数配置类
    /// </summary>
    [Serializable]
    public class PoolParameter
    {
        [Header("基础配置")]
        [Tooltip("预制体名称/标识")]
        public string poolName;
    
        [Tooltip("预制体引用")]
        public GameObject prefab;
    
        [Header("容量配置")]
        [Tooltip("初始池大小")]
        public int initialSize = 10;
    
        [Tooltip("最大池大小，0表示无限制")]
        public int maxSize = 50;
    
        [Header("行为配置")]
        [Tooltip("是否允许动态扩展")]
        public bool allowExpand = true;
    
        [Tooltip("对象回收时是否重置Transform")]
        public bool resetTransformOnRelease = true;
    
        [Tooltip("对象获取时是否激活")]
        public bool setActiveOnGet = true;
    
        [Tooltip("对象回收时是否禁用")]
        public bool setActiveOnRelease = false;

        public PoolParameter(string name, GameObject prefab, int initialSize = 10, int maxSize = 50)
        {
            this.poolName = name;
            this.prefab = prefab;
            this.initialSize = initialSize;
            this.maxSize = maxSize;
        }
    }
}