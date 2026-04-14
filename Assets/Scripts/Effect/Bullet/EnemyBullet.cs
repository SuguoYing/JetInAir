using JetInAir.Character;
using UnityEngine;
using JetInAir.EffectSystem;

namespace JetInAir.Factory
{
    public class EnemyBullet : MonoBehaviour, IPoolObject
    {
        [Header("子弹设置")]
        public float speed = 8f;
        public int damage = 1;
        public float lifetime = 3f;
        public LayerMask collisionMask = ~0;
        
        [Header("组件")]
        public Rigidbody2D rb;
        public SpriteRenderer spriteRenderer;
        public TrailRenderer trailRenderer;
        
        private float timer;
        private bool isActive;
        
        public ObjectPoolBase ObjectPoolBase { get; set; }
        
        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        public void OnGet()
        {
            isActive = true;
            timer = 0f;
            
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
            
            if (trailRenderer != null)
                trailRenderer.Clear();
        }
        
        public void OnRelease()
        {
            isActive = false;
            if (rb != null)
                rb.velocity = Vector2.zero;
        }
        
        private void Update()
        {
            if (!isActive) return;
            
            timer += Time.deltaTime;
            if (timer >= lifetime)
            {
                ObjectFactory.Instance.RecycleBullet(this);
            }
        }
        
        private void FixedUpdate()
        {
            if (!isActive || rb == null) return;
            
            // 使用刚体移动
            rb.velocity = transform.right * speed;
        }
        
        public void SetBulletParameters(float newSpeed, int newDamage)
        {
            speed = newSpeed;
            damage = newDamage;
        }
        
        public void SetDirection(Vector2 direction)
        {
            if (rb != null)
            {
                transform.right = direction;
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActive) return;
            
            // 检查碰撞层
            if (((1 << other.gameObject.layer) & collisionMask) != 0)
            {
                // 检查是否是玩家
                if (other.CompareTag("Player"))
                {
                    IDamageReceiver damageReceiver = other.GetComponent<IDamageReceiver>();
                    if (damageReceiver != null)
                    {
                        damageReceiver.TakeDamage(new Damage(damage));
                    }
                }
                
                // 释放子弹
                ObjectFactory.Instance.RecycleBullet(this);
            }
        }
        
        private void OnBecameInvisible()
        {
            // 离开屏幕时释放
            if (isActive)
            {
                ObjectFactory.Instance.RecycleBullet(this);
            }
        }
    }
}