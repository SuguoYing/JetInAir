using System.Collections.Generic;
using JetInAir.EffectSystem;
using UnityEngine;

namespace JetInAir.Character
{
    [System.Serializable]
    public class AfterImageConfig
    {
        [Header("基础设置")]
        public bool enableAfterImage = true;
        public float spawnInterval = 0.05f;
        public int maxAfterImages = 10;
        
        [Header("外观设置")]
        public Color startColor = new Color(1, 1, 1, 0.8f);
        public Color endColor = new Color(1, 1, 1, 0f);
        public float fadeDuration = 0.5f;
        public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        
        [Header("渲染设置")]
        public Material afterImageMaterial;
        public bool copySprite = true;
        public bool copyFlip = true;
        public bool copySortingOrder = true;
    }
    public class PlayerAfterImage:MonoBehaviour,ICharacterController
    {
        [Header("残影配置")]
        public AfterImageConfig config = new AfterImageConfig();
        
        [Header("对象池设置")]
        public PoolParameter afterImagePoolParameter;
        private ObjectPool<AfterImage> afterImagePool;
        
        // 组件引用
        private SpriteRenderer targetRenderer;
        private SpriteRenderer[] childRenderers;
        private Transform targetTransform;
        
        // 运行时变量
        private float spawnTimer;
        private bool isActive = false;
        private List<AfterImage> activeAfterImages = new List<AfterImage>();
        
        // 状态追踪
        private Vector3 lastPosition;
        private Quaternion lastRotation;
        private Vector3 lastScale;
        
        public PlayerController playerController { get; set; }

        public void OnInit()
        {
            targetTransform = transform;
            targetRenderer = GetComponent<SpriteRenderer>();
            childRenderers = GetComponentsInChildren<SpriteRenderer>(true);
            
            // 初始化对象池
            if (ObjectPoolManager.Instance != null && config.enableAfterImage)
            {
                afterImagePool = ObjectPoolManager.Instance.CreatePool<AfterImage>(afterImagePoolParameter);
            }
            
            // 记录初始状态
            lastPosition = targetTransform.position;
            lastRotation = targetTransform.rotation;
            lastScale = targetTransform.localScale;
        }

        public void OnUpdate()
        {
            if (!config.enableAfterImage || afterImagePool == null) return;
            
            UpdateAfterImageSpawning();
            UpdateActiveAfterImages();
        }

        public void OnEnd()
        {
            // 清理所有活跃残影
            foreach (var afterImage in activeAfterImages)
            {
                if (afterImage != null && afterImage.gameObject != null)
                {
                    afterImagePool.Release(afterImage.gameObject);
                }
            }
            activeAfterImages.Clear();
        }

        /// <summary>
        /// 设置残影激活状态
        /// </summary>
        public void SetActive(bool active)
        {
            isActive = active;
            
            if (!active)
            {
                // 立即清理所有残影
                ClearAllAfterImages();
            }
        }

        /// <summary>
        /// 更新残影生成
        /// </summary>
        private void UpdateAfterImageSpawning()
        {
            if (!isActive) return;
            
            spawnTimer += Time.deltaTime;
            
            // 检查是否需要生成残影（基于间隔和移动变化）
            if (spawnTimer >= config.spawnInterval && HasSignificantMovement())
            {
                SpawnAfterImage();
                spawnTimer = 0f;
            }
            
            // 更新最后状态
            lastPosition = targetTransform.position;
            lastRotation = targetTransform.rotation;
            lastScale = targetTransform.localScale;
        }

        /// <summary>
        /// 检查是否有显著移动
        /// </summary>
        private bool HasSignificantMovement()
        {
            float positionThreshold = 0.01f;
            float rotationThreshold = 0.1f;
            
            bool positionChanged = Vector3.Distance(targetTransform.position, lastPosition) > positionThreshold;
            bool rotationChanged = Quaternion.Angle(targetTransform.rotation, lastRotation) > rotationThreshold;
            bool scaleChanged = Vector3.Distance(targetTransform.localScale, lastScale) > positionThreshold;
            
            return positionChanged || rotationChanged || scaleChanged;
        }

        /// <summary>
        /// 生成残影
        /// </summary>
        private void SpawnAfterImage()
        {
            // 检查对象池限制
            if (activeAfterImages.Count >= config.maxAfterImages)
            {
                // 回收最早的残影
                if (activeAfterImages.Count > 0)
                {
                    AfterImage oldestAfterImage = activeAfterImages[0];
                    afterImagePool.Release(oldestAfterImage.gameObject);
                    activeAfterImages.RemoveAt(0);
                }
            }
            
            // 从对象池获取残影
            GameObject afterImageObj = afterImagePool.Get();
            if (afterImageObj != null)
            {
                AfterImage afterImage = afterImageObj.GetComponent<AfterImage>();
                if (afterImage != null)
                {
                    // 设置残影属性
                    SetupAfterImage(afterImage);
                    activeAfterImages.Add(afterImage);
                }
            }
        }

        /// <summary>
        /// 设置残影属性
        /// </summary>
        private void SetupAfterImage(AfterImage afterImage)
        {
            // 设置位置、旋转、缩放
            afterImage.transform.position = targetTransform.position;
            afterImage.transform.rotation = targetTransform.rotation;
            afterImage.transform.localScale = targetTransform.localScale;
            
            // 复制精灵信息
            if (config.copySprite && targetRenderer != null)
            {
                afterImage.SetupFromSpriteRenderer(targetRenderer, config);
            }
            
            // 复制子渲染器（用于复杂对象）
            if (childRenderers != null && childRenderers.Length > 0)
            {
                afterImage.SetupChildRenderers(childRenderers, config);
            }
            
            // 开始淡出
            afterImage.StartFade(config.fadeDuration, config.fadeCurve);
        }

        /// <summary>
        /// 更新活跃残影
        /// </summary>
        private void UpdateActiveAfterImages()
        {
            for (int i = activeAfterImages.Count - 1; i >= 0; i--)
            {
                AfterImage afterImage = activeAfterImages[i];
                
                if (afterImage == null || !afterImage.IsActive())
                {
                    // 残影已失效，从列表中移除
                    activeAfterImages.RemoveAt(i);
                    continue;
                }
                
                // 更新残影（淡出效果在AfterImage内部处理）
                afterImage.OnUpdate();
            }
        }

        /// <summary>
        /// 立即生成一个残影（用于特殊时刻）
        /// </summary>
        public void SpawnImmediate()
        {
            if (!config.enableAfterImage || afterImagePool == null) return;
            
            SpawnAfterImage();
            spawnTimer = 0f;
        }

        /// <summary>
        /// 清理所有残影
        /// </summary>
        public void ClearAllAfterImages()
        {
            foreach (var afterImage in activeAfterImages)
            {
                if (afterImage != null && afterImage.gameObject != null)
                {
                    afterImagePool.Release(afterImage.gameObject);
                }
            }
            activeAfterImages.Clear();
        }

        /// <summary>
        /// 设置残影配置
        /// </summary>
        public void SetConfig(AfterImageConfig newConfig)
        {
            config = newConfig;
            ClearAllAfterImages();
        }

        /// <summary>
        /// 设置残影颜色
        /// </summary>
        public void SetAfterImageColors(Color newStartColor, Color newEndColor)
        {
            config.startColor = newStartColor;
            config.endColor = newEndColor;
        }

        /// <summary>
        /// 设置残影间隔
        /// </summary>
        public void SetSpawnInterval(float interval)
        {
            config.spawnInterval = Mathf.Max(0.01f, interval);
        }

        /// <summary>
        /// 临时增强残影效果（用于特殊技能）
        /// </summary>
        public void BoostEffect(float duration, float boostInterval = 0.02f, Color? boostColor = null)
        {
            StartCoroutine(BoostEffectCoroutine(duration, boostInterval, boostColor));
        }

        private System.Collections.IEnumerator BoostEffectCoroutine(float duration, float boostInterval, Color? boostColor)
        {
            AfterImageConfig originalConfig = new AfterImageConfig();
            originalConfig.spawnInterval = config.spawnInterval;
            originalConfig.startColor = config.startColor;
            originalConfig.endColor = config.endColor;
            
            // 应用增强效果
            config.spawnInterval = boostInterval;
            if (boostColor.HasValue)
            {
                config.startColor = boostColor.Value;
                config.endColor = new Color(boostColor.Value.r, boostColor.Value.g, boostColor.Value.b, 0f);
            }
            
            yield return new WaitForSeconds(duration);
            
            // 恢复原配置
            config.spawnInterval = originalConfig.spawnInterval;
            config.startColor = originalConfig.startColor;
            config.endColor = originalConfig.endColor;
        }

        // 调试方法
        public int GetActiveAfterImageCount()
        {
            return activeAfterImages.Count;
        }
        
        public bool IsEffectActive()
        {
            return isActive && config.enableAfterImage;
        }
    }
}