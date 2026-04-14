using UnityEngine;
using JetInAir.EffectSystem;

namespace JetInAir.Character
{
    public class PlayerShooter : MonoBehaviour, ICharacterController
    {
        [Header("射击设置")]
        public Transform bulletPos;                     // 子弹发射位置的Transform组件
        public float shootRate = 0.1f;                 // 射击频率（秒/发）
        public float bulletSpeed = 10f;                // 子弹飞行速度（增加到合理值）
        public PoolParameter bulletPoolParameter;       // 子弹对象池参数配置
        [Header("音效设置")]
        public AudioClip shooterAudio;
        
        private ObjectPool<PlayerBullet> bulletPool;   // 子弹对象池实例
        private float _shooTimer;                       // 射击计时器
        public PlayerController playerController { get; set; }
        public void OnInit()
        {
            bulletPool = ObjectPoolManager.Instance.CreatePool<PlayerBullet>(bulletPoolParameter);
        }
        
        public void OnUpdate()
        {
            if (Input.GetMouseButton(0))
            {
                FireShooter();
            }
        }

        private void FireShooter()
        {
            _shooTimer += Time.deltaTime;
            if (_shooTimer >= shootRate)
            {
                // 从对象池获取子弹
                GameObject bullet = bulletPool.Get();
                if (bullet != null && bulletPos != null)
                {
                    // 设置子弹位置和旋转
                    bullet.transform.position = bulletPos.position;
                    bullet.transform.rotation = bulletPos.rotation;
                    
                    var comp = bullet.GetComponent<PlayerBullet>();
                    // 设置子弹速度 - 使用bulletSpeed参数
                    comp.speed = bulletSpeed;
                    
                    // 播放射击音效
                    if (shooterAudio != null)
                    {
                        // AudioManager.Instance.PlaySFX(shooterAudio);
                    }
                }
                // 重置射击计时器
                _shooTimer = 0f;
            }
        }
        public void OnEnd()
        {
            
        }
    }
}