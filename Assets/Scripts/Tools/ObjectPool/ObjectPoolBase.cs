using System.Collections.Generic;
using UnityEngine;

namespace JetInAir
{
    /// <summary>
    /// 对象池基类
    /// </summary>
    public abstract class ObjectPoolBase
    {
        public string PoolName { get; protected set; }
        public int CountAll { get; protected set; }
        public int CountActive => CountAll - CountInactive;
        public int CountInactive => stack.Count;
    
        protected Stack<GameObject> stack;
        protected GameObject prefab;
        protected int maxSize;
        protected bool allowExpand;
        protected bool resetTransformOnRelease;
        protected bool setActiveOnGet;
        protected bool setActiveOnRelease;
        protected GameObject container;
    
        public abstract GameObject Get();
        public abstract void Release(GameObject element);
        public abstract void Clear();
    }
}