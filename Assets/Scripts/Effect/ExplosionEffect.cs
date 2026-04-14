using UnityEngine;

namespace JetInAir.EffectSystem
{
    public class ExplosionEffect:MonoBehaviour,IPoolObject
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