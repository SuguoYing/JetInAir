using System;
using JetInAir.EffectSystem;
using UnityEngine;

namespace JetInAir.Character
{
    public class PlayerWaterSplash : MonoBehaviour, ICharacterController
    {
        [Header("水面检测设置")]
        public Transform waterSurface;                  // 水面参考位置
        public float splashTriggerDistance = 2f;       // 触发水花的距离阈值
        public float maxSplashDistance = 5f;           // 最大检测距离
        public LayerMask waterLayerMask = 1;           // 水面层掩码
        
        [Header("水花生成设置")]
        public PoolParameter WaterSplashParameter;
        private ObjectPool<WaterSplash> waterSplashPool;
        public float minSplashInterval = 0.1f;         // 最小水花生成间隔
        public float maxSplashInterval = 0.3f;         // 最大水花生成间隔
        public float splashSizeMultiplier = 1f;        // 水花大小乘数
        
        [Header("速度影响设置")]
        public float velocityThreshold = 3f;           // 触发水花的最小速度
        public AnimationCurve splashSizeByVelocity = AnimationCurve.Linear(0, 0.5f, 1, 1.5f); // 速度对水花大小的影响曲线
        public AnimationCurve splashRateByVelocity = AnimationCurve.Linear(0, 0.3f, 1, 1f);   // 速度对水花频率的影响曲线
        
        // 运行时变量
        private float lastSplashTime;
        private float currentSplashInterval;
        private bool isNearWater = false;
        private float currentDistanceToWater;

        public bool isActivate;
        private void Activate() => isActivate = true;
        private void Deactivate() => isActivate = false;
        
        public PlayerController playerController { get; set; }

        public void OnInit()
        {
            waterSplashPool = ObjectPoolManager.Instance.CreatePool<WaterSplash>(WaterSplashParameter);
            lastSplashTime = Time.time;
            currentSplashInterval = minSplashInterval;
        }

        public void OnUpdate()
        {
            WaterDetection();
            WaterSplashControl();
        }

        public void OnEnd()
        {
            // 清理资源
        }

        private void WaterDetection()
        {
            if(!isActivate) return;
            if (waterSurface == null)
            {
                Debug.LogWarning("WaterSurface未设置!");
                return;
            }

            // 计算玩家到水面的垂直距离
            Vector3 playerPosition = transform.position;
            float waterHeight = waterSurface.position.y;
            currentDistanceToWater = Mathf.Abs(playerPosition.y - waterHeight);
            
            // 检测是否靠近水面
            isNearWater = currentDistanceToWater <= maxSplashDistance;
            
            // 调试显示
            Debug.DrawLine(playerPosition, new Vector3(playerPosition.x, waterHeight, playerPosition.z), 
                         isNearWater ? Color.blue : Color.gray);
        }

        private void WaterSplashControl()
        {
            if (!isNearWater || waterSplashPool == null || playerController == null)
                return;

            // 获取玩家当前速度
            Vector2 currentVelocity = playerController.CurrentVelocity;
            float speed = currentVelocity.magnitude;
            
            // 检查速度阈值
            if (speed < velocityThreshold)
                return;
            
            // 根据距离调整生成概率（距离水面越近，概率越高）
            float distanceFactor = 1f - Mathf.Clamp01(currentDistanceToWater / splashTriggerDistance);
            
            // 根据速度调整生成间隔和大小
            float velocityFactor = Mathf.Clamp01(speed / playerController.moveSpeed);
            float sizeMultiplier = splashSizeByVelocity.Evaluate(velocityFactor) * distanceFactor;
            float rateMultiplier = splashRateByVelocity.Evaluate(velocityFactor) * distanceFactor;
            
            // 计算当前生成间隔
            currentSplashInterval = Mathf.Lerp(maxSplashInterval, minSplashInterval, rateMultiplier);
            
            // 检查是否应该生成水花
            if (Time.time - lastSplashTime >= currentSplashInterval && distanceFactor > 0.1f)
            {
                GenerateSplash(sizeMultiplier, velocityFactor);
                lastSplashTime = Time.time;
            }
        }

        private void GenerateSplash(float sizeMultiplier, float intensity)
        {
            if (waterSurface == null) return;

            // 计算水花生成位置（玩家正下方水面）
            Vector3 splashPosition = new Vector3(
                transform.position.x,
                waterSurface.position.y,
                transform.position.z
            );

            // 从对象池获取水花
            GameObject splashObj = waterSplashPool.Get();
            if (splashObj != null)
            {
                splashObj.transform.position = splashPosition;
                
                // 设置水花大小和强度
                WaterSplash waterSplash = splashObj.GetComponent<WaterSplash>();
                if (waterSplash != null)
                {
                    waterSplash.SetSplashParameters(sizeMultiplier * splashSizeMultiplier, intensity);
                }
                
            }
        }

        // 调试信息
        private void OnDrawGizmosSelected()
        {
            if (waterSurface != null)
            {
                // 绘制水面线
                Gizmos.color = Color.cyan;
                Vector3 waterLineStart = new Vector3(transform.position.x - 10f, waterSurface.position.y, transform.position.z);
                Vector3 waterLineEnd = new Vector3(transform.position.x + 10f, waterSurface.position.y, transform.position.z);
                Gizmos.DrawLine(waterLineStart, waterLineEnd);
                
                // 绘制触发距离范围
                Gizmos.color = Color.blue;
                Vector3 triggerLineStart = new Vector3(transform.position.x - 10f, waterSurface.position.y + splashTriggerDistance, transform.position.z);
                Vector3 triggerLineEnd = new Vector3(transform.position.x + 10f, waterSurface.position.y + splashTriggerDistance, transform.position.z);
                Gizmos.DrawLine(triggerLineStart, triggerLineEnd);
                
                // 绘制最大检测距离
                Gizmos.color = Color.gray;
                Vector3 maxLineStart = new Vector3(transform.position.x - 10f, waterSurface.position.y + maxSplashDistance, transform.position.z);
                Vector3 maxLineEnd = new Vector3(transform.position.x + 10f, waterSurface.position.y + maxSplashDistance, transform.position.z);
                Gizmos.DrawLine(maxLineStart, maxLineEnd);
            }
        }
        
        // 公开方法供外部调用
        public float GetDistanceToWater => currentDistanceToWater;

        public bool IsNearWater => isNearWater;
        
        public void ForceSplash(float customSize = 1f, float customIntensity = 1f)
        {
            GenerateSplash(customSize, customIntensity);
            lastSplashTime = Time.time;
        }
    }
}