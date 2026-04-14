using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JetInAir.Character
{
    public class PlayerController : MonoBehaviour
    {
        public List<ICharacterController> characterControllers;
        [Header("运动设置")]
        public Transform planeModel;                    // 飞机模型的Transform组件
        public Rigidbody2D rb;                          // 飞机的2D刚体组件
        public float moveSpeed = 10f;                   // 飞机基础移动速度
        public float rotationSpeed = 2f;                // 飞机旋转速度

        public float cruiseSpeed = 3.5f;               // 巡航速度（默认前进速度）
        public float acceleration = 8f;                // 加速速率
        public float deceleration = 5f;                // 减速速率
        public float maxAngularVelocity = 180f;        // 最大角速度（度/秒）
        public float dodgeCoolDown = 0.3f;             // 闪避冷却时间（秒）
        
        // 自定义物理变量
        private Vector2 currentVelocity;               // 当前速度向量
        private float currentAngularVelocity;          // 当前角速度
        private Vector2 targetDirection;               // 目标移动方向
        private Vector2 lastMovementDirection;         // 上一次移动方向

        [Header("引用设置")]
        public Camera mainCamera;                       // 主摄像机引用

        public ParticleSystem windTrail;     //风轨迹
        
        [Header("状态参数")]
        public bool isDodge = false;                  // 是否处于闪避状态
        private bool isBoost = false;                          // 是否处于加速状态
        public bool isOverhitBoost =false;                    // 是否处于过载加速状态
        private bool isDead = false;                           // 是否已死亡
        public bool IsCoasting { get; private set; } = true; // 是否处于滑行状态
        public AudioClip dodgeAudio;
        public AudioClip boostAudio;
        
        [Header("Boost系统设置")]
        private float accumulateHeat;
        public float boostSpeedMultiplier = 1.8f;      // Boost时速度倍率
        public float boostAccelerationMultiplier = 2f; // Boost时加速度倍率
        public float maxBoostHeat = 100f;              // 最大热量值（耐力条总量）
        public float heatGenerationRate = 25f;         // Boost时热量生成速率（每秒）
        public float heatCooldownRate = 15f;           // 非Boost时热量冷却速率（每秒）
        public float overheatPenaltyMultiplier = 0.5f; // 过热时移动速度惩罚
        
        public float BoostHeatPercentage => accumulateHeat / maxBoostHeat;
        public bool CanBoost => !isOverhitBoost && accumulateHeat < maxBoostHeat;
        public Vector2 CurrentVelocity => currentVelocity;        // 获取当前速度（用于其他系统）

        public float CurrentAngularVelocity=>currentAngularVelocity;        // 获取当前角速度（用于其他系统）
        public bool IsOverheated=>isOverhitBoost;
        public Action OnPlayerDie;
        public Action OnPlayerOverHit;
        public void Awake()
        {
            Initialize();
        }
        private void Initialize()
        {
            // 初始化速度
            currentVelocity = Vector2.zero;
            currentAngularVelocity = 0f;
            lastMovementDirection = Vector2.right; // 默认向右
            accumulateHeat = 0f;
        }
        public void Start()
        {
            InitCharacterControllers();
        }

        private void InitCharacterControllers()
        {
            characterControllers = GetComponents<ICharacterController>().ToList();
            foreach (var controller in characterControllers)
            {
                controller.playerController = this;
                controller.OnInit();
            }
        }
        public void Update()
        {
            if (isDead)
            {
                return;
            }
            CalculateTargetDirection();
            RotateCharacter();
            HandleBoostInput();
            UpdateHeatSystem();
            HandleDogeInput();
            UpdateCharacterControllers();
        }

        private void UpdateCharacterControllers()
        {
            foreach (var controller in characterControllers)
            {
                controller.OnUpdate();
            }
        }

        private void HandleBoostInput()
        {
            if(Input.GetKeyDown(KeyCode.Space) && CanBoost)
            {
                isBoost = true;
            }
            if (isBoost && Input.GetKey(KeyCode.Space))
            {
                // 增加热量
                accumulateHeat += heatGenerationRate * Time.deltaTime;
                accumulateHeat = Mathf.Min(accumulateHeat, maxBoostHeat);
            
                // 更新Boost特效强度
                // UpdateBoostEffects();
            }
            if(Input.GetKeyUp(KeyCode.Space) && isBoost)
            {
                isBoost = false;
            }
            // 自动结束Boost（当热量满时）
            if (isBoost && accumulateHeat >= maxBoostHeat)
            {
                StartOverheat();
            }
        }
        private void StartOverheat()
        {
            isOverhitBoost = true;
            isBoost = false;
            
            // 停止Boost特效
            // if (boostEffect != null)
            // {
            //     boostEffect.SetActive(false);
            // }
            // if (boostParticles != null)
            // {
            //     boostParticles.Stop();
            // }
            //
            // AudioManager.Instance.PlaySFX(overheatAudio);
            
            Debug.Log("引擎过热! 移动速度降低");
        }
        private void UpdateHeatSystem()
        {
            // 非Boost状态下冷却热量
            if (!isBoost && accumulateHeat > 0f)
            {
                accumulateHeat -= heatCooldownRate * Time.deltaTime;
                accumulateHeat = Mathf.Max(0f, accumulateHeat);
                
                // 如果热量降到0，解除过热状态
                if (isOverhitBoost && accumulateHeat <= 0f)
                {
                    EndOverheat();
                }
            }
        }
        private void EndOverheat()
        {
            isOverhitBoost = false;
            // AudioManager.Instance.PlaySFX(overheatRecoverAudio);
        }
        private void HandleDogeInput()
        {
            if (Input.GetMouseButtonDown(1) && !isDodge)
            {
                StartCoroutine(DodgeCoroutine());
                // AudioManager.Instance.PlaySFX(dodgeAudio);
            }
        }
        public void FixedUpdate()
        {
            if (isDead) return;
            
            MoveCharacter();
            ApplyPhysics();
        }

        private void CalculateTargetDirection()
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = transform.position.z;
            targetDirection = (mousePosition - transform.position).normalized;
        }

        private void MoveCharacter()
        {
            if (Input.GetKey(KeyCode.W))
            {
                
                float currentAcceleration = isBoost ? acceleration * boostAccelerationMultiplier : acceleration;
                float currentMaxSpeed = isBoost ? moveSpeed * boostSpeedMultiplier : moveSpeed;


                if (isOverhitBoost)
                {
                    currentAcceleration *= overheatPenaltyMultiplier;
                    currentMaxSpeed *= overheatPenaltyMultiplier;
                }
                
                // 加速 - 沿着飞机当前方向加速
                Vector2 accelerationDirection = transform.right; // 2D中飞机右侧是前向
                currentVelocity += accelerationDirection * (currentAcceleration * Time.fixedDeltaTime);
                
                // 限制最大速度
                if (currentVelocity.magnitude > currentMaxSpeed)
                {
                    currentVelocity = currentVelocity.normalized * currentMaxSpeed;
                }
                
                // 记录最后移动方向
                if (currentVelocity.magnitude > 0.1f)
                {
                    lastMovementDirection = currentVelocity.normalized;
                }
                
                IsCoasting = false;
            }
            else
            {
                // 减速 - 保持最后移动方向，只减小速度大小
                if (currentVelocity.magnitude > cruiseSpeed)
                {
                    // 使用当前速度方向而不是重新计算方向
                    Vector2 targetVelocity = lastMovementDirection * cruiseSpeed;
                    currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, deceleration * Time.fixedDeltaTime);
                }
                else if (currentVelocity.magnitude < cruiseSpeed)
                {
                    // 如果速度低于巡航速度，保持当前方向加速到巡航速度
                    Vector2 targetVelocity = lastMovementDirection * cruiseSpeed;
                    currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
                }
                IsCoasting = true;
            }
        }

        public void RotateCharacter()
        {
            UpdatePitch();
            UpdateRoll();
        }

        public void UpdatePitch()
        {
            // 计算目标角度
            float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            float currentAngle = transform.eulerAngles.z;
            
            // 计算角度差（处理360度环绕）
            float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);
            
            // 计算角速度 - 角度差越大，角速度越大，但不超过最大角速度
            float desiredAngularVelocity = Mathf.Clamp(angleDifference * rotationSpeed, -maxAngularVelocity, maxAngularVelocity);
            
            // 平滑角速度变化
            currentAngularVelocity = Mathf.Lerp(currentAngularVelocity, desiredAngularVelocity, 0.1f);
            
            // 应用旋转
            float newAngle = currentAngle + currentAngularVelocity * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, newAngle);
            
            // 只有当加速时，才让速度方向跟随旋转
            if (currentVelocity.magnitude > 0.1f && Input.GetKey(KeyCode.W))
            {
                // 根据角速度调整速度方向，产生弧线运动
                float turnFactor = Mathf.Abs(currentAngularVelocity) / maxAngularVelocity;
                Vector2 currentDirection = currentVelocity.normalized;
                Vector2 turnDirection = Vector2.Lerp(currentDirection, transform.right, turnFactor * 0.1f);
                currentVelocity = turnDirection * currentVelocity.magnitude;
                
                // 更新最后移动方向
                lastMovementDirection = currentVelocity.normalized;
            }
        }

        public void BoostStartEffect(bool enable)
        {
            
        }

        public void BoostContinueEffect(bool enable)
        {
            
        }
        public void UpdateRoll()
        {
            if(isDodge) return;
            //TODO:优化旋转
            planeModel.localEulerAngles = new Vector3(transform.localEulerAngles.z,0, 0);
        }

        private void ApplyPhysics()
        {
            // 应用位置变化
            Vector2 newPosition = rb.position + currentVelocity * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);
        }

        public IEnumerator DodgeCoroutine()
        {
            isDodge = true;

            Debug.Log("Plane Dodge start");
            float flipDuration = 0.25f;
            float elapsed = 0f;
            float startX = planeModel.localEulerAngles.x;
            float endX = startX + 360f;
            while (elapsed < flipDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / flipDuration);
                float angle = Mathf.LerpAngle(startX, endX, t);
                var e = planeModel.localEulerAngles;
                e.x = angle;
                planeModel.localEulerAngles = e;
                yield return null;
            }

            float remain = Mathf.Max(0f, dodgeCoolDown - flipDuration);
            if (remain > 0f)
            {
                yield return new WaitForSeconds(remain);
            }
            isDodge = false;
        }
        // 公开方法供UI调用
        public float GetBoostHeatPercentage()
        {
            return Mathf.Clamp01(accumulateHeat / maxBoostHeat);
        }
        public bool IsBoostAvailable()
        {
            return accumulateHeat < maxBoostHeat && !isOverhitBoost;
        }
    }
}