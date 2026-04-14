using UnityEngine;

namespace JetInAir.Character
{
    /// <summary>
    /// 线性导弹类
    /// </summary>
    public class LinearMissile:MonoBehaviour,IPoolObject
    {
        public ObjectPoolBase ObjectPoolBase { get; set; }
        public void OnGet()
        {
            throw new System.NotImplementedException();
        }

        public void OnRelease()
        {
            throw new System.NotImplementedException();
        }
    }
}