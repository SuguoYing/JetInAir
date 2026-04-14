using System;
using UnityEngine;
using UnityEngine.Events;
using JetInAir.Factory;
using JetInAir.Character.Enemy;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace JetInAir.Character
{
    
    /// <summary>
    /// 敌人的基类，继承自AIBase。定义了敌人的基本属性、行为逻辑以及与玩家交互的方式。
    /// 包括移动控制、射击机制、目标检测等功能。
    /// </summary>
    public class EnemyBase : MonoBehaviour, IAI
    {
        [Header("敌人基础设置")]
        public EnemyType enemyType = EnemyType.Basic; // 当前敌人的类型
        public int damage = 1;                        // 对玩家造成的伤害值
        public float curSpeed;                        // 当前速度
        public float maxSpeed = 5f;                   // 最大速度
        public float acceleration = 2f;               // 加速度

        [Header("攻击设置")]
        protected float bulletTimer = 0f;             // 射击计时器
        public float fireRate = 1f;                   // 射击频率（秒）
        public float bulletSpeed = 8f;                // 子弹速度
        public int bulletDamage = 1;                  // 子弹伤害

        [Header("检测设置")]
        public float detectAngle = 35f;               // 检测角度范围
        public float detectRadius = 10f;              // 检测半径
        protected float distToTarget = 0f;            // 到目标的距离
        protected Vector2 dirToTarget = Vector2.zero; // 到目标的方向向量
        protected Vector2 dirToShoot = Vector2.zero;  // 射击方向
        protected float targetAngle;                  // 目标相对于本体的角度

        [Header("引用组件")]
        public Transform planeModel;                  // 飞机模型变换对象
        public Material[] materials;                  // 材质数组
        public AudioClip fireClip;                    // 开火音效
        public Transform tailGasPos;                  // 尾气位置
        public Transform[] firePoints;                // 发射点数组

        public Action<GameObject> OnDeath;
        [Header("状态")]
        public bool canMove = true;                   // 是否可以移动
        public bool canShoot = true;                  // 是否可以开火

        [Header("组件")]
        public Rigidbody2D rb;                        // 刚体组件
        public Collider2D hitCollider;                // 受击碰撞器

        [Header("生命")]
        public int maxHealth = 3;
        protected int currentHealth;
        protected bool isActive;
        protected bool isDead;

        [Header("行为参数")]
        public float rotationLerp = 2f;
        public float chaseDistance = 6f;
        public float changeDirectionInterval = 2f;

        protected Transform target;                   // 当前追踪的目标
        protected UnityAction moveFunc = null;        // 移动委托（弃用）
        protected UnityAction fireFunc = null;        // 射击委托（弃用）

        protected FSM<EnemyBase> fsm;

        public bool Activate { get; set; }

        /// <summary>
        /// 初始化敌人实例，包括设定初始目标、配置行为函数等。
        /// </summary>
        public virtual void Init()
        {
            SetTarget();           // 设置追踪目标
            SetupBehavior();       // 配置具体的行为模式

            // 初始化当前速度为最大速度
            curSpeed = maxSpeed;

            // 初始化生命与活动状态
            currentHealth = maxHealth;
            isActive = true;
            isDead = false;

            if (hitCollider != null) hitCollider.enabled = true;
            if (rb == null) rb = GetComponent<Rigidbody2D>();

            // 初始化状态机
            if (fsm == null)
            {
                fsm = new FSM<EnemyBase>(this);
                fsm.RegisterState<PatrolState>();
                fsm.RegisterState<SeekState>();
                fsm.RegisterState<AttackState>();
                fsm.RegisterState<DeadState>();
                fsm.ChangeStateImmediate<PatrolState>();
            }
        }

        /// <summary>
        /// 每帧更新逻辑，执行检查目标、更新计时器及调用行为函数。
        /// </summary>
        protected virtual void Update()
        {
            if (!isActive || isDead) return;
            CheckTarget();
            UpdateTimers();
            fsm?.Update(Time.deltaTime);
        }

        /// <summary>
        /// 固定时间步长的物理更新，在此应用实际的刚体运动。
        /// </summary>
        protected virtual void FixedUpdate()
        {
            if (!isActive || isDead) return;
            fsm?.FixedUpdate(Time.fixedDeltaTime);
            if (!canMove) return;
            if (rb != null)
            {
                ApplyMovement();
            }
        }

        /// <summary>
        /// 虚拟方法：由子类实现以设置特定的行为方式。
        /// </summary>
        protected virtual void SetupBehavior()
        {
            // 子类重写此方法来设置特定行为
        }

        /// <summary>
        /// 查找并设置要追踪的目标，默认是查找标签为"Player"的游戏对象。
        /// </summary>
        protected virtual void SetTarget()
        {
            if (target == null)
            {
                if (GameManager.Instance != null && GameManager.Instance.player != null)
                {
                    target = GameManager.Instance.player;
                }
                else
                {
                    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                    if (playerObj != null)
                    {
                        target = playerObj.transform;
                    }
                }
            }
        }

        /// <summary>
        /// 检查目标是否存在，并计算其距离和方向信息；若在检测范围内则触发OnTargetDetected事件。
        /// </summary>
        protected virtual void CheckTarget()
        {
            if (target != null)
            {
                Vector3 toTarget = target.position - transform.position;
                distToTarget = toTarget.magnitude;
                dirToTarget = toTarget.normalized;

                // 计算目标角度（处理所有象限）
                targetAngle = Mathf.Atan2(dirToTarget.y, dirToTarget.x) * Mathf.Rad2Deg;

                // 检查是否在检测范围内
                if (distToTarget <= detectRadius)
                {
                    float angleToTarget = Vector2.Angle(transform.right, dirToTarget);
                    if (angleToTarget <= detectAngle)
                    {
                        // 目标在检测范围内
                        OnTargetDetected();
                    }
                }
            }
        }

        /// <summary>
        /// 当目标被检测到时调用的方法，可由子类重写以扩展功能。
        /// </summary>
        protected virtual void OnTargetDetected()
        {
            // 目标进入检测范围时的处理
        }

        /// <summary>
        /// 更新各类计时器，例如射击冷却时间。
        /// </summary>
        protected virtual void UpdateTimers()
        {
            if (canShoot)
            {
                bulletTimer += Time.deltaTime;
            }
        }

        /// <summary>
        /// 默认移动行为：沿当前朝向直线前进。
        /// </summary>
        protected virtual void MoveBehavior()
        {
            // 基础移动行为 - 直线前进
            dirToShoot = transform.right;
        }

        /// <summary>
        /// 默认射击行为：如果满足条件就发射子弹。
        /// </summary>
        protected virtual void FireBehavior()
        {
            if (canShoot && bulletTimer >= fireRate && target != null && distToTarget <= detectRadius)
            {
                Fire();              // 实际发射子弹
                bulletTimer = 0f;    // 重置射击计时器
            }
        }

        /// <summary>
        /// 创建并发射一个或多个敌人子弹。
        /// </summary>
        protected virtual void Fire()
        {
            if (firePoints == null || firePoints.Length == 0) return;

            foreach (Transform firePoint in firePoints)
            {
                if (firePoint != null)
                {
                    EnemyBullet bullet = ObjectFactory.Instance.ProductionEnemyBullet(
                        firePoint.position,
                        firePoint.rotation,
                        bulletSpeed,
                        bulletDamage
                    );

                    if (bullet != null)
                    {
                        // 设置子弹方向
                        bullet.SetDirection(firePoint.right);
                    }
                }
            }

            // 播放射击音效
            if (fireClip != null)
            {
                // AudioManager.Instance.PlaySFX(fireClip);
            }
        }

        /// <summary>
        /// 根据当前方向和速度将力作用于刚体上，实现平滑移动。
        /// </summary>
        protected virtual void ApplyMovement()
        {
            // 应用移动力
            Vector2 movement = dirToShoot * curSpeed;
            rb.velocity = movement;

            // 限制最大速度
            if (rb.velocity.magnitude > maxSpeed)
            {
                rb.velocity = rb.velocity.normalized * maxSpeed;
            }
        }

        /// <summary>
        /// 平滑地旋转机体使其面向目标方向。
        /// </summary>
        protected virtual void RotateTowardsTarget()
        {
            if (target != null)
            {
                // 平滑旋转朝向目标
                float currentAngle = transform.eulerAngles.z;
                float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * rotationLerp);
                transform.rotation = Quaternion.Euler(0, 0, newAngle);
            }
        }

        /// <summary>
        /// 在编辑器中选中该物体时绘制辅助可视化图形，如检测区域。
        /// </summary>
        protected virtual void OnDrawGizmosSelected()
        {
            // 绘制检测范围
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRadius);

            // 绘制检测角度边界线
            Vector3 leftBound = Quaternion.Euler(0, 0, detectAngle) * transform.right * detectRadius;
            Vector3 rightBound = Quaternion.Euler(0, 0, -detectAngle) * transform.right * detectRadius;

            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, leftBound);
            Gizmos.DrawRay(transform.position, rightBound);
        }

        // 公共方法

        /// <summary>
        /// 启用或禁用敌人的移动能力。
        /// </summary>
        /// <param name="enable">true表示启用移动，false表示停止移动</param>
        public void SetMovement(bool enable)
        {
            canMove = enable;
            if (rb != null && !enable)
            {
                rb.velocity = Vector2.zero;
            }
        }

        /// <summary>
        /// 启用或禁用敌人的射击能力。
        /// </summary>
        /// <param name="enable">true表示允许射击，false表示禁止射击</param>
        public void SetShooting(bool enable)
        {
            canShoot = enable;
        }

        /// <summary>
        /// 敌人从池中取出后初始化状态。
        /// </summary>
        public virtual void OnSpawn()
        {
            isActive = true;
            isDead = false;
            currentHealth = maxHealth;

            if (hitCollider != null)
                hitCollider.enabled = true;

            if (fsm == null)
            {
                fsm = new FSM<EnemyBase>(this);
                fsm.RegisterState<PatrolState>();
                fsm.RegisterState<SeekState>();
                fsm.RegisterState<AttackState>();
                fsm.RegisterState<DeadState>();
            }
            fsm.ChangeStateImmediate<PatrolState>();
        }

        /// <summary>
        /// 敌人死亡或回收回池时调用，清理相关状态。
        /// </summary>
        public virtual void OnDespawn()
        {
            isActive = false;
            if (rb != null)
                rb.velocity = Vector2.zero;
        }

        public void TakeDamage(Damage damage)
        {
            if (isDead || !isActive) return;
            int amount = Mathf.Max(0, damage.Amount);
            currentHealth -= amount;
            if (currentHealth <= 0)
            {
                isDead = true;
                if (hitCollider != null) hitCollider.enabled = false;
                fsm?.ChangeState<DeadState>();
            }
        }

        public ObjectPoolBase ObjectPoolBase { get; set; }
        public void OnGet()
        {
            OnSpawn();
        }

        public void OnRelease()
        {
            OnDespawn();
        }

        // ================= FSM States =================
        private class PatrolState : FSMState<EnemyBase>
        {
            private float timer;
            private Vector2 wanderDir;
            public override void OnEnter()
            {
                timer = 0f;
                wanderDir = Random.insideUnitCircle.normalized;
                owner.dirToShoot = wanderDir;
            }
            public override void OnUpdate(float deltaTime)
            {
                if (owner.target != null && owner.distToTarget <= owner.chaseDistance)
                {
                    fsm.ChangeState<SeekState>();
                    return;
                }
                timer += deltaTime;
                if (timer >= owner.changeDirectionInterval)
                {
                    timer = 0f;
                    wanderDir = Random.insideUnitCircle.normalized;
                    owner.dirToShoot = wanderDir;
                }
            }
        }

        private class SeekState : FSMState<EnemyBase>
        {
            public override void OnUpdate(float deltaTime)
            {
                if (owner.target == null)
                {
                    fsm.ChangeState<PatrolState>();
                    return;
                }
                owner.RotateTowardsTarget();
                owner.dirToShoot = owner.transform.right;
                if (owner.distToTarget <= owner.detectRadius * 0.8f)
                {
                    fsm.ChangeState<AttackState>();
                }
            }
        }

        private class AttackState : FSMState<EnemyBase>
        {
            public override void OnUpdate(float deltaTime)
            {
                if (owner.target == null)
                {
                    fsm.ChangeState<PatrolState>();
                    return;
                }
                owner.RotateTowardsTarget();
                owner.dirToShoot = owner.transform.right;
                owner.FireBehavior();
                if (owner.distToTarget > owner.detectRadius)
                {
                    fsm.ChangeState<SeekState>();
                }
            }
        }

        private class DeadState : FSMState<EnemyBase>
        {
            public override void OnEnter()
            {
                if (owner.rb != null) owner.rb.velocity = Vector2.zero;
                if (owner.hitCollider != null) owner.hitCollider.enabled = false;
                ObjectFactory.Instance?.ProductionExplosion(owner.transform.position, owner.transform.right);
                if (owner is BasicEnemy && owner.ObjectPoolBase != null)
                {
                    owner.ObjectPoolBase.Release(owner.gameObject);
                }
                else
                {
                    Object.Destroy(owner.gameObject);
                }
            }
        }
    }
}
