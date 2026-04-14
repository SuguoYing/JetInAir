using System;
using JetInAir.Character;
using UnityEngine;

namespace JetInAir.EffectSystem
{
    public class PlayerBullet : MonoBehaviour, IPoolObject
    {
        private float timer;
        public float existTime = 3f; // 增加存在时间

        public int damage;
        public float speed = 10f;
        public SpriteRenderer sr;
        public ObjectPoolBase ObjectPoolBase { get; set; }

        public Rigidbody2D rb;
        
        // 缩放相关字段 - 优化参数
        public float scaleDuration = 0.1f; // 缩短缩放动画时间
        public Vector3 startScale = Vector3.one * 0.3f; // 起始缩放
        public Vector3 endScale = Vector3.one; // 最终缩放
        private float scaleTimer = 0f;
        private bool isScaling = false;
        
        public bool hasRelease;
        
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void OnGet()
        {
            hasRelease = false;
            timer = 0;
            // 初始化缩放动画
            scaleTimer = 0f;
            isScaling = true;
            transform.localScale = startScale;
        }

        public void SetBullet(float speed,float damage)
        {
            
        }
        public void Update()
        {
            if(hasRelease) return;
            
            timer += Time.deltaTime; // 添加这行，之前缺少计时器更新
            
            // 使用刚体移动而不是直接修改transform.position
            if (rb != null)
            {
                rb.velocity = transform.right * speed;
            }
            else
            {
                // 备用移动方式
                transform.position += transform.right * (speed * Time.deltaTime);
            }
            
            if (timer > existTime)
            {
                ObjectPoolBase.Release(gameObject);
                hasRelease = true;
            }
            
            // 处理缩放动画
            if (isScaling)
            {
                scaleTimer += Time.deltaTime;
                float progress = Mathf.Clamp01(scaleTimer / scaleDuration);
                transform.localScale = Vector3.Lerp(startScale, endScale, progress);
        
                if (progress >= 1f)
                {
                    isScaling = false;
                }
            }
        }
        
        public void OnRelease()
        {
            timer = 0;
            isScaling = false;
            transform.localScale = endScale; // 重置为正常大小
            
            // 停止移动
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if(hasRelease) return;
            if (other.CompareTag("Enemy"))
            {
                Damage damageToApply = new Damage(damage);
                var damageReceiver = other.GetComponent<IDamageReceiver>();
                if (damageReceiver != null)
                {
                    damageReceiver.TakeDamage(damageToApply);
                }
                ObjectPoolBase.Release(gameObject);
                hasRelease = true;
            }
        }
    }
}