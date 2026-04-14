namespace JetInAir
{
    /// <summary>
    /// 池对象接口
    /// </summary>
    public interface IPoolObject
    {
        /// <summary>
        /// 所属对象池
        /// </summary>
        ObjectPoolBase ObjectPoolBase { get; set; }
    
        /// <summary>
        /// 从池中获取时调用
        /// </summary>
        void OnGet();
    
        /// <summary>
        /// 释放回池时调用
        /// </summary>
        void OnRelease();
    }
}