using System;
using UnityEngine;

namespace JetInAir.Character
{
    /// <summary>
    /// 追踪导弹 - 使用二次贝塞尔曲线实现平滑跟踪（无Rigidbody版本）
    /// </summary>
    public class TrackMissile : MonoBehaviour, IPoolObject
    {
        // 引用缓存
        private Transform _transform;
        private Transform _target;
        
        // 飞行参数
        private float _speed;
        private float _turnSpeed;
        private int _damage;
        
        // 贝塞尔曲线参数
        private Vector3 _startPos;
        private Vector3 _midPos;    // 曲线控制点
        private Vector3 _endPos;    // 目标位置
        private float _curveT = 0f; // 曲线插值参数 (0-1)
        private float _curveSpeed;  // 曲线插值速度
        
        // 生命周期
        private float _lifeTime;
        private float _maxLifeTime;
        
        // 搜索参数
        private float _searchRadius = 5f;
        private bool _isHoming = false;
        
        // 对象池
        public ObjectPoolBase ObjectPoolBase { get; set; }

        // 搜索用的临时数组（避免GC）
        private Collider2D[] _searchResults = new Collider2D[8];
        
        void Awake()
        {
            _transform = transform;
        }
        public void Init(Vector3 startPos, Transform target, float speed, float turnSpeed, int damage, float maxLifeTime)
        {
            _transform.position = startPos;
            _target = target;
            _speed = speed;
            _turnSpeed = turnSpeed;
            _damage = damage;
            _maxLifeTime = maxLifeTime;
            _lifeTime = 0f;
            
            // 初始化贝塞尔曲线
            _startPos = startPos;
            _endPos = target != null ? target.position : startPos + _transform.right * 10f;
            _midPos = CalculateControlPoint(_startPos, _endPos, turnSpeed, speed);
            
            _curveT = 0f;
            float distance = Vector3.Distance(_startPos, _endPos);
            _curveSpeed = distance > 0 ? _speed / distance * 0.5f : 1f;
            
            _isHoming = target != null;
            gameObject.SetActive(true);
        }

        void FixedUpdate()
        {
            _lifeTime += Time.fixedDeltaTime;
            
            if (_lifeTime >= _maxLifeTime)
            {
                Release();
                return;
            }

            if (_isHoming && _target != null && _target.gameObject.activeSelf)
            {
                // 更新目标位置并重新计算曲线
                _endPos = _target.position;
                _midPos = CalculateControlPoint(_transform.position, _endPos, _turnSpeed, _speed);
                
                // 计算曲线进度
                float remainingDist = Vector3.Distance(_transform.position, _endPos);
                _curveSpeed = remainingDist > 0 ? _speed / remainingDist * 0.5f : 1f;
                
                // 沿贝塞尔曲线移动
                _curveT += _curveSpeed * Time.fixedDeltaTime;
                _curveT = Mathf.Clamp01(_curveT);
                
                Vector3 newPos = CalculateQuadraticBezierPoint(_curveT, _startPos, _midPos, _endPos);
                
                // 计算方向并旋转
                Vector3 direction = (newPos - _transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    _transform.rotation = Quaternion.Euler(0, 0, angle);
                }
                
                // 移动到目标位置
                _transform.position = newPos;
                
                // 更新起点为当前位置
                _startPos = _transform.position;
                
                // 重置曲线参数以保持平滑
                if (_curveT >= 1f)
                {
                    _curveT = 0f;
                }
            }
            else
            {
                // 无目标时直线飞行并搜索
                _transform.Translate(Vector3.right * (_speed * Time.fixedDeltaTime), Space.Self);
                
                // 搜索敌人
                SearchForTarget();
                _isHoming = _target != null;
            }
        }

        private void SearchForTarget()
        {
            int hitCount = Physics2D.OverlapCircleNonAlloc(
                _transform.position,
                _searchRadius,
                _searchResults,
                LayerMask.GetMask("Enemy")
            );

            if (hitCount <= 0)
            {
                return;
            }
            for (int i = 0; i < hitCount; i++)
            {
                if (_searchResults[i] != null && _searchResults[i].gameObject.activeSelf)
                {
                    _target = _searchResults[i].transform;
                    _startPos = _transform.position;
                    _endPos = _target.position;
                    _midPos = CalculateControlPoint(_startPos, _endPos, _turnSpeed, _speed);
                    _curveT = 0f;
                        
                    float distance = Vector3.Distance(_startPos, _endPos);
                    _curveSpeed = distance > 0 ? _speed / distance * 0.5f : 1f;
                        
                    break;
                }
            }
        }

        private Vector3 CalculateControlPoint(Vector3 start, Vector3 end, float turnSpeed, float speed)
        {
            Vector3 direction = (end - start).normalized;
            Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward).normalized;
            
            float distance = Vector3.Distance(start, end);
            float curveAmount = Mathf.Clamp01(turnSpeed / speed) * 0.3f;
            
            Vector3 midPoint = (start + end) * 0.5f;
            return midPoint + perpendicular * (distance * curveAmount);
        }

        private Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
        {
            float u = 1f - t;
            float tt = t * t;
            float uu = u * u;
            return uu * p0 + 2f * u * t * p1 + tt * p2;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var enemy = other.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                Damage damageInfo = new Damage(_damage, DamageType.Missile, _transform.position);
                enemy.TakeDamage(damageInfo);
                // ParticleManager.Instance?.PlayExplosion(_transform.position);
                Release();
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
            {
                // ParticleManager.Instance?.PlayExplosion(_transform.position);
                Release();
            }
        }

        public void Release()
        {
            _target = null;
            gameObject.SetActive(false);
            ObjectPoolBase?.Release(gameObject);
        }

        public void OnGet()
        {
            _lifeTime = 0f;
            _curveT = 0f;
            _isHoming = false;
            _target = null;
        }

        public void OnRelease()
        {
            _target = null;
        }
    }
}