using UnityEngine;

namespace JetInAir.Character
{
    public class BasicShipBoss:MonoBehaviour,IAI
    {
        public bool Activate { get; set; }
        public void Init()
        {
            throw new System.NotImplementedException();
        }

        public void TakeDamage(Damage damage)
        {
            throw new System.NotImplementedException();
        }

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