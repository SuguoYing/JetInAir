using JetInAir.Character;
using JetInAir.EffectSystem;
using UnityEngine;
using System.Collections.Generic;
using JetInAir.Character.Enemy;

namespace JetInAir.Factory
{
    public class ObjectFactory : MonoSingleton<ObjectFactory>
    {
        #region Enemy Entity

        [Header("敌人预制体")]
        public GameObject basicEnemyPrefab;
        public GameObject coldEnemyPrefab;
        public GameObject homingEnemyPrefab;
        public GameObject threeBulletEnemyPrefab;
        
        [Header("特效预制体")]
        public GameObject explosionPrefab;
        public GameObject enemyBulletPrefab;
        
        [Header("对象池设置")]
        public PoolParameter explosionPoolParameter;
        public PoolParameter enemyBulletPoolParameter;
        public PoolParameter basicEnemyPoolParameter;
        

        private ObjectPool<EnemyBullet> enemyBulletPool;
        private ObjectPool<BasicEnemy> basicEnemyPool;
        
        private Dictionary<EnemyType, GameObject> enemyPrefabMap;
        
        private void Initialize()
        {
            // 初始化对象池
            explosionPool = ObjectPoolManager.Instance.CreatePool<ExplosionEffect>(explosionPoolParameter);
            enemyBulletPool = ObjectPoolManager.Instance.CreatePool<EnemyBullet>(enemyBulletPoolParameter);
            basicEnemyPool = ObjectPoolManager.Instance.CreatePool<BasicEnemy>(basicEnemyPoolParameter);
            
            // 初始化敌人预制体映射
            enemyPrefabMap = new Dictionary<EnemyType, GameObject>
            {
                { EnemyType.Basic, basicEnemyPrefab },
                { EnemyType.Cold, coldEnemyPrefab },
                { EnemyType.Homing, homingEnemyPrefab },
                { EnemyType.ThreeBullet, threeBulletEnemyPrefab }
            };
        }
        

        
        /// <summary>
        /// 获取敌人子弹
        /// </summary>
        public EnemyBullet ProductionEnemyBullet(Vector3 position, Quaternion rotation, float speed, int damage = 1)
        {
            if (enemyBulletPool == null) return null;
            
            GameObject bulletObj = enemyBulletPool.Get();
            if (bulletObj != null)
            {
                bulletObj.transform.position = position;
                bulletObj.transform.rotation = rotation;
                
                EnemyBullet bullet = bulletObj.GetComponent<EnemyBullet>();
                if (bullet != null)
                {
                    // bullet.SetBulletParameters(speed, damage);
                    return bullet;
                }
            }
            
            return null;
        }
        
        /// <summary>
        /// 生成敌人
        /// </summary>
        public EnemyBase ProductionEnemy(Vector3 position, Quaternion rotation, Vector3 velocity, EnemyType enemyType)
        {
            GameObject enemyPrefab = GetEnemyPrefab(enemyType);
            if (enemyPrefab == null)
            {
                Debug.LogError($"未找到敌人类型 {enemyType} 的预制体");
                return null;
            }
            
            GameObject enemyObj = null;
            
            // 基础敌人使用对象池，其他类型直接实例化
            if (enemyType == EnemyType.Basic && basicEnemyPool != null)
            {
                enemyObj = basicEnemyPool.Get();
            }
            else
            {
                enemyObj = Instantiate(enemyPrefab);
            }
            
            if (enemyObj != null)
            {
                enemyObj.transform.position = position;
                enemyObj.transform.rotation = rotation;
                
                EnemyBase enemy = enemyObj.GetComponent<EnemyBase>();
                if (enemy != null)
                {
                    enemy.Init();
                    
                    // 设置初始速度
                    Rigidbody2D rb = enemyObj.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        rb.velocity = velocity;
                    }
                    
                    return enemy;
                }
            }
            
            return null;
        }
        
        /// <summary>
        /// 释放敌人回对象池
        /// </summary>
        public void RecycleEnemy(EnemyBase enemy)
        {
            if (enemy == null) return;
            
            if (enemy is BasicEnemy && basicEnemyPool != null)
            {
                basicEnemyPool.Release(enemy.gameObject);
            }
            else
            {
                Destroy(enemy.gameObject);
            }
        }
        
        /// <summary>
        /// 释放子弹回对象池
        /// </summary>
        public void RecycleBullet(EnemyBullet bullet)
        {
            if (enemyBulletPool != null && bullet != null)
            {
                enemyBulletPool.Release(bullet.gameObject);
            }
        }
        
        private GameObject GetEnemyPrefab(EnemyType enemyType)
        {
            if (enemyPrefabMap.ContainsKey(enemyType))
            {
                return enemyPrefabMap[enemyType];
            }
            return null;
        }
        
        /// <summary>
        /// 批量生成敌人
        /// </summary>
        public List<EnemyBase>  ProductionEnemyGroup(Vector3 centerPosition, int count, float radius, EnemyType enemyType)
        {
            List<EnemyBase> enemies = new List<EnemyBase>();
            
            for (int i = 0; i < count; i++)
            {
                // 计算圆形分布位置
                float angle = i * (360f / count) * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
                Vector3 spawnPosition = centerPosition + offset;
                
                // 计算朝向中心的旋转
                Quaternion rotation = Quaternion.LookRotation(Vector3.forward, -offset.normalized);
                
                EnemyBase enemy = ProductionEnemy(spawnPosition, rotation, Vector3.zero, enemyType);
                if (enemy != null)
                {
                    enemies.Add(enemy);
                }
            }
            
            return enemies;
        }

        #endregion

        #region Ability Entity

        public PoolParameter linearMissilePara;
        public PoolParameter trackMissilePara;
        private ObjectPool<LinearMissile> linearMissilePool;
        private ObjectPool<TrackMissile> trackMissilePool;
        public GameObject ProduceMissile(OrdinaryAbilityType type,Vector3 pos,Quaternion rotation)
        {
            var obj = type switch
            {
                OrdinaryAbilityType.LinearMissile => linearMissilePool.Get(),
                OrdinaryAbilityType.TrackingMissile => trackMissilePool.Get(),
                _ => null
            };
            if (obj != null)
            {
                obj.transform.position = pos;
                obj.transform.rotation = rotation;
            }
            return obj;
        }

        #endregion


        #region Effect Entity

        private ObjectPool<ExplosionEffect> explosionPool;
        /// <summary>
        /// 获取爆炸特效
        /// </summary>
        public void ProductionExplosion(Vector3 position, Vector3 direction)
        {
            if (explosionPool == null) return;
            
            GameObject explosion = explosionPool.Get();
            if (explosion != null)
            {
                explosion.transform.position = position;
                explosion.transform.rotation = Quaternion.LookRotation(direction);
                
                // 设置爆炸参数
                ExplosionEffect effect = explosion.GetComponent<ExplosionEffect>();
                if (effect != null)
                {
                    // effect.SetExplosionParameters(1f, 1f);
                }
            }
        }
        #endregion
    }
}