using System;
using UnityEngine;

namespace JetInAir.Character
{
    public class PlayerHealth:MonoBehaviour,ICharacterController
    {
        public FullScreenEffect GetDamageEffects;
        [Header("生命设置")]
        public float maxHealth = 3f;                   // 最大生命值
        public float maxDamage = 1f;                   // 最大伤害值
        private float health;                          // 当前生命值
        public float damage;                           // 当前伤害值 

        private Action OnDie;
        public void TakeDamage(Damage damage)
        {
            health -= damage.Amount;
            if (health <= 0)
            {
                health = 0;
                // 死亡
                // PlayerManager.instance.PlayerDie();
                // GetDamageEffects
            }
        }
        public PlayerController playerController { get; set; }

        public void OnInit()
        {

        }

        public void OnUpdate()
        {

        }

        public void OnEnd()
        {

        }
    }
}