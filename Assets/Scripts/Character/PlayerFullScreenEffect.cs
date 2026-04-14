using System;
using System.Collections.Generic;
using UnityEngine;

namespace JetInAir.Character
{
    public enum FullScreenEffectType
    {
        DestroyEnemy,
        CloseExplosions,
        GetDamage,
    }
    [Serializable]
    public class FullScreenEffect
    {
        public FullScreenEffectType type;
        public int value;
    }
    public class PlayerFullScreenEffect : MonoBehaviour, ICharacterController
    {
        //击败敌机时，全屏特效List<>
        //收到攻击时，全屏特效
        //敌机爆炸范围过近，全屏闪白特效

        public List<FullScreenEffect> DestroyEnemyEffects;
        public FullScreenEffect CloseExplosionsEffects;

        
        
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