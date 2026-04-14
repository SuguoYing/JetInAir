using UnityEngine;
using JetInAir.Character;

namespace JetInAir.EffectSystem
{
    public class HomingMissile : MonoBehaviour, IPoolObject
    {
        public float speed = 10f;
        public float rotateSpeed = 360f;
        public float lifetime = 3f;
        public int damage = 2;
        public Rigidbody2D rb;
        private float timer;
        private Transform target;
        public ObjectPoolBase ObjectPoolBase { get; set; }

        void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
        }

        public void OnGet()
        {
            timer = 0f;
            AcquireTarget();
        }

        public void OnRelease()
        {
            if (rb != null) rb.velocity = Vector2.zero;
            target = null;
        }

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= lifetime)
            {
                ObjectPoolBase?.Release(gameObject);
            }
        }

        void FixedUpdate()
        {
            if (rb == null) return;
            if (target == null)
            {
                AcquireTarget();
            }
            Vector2 dir = target != null ? (target.position - transform.position).normalized : (Vector2)transform.right;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float current = transform.eulerAngles.z;
            float newAngle = Mathf.LerpAngle(current, angle, Time.fixedDeltaTime * (rotateSpeed / 360f));
            transform.rotation = Quaternion.Euler(0, 0, newAngle);
            rb.velocity = transform.right * speed;
        }

        void AcquireTarget()
        {
            var enemies = GameObject.FindGameObjectsWithTag("Enemy");
            float best = float.MaxValue;
            Transform bestT = null;
            for (int i = 0; i < enemies.Length; i++)
            {
                float d = (enemies[i].transform.position - transform.position).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    bestT = enemies[i].transform;
                }
            }
            target = bestT;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                var r = other.GetComponent<IDamageReceiver>();
                if (r != null)
                {
                    r.TakeDamage(new Damage(damage));
                }
                ObjectPoolBase?.Release(gameObject);
            }
        }
    }
}