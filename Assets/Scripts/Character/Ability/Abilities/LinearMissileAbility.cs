
using JetInAir.Factory;
using UnityEngine;

namespace JetInAir.Character
{
    public class LinearMissileAbility:AbilityBase
    {
        public Transform fireOrigin;
        public readonly OrdinaryAbilityType AbilityType = OrdinaryAbilityType.LinearMissile;
        public LinearMissileAbility(PlayerAbilityManager playerAbilityManager)
        {
            PlayerAbilityManager = playerAbilityManager;
        }
        private void FireMissile()
        {
            // if (fireOrigin == null) return;
            // var obj = AbilityFactory.Instance.ProduceMissile(AbilityType);
            // if (obj == null) return;
            // obj.transform.position = fireOrigin.position;
            // obj.transform.right = fireOrigin.right;
        }
    }
}