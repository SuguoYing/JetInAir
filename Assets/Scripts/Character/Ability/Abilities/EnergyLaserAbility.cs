using UnityEngine;

namespace JetInAir.Character
{
    public class EnergyLaserAbility : AbilityBase
    {

        [Header("蓄力配置")]
        public float maxChargeTime = 2f;           // 最大蓄力时间
        public float minChargeTime = 0.3f;         // 最小有效蓄力时间
        private float chargeTimer;                  // 当前蓄力时间
        private bool isCharging;                    // 是否正在蓄力

        [Header("激光配置")]
        public GameObject laserPrefab;              // 激光预制体（含LineRenderer）
        public int baseDamage = 10;              // 基础伤害
        public float baseWidth = 0.5f;              // 基础宽度
        public float maxLength = 20f;               // 最大长度
        public float laserDuration = 0.5f;          // 激光持续时间

        private LineRenderer laserRenderer;         // 激光渲染器
        private GameObject activeLaser;             // 当前激活的激光实例

        public EnergyLaserAbility(PlayerAbilityManager manager)
        {
            PlayerAbilityManager = manager;
        }

        public override void OnStart()
        {
            // 预加载激光预制体（可选）
            if (laserPrefab == null)
            {
                Debug.LogWarning("EnergyLaserAbility: 未配置激光预制体");
            }
        }

        public override void UpdateAbility()
        {
            base.UpdateAbility();
            // 蓄力阶段：长按E
            if (Input.GetKey(KeyCode.E))
            {
                if (!isCharging && !IsActive) // 开始蓄力
                {
                    isCharging = true;
                    chargeTimer = 0f;
                    OnChargeStart();
                }

                if (isCharging)
                {
                    chargeTimer += Time.deltaTime;
                    chargeTimer = Mathf.Clamp(chargeTimer, 0f, maxChargeTime);
                    OnCharging();
                }
            }
            
            // 释放阶段：松开E且蓄力达标
            if (Input.GetKeyUp(KeyCode.E) && isCharging)
            {
                isCharging = false;
                
                if (chargeTimer >= minChargeTime)
                {
                    float chargePercent = chargeTimer / maxChargeTime;
                    FireLaser(chargePercent);
                }
                else
                {
                    Debug.Log("蓄力时间不足，技能取消");
                    OnChargeCancel();
                }
            }

            // 更新激活的激光
            if (IsActive && activeLaser != null)
            {
                UpdateLaserBeam();
            }
        }

        /// <summary>
        /// 发射激光
        /// </summary>
        private void FireLaser(float chargePercent)
        {
            IsActive = true;
            
            // 创建激光实例
            activeLaser = Instantiate(laserPrefab, PlayerAbilityManager.fireOrigin.position, Quaternion.identity);
            laserRenderer = activeLaser.GetComponent<LineRenderer>();
            
            // 根据蓄力程度计算伤害和范围
            float damageMultiplier = Mathf.Lerp(0.5f, 2f, chargePercent);  // 50%-200%伤害
            float widthMultiplier = Mathf.Lerp(0.5f, 3f, chargePercent);   // 50%-300%宽度
            
            float finalDamage = baseDamage * damageMultiplier;
            float finalWidth = baseWidth * widthMultiplier;
            

            // 设置激光参数
            if (laserRenderer != null)
            {
                laserRenderer.startWidth = finalWidth;
                laserRenderer.endWidth = finalWidth;
            }

            // 应用伤害逻辑
            ApplyLaserDamage((int)finalDamage);

            // 自动结束激光
            StartCoroutine(DeactivateLaserAfterDuration());
        }

        /// <summary>
        /// 激光伤害检测
        /// </summary>
        private void ApplyLaserDamage(int damage)
        {
            var fireOrigin = PlayerAbilityManager.fireOrigin;
            
            // 使用2D射线检测（根据你的项目选择2D/3D）
            var hit = Physics2D.Raycast(
                fireOrigin.position,
                fireOrigin.right,
                maxLength,
                LayerMask.GetMask("Enemy") // 确保敌人层设置正确
            );

            if (hit.collider != null)
            {
                var enemy = hit.collider.GetComponent<EnemyBase>();
                if (enemy != null)
                {
                    Damage damageToApply = new Damage(damage);
                    enemy.TakeDamage(damageToApply);
                    Debug.Log($"激光命中敌人，造成 {damage:F1} 点伤害");
                }
            }
        }

        /// <summary>
        /// 更新激光视觉效果
        /// </summary>
        private void UpdateLaserBeam()
        {
            if (laserRenderer == null) return;

            var fireOrigin = PlayerAbilityManager.fireOrigin;
            Vector3 start = fireOrigin.position;
            Vector3 end = start + fireOrigin.right * maxLength;

            // 射线检测敌人，使激光在命中处结束
            var hit = Physics2D.Raycast(start, fireOrigin.right, maxLength);
            if (hit.collider != null)
            {
                end = hit.point;
            }

            // 更新LineRenderer
            laserRenderer.SetPosition(0, start);
            laserRenderer.SetPosition(1, end);
        }

        private System.Collections.IEnumerator DeactivateLaserAfterDuration()
        {
            yield return new WaitForSeconds(laserDuration);
            Deactivate();
        }

        private void OnChargeStart()
        {
            // 播放蓄力特效（可选）
            Debug.Log("开始蓄力...");
        }

        private void OnCharging()
        {
            // 更新蓄力UI或特效
            float chargePercent = chargeTimer / maxChargeTime;
            // TODO: 更新UI进度条
        }

        private void OnChargeCancel()
        {
            // 蓄力不足时重置
            Debug.Log("蓄力取消");
        }
        

        public void Deactivate()
        {
            IsActive = false;
            
            // 销毁激光实例
            if (activeLaser != null)
            {
                GameObject.Destroy(activeLaser);
                activeLaser = null;
                laserRenderer = null;
            }
        }

        public override void OnEnd()
        {
            Deactivate();
            isCharging = false;
        }
    }
}