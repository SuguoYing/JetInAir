using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using JetInAir.Factory;

namespace JetInAir.Character
{
    public class TrackingMissileAbility : AbilityBase
    {
        public int Amount { get; set; }
        public int availableAmount { get; set; }
        public bool HasAvailableMissile;
        
        [Header("基础配置")]
        public GameObject missilePrefab;            // 导弹预制体
        public float fireRate = 0.5f;               // 发射间隔
        public int burstCount = 3;                  // 齐射数量

        [Header("导弹参数")]
        public float missileSpeed = 15f;            // 飞行速度
        public float turnSpeed = 180f;              // 转向速度
        public int damage = 25;                  // 单发伤害
        public float maxTrackingRange = 15f;        // 最大追踪距离

        public float maxLifeTime = 5f;
        private float lastFireTime;                 // 上次发射时间
        public TrackingMissileAbility(PlayerAbilityManager manager)
        {
            PlayerAbilityManager = manager;
        }

        public override void OnStart()
        {
            Debug.Log("TrackingMissileAbility is Start");
        }

        public override void UpdateAbility()
        {
            base.UpdateAbility();
            // Q键激活技能
            if (Input.GetKeyDown(KeyCode.Q))
            {
                Activate();
            }
        }

        public void Activate()
        {
            if (Time.time - lastFireTime < fireRate) return; // 冷却检查
            
            lastFireTime = Time.time;
            FireMissiles();
        }

        /// <summary>
        /// 发射导弹群
        /// </summary>
        private void FireMissiles()
        {
            var target = FindNearestEnemy();
            Vector3 firePos = PlayerAbilityManager.fireOrigin.position;
            Quaternion baseRotation = PlayerAbilityManager.fireOrigin.rotation;

            // 发射一组导弹
            for (int i = 0; i < burstCount; i++)
            {
                // 计算扇形发射角度
                float angleOffset = (i - (burstCount - 1) / 2f) * 10f;
                Quaternion rotation = baseRotation * Quaternion.Euler(0, 0, angleOffset);

                var missile = ObjectFactory.Instance.ProduceMissile(OrdinaryAbilityType.TrackingMissile,firePos, rotation);
                var missileController = missile.GetComponent<TrackMissile>() ?? missile.AddComponent<TrackMissile>();
                
                missileController.Init(transform.position,target,missileSpeed,turnSpeed,damage,maxLifeTime);
            }
        }

        /// <summary>
        /// 查找最近敌人
        /// </summary>
        private Transform FindNearestEnemy()
        {
            Collider2D[] results = new Collider2D[10];
            var size = Physics2D.OverlapCircleNonAlloc(PlayerAbilityManager.fireOrigin.position, maxTrackingRange, results, LayerMask.GetMask("Enemy"));

            if (size == 0) return null;

            return results
                .OrderBy(e => Vector2.Distance(PlayerAbilityManager.fireOrigin.position, e.transform.position))
                .First()
                .transform;
        }
        
    }
}