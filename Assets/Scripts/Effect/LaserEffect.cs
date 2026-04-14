using UnityEngine;
using JetInAir.Character;

namespace JetInAir.EffectSystem
{
    public class LaserEffect : MonoBehaviour, IPoolObject
    {
        public float width = 0.1f;
        public float distance = 12f;
        public int damagePerTick = 1;
        public LayerMask mask = ~0;
        private LineRenderer lr;
        private Transform origin;
        private float duration;
        private float timer;
        private bool active;
        public ObjectPoolBase ObjectPoolBase { get; set; }

        void Awake()
        {
            lr = GetComponent<LineRenderer>();
            if (lr == null) lr = gameObject.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.startWidth = width;
            lr.endWidth = width;
            lr.enabled = false;
        }

        public void Activate(Transform o, float d)
        {
            origin = o;
            duration = d;
            timer = 0f;
            active = true;
            lr.enabled = true;
        }

        public void OnGet()
        {
            timer = 0f;
            active = false;
            lr.enabled = false;
        }

        public void OnRelease()
        {
            active = false;
            lr.enabled = false;
            origin = null;
        }

        void Update()
        {
            if (!active || origin == null)
            {
                return;
            }
            timer += Time.deltaTime;
            if (timer >= duration)
            {
                ObjectPoolBase?.Release(gameObject);
                return;
            }
            Vector3 start = origin.position;
            Vector3 dir = origin.right;
            Vector3 end = start + dir * distance;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
            RaycastHit2D[] hits = Physics2D.RaycastAll(start, dir, distance, mask);
            for (int i = 0; i < hits.Length; i++)
            {
                var h = hits[i];
                if (h.collider != null && h.collider.CompareTag("Enemy"))
                {
                    var r = h.collider.GetComponent<IDamageReceiver>();
                    if (r != null)
                    {
                        r.TakeDamage(new Damage(damagePerTick));
                    }
                }
            }
        }
    }
}