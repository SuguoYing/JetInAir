using UnityEngine;

namespace JetInAir.Character
{
    public class AbilityBase:MonoBehaviour
    {
        public PlayerAbilityManager PlayerAbilityManager { get; set; }
        public float CooldownDuration { get; }
        public float CooldownTimer { get; }
        public bool IsActive { get; set; }
        public virtual void OnStart()
        {
        }
        public virtual void UpdateAbility()
        {
            if(!IsActive) return;
        }
        public virtual void OnEnd()
        {
        }
    }
}