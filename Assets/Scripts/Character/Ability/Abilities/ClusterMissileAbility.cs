using JetInAir.Factory;
using UnityEngine;

namespace JetInAir.Character
{
    /// <summary>
    /// 集束导弹
    /// </summary>
    public class ClusterMissileAbility:AbilityBase
    {
        public Transform fireOrigin;
        public readonly OrdinaryAbilityType AbilityType = OrdinaryAbilityType.TrackingMissile;

        public ClusterMissileAbility(PlayerAbilityManager playerAbilityManager)
        {
            this.PlayerAbilityManager = playerAbilityManager;
        }
        
        private void FireCluster(int count)
        {
            // if (fireOrigin == null) return;
            // float spread = 15f;
            // for (int i = 0; i < count; i++)
            // {
            //     var obj = AbilityFactory.Instance.ProduceMissile(AbilityType);
            //     if (obj == null) continue;
            //     obj.transform.position = fireOrigin.position;
            //     float offset = Random.Range(-spread, spread);
            //     obj.transform.right = Quaternion.Euler(0, 0, offset) * fireOrigin.right;
            // }
        }
    }
}