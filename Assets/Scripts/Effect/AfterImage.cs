using System.Collections.Generic;
using JetInAir.Character;
using UnityEngine;

namespace JetInAir.EffectSystem
{
    public class AfterImage : MonoBehaviour, IPoolObject
    {
        [Header("渲染组件")]
        public SpriteRenderer mainRenderer;
        public List<SpriteRenderer> childRenderers = new List<SpriteRenderer>();
        
        [Header("残影设置")]
        public float fadeDuration = 0.5f;
        public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        
        // 运行时变量
        private float fadeTimer;
        private bool isActive = false;
        private Color startColor;
        private Color endColor;
        
        // 材质实例（用于独立修改）
        private Material materialInstance;
        
        public ObjectPoolBase ObjectPoolBase { get; set; }

        public void OnGet()
        {
            isActive = true;
            fadeTimer = 0f;
            
            // 确保渲染器启用
            if (mainRenderer != null)
            {
                mainRenderer.enabled = true;
            }
            
            foreach (var renderer in childRenderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = true;
                }
            }
        }

        public void OnRelease()
        {
            isActive = false;
            
            // 禁用所有渲染器
            if (mainRenderer != null)
            {
                mainRenderer.enabled = false;
            }
            
            foreach (var renderer in childRenderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = false;
                }
            }
            
            // 清理材质实例
            if (materialInstance != null)
            {
                Destroy(materialInstance);
                materialInstance = null;
            }
        }

        /// <summary>
        /// 从SpriteRenderer设置残影
        /// </summary>
        public void SetupFromSpriteRenderer(SpriteRenderer sourceRenderer, AfterImageConfig config)
        {
            if (mainRenderer == null) return;
            
            // 复制精灵属性
            mainRenderer.sprite = sourceRenderer.sprite;
            
            // 复制翻转状态
            if (config.copyFlip)
            {
                mainRenderer.flipX = sourceRenderer.flipX;
                mainRenderer.flipY = sourceRenderer.flipY;
            }
            
            // 复制排序属性
            if (config.copySortingOrder)
            {
                mainRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
                mainRenderer.sortingOrder = sourceRenderer.sortingOrder - 1; // 确保残影在主体后面
            }
            
            // 设置材质
            if (config.afterImageMaterial != null)
            {
                // 创建材质实例以避免共享材质
                materialInstance = Instantiate(config.afterImageMaterial);
                mainRenderer.material = materialInstance;
            }
            else
            {
                mainRenderer.material = sourceRenderer.material;
            }
            
            // 设置颜色
            startColor = config.startColor;
            endColor = config.endColor;
            mainRenderer.color = startColor;
        }

        /// <summary>
        /// 设置子渲染器
        /// </summary>
        public void SetupChildRenderers(SpriteRenderer[] sourceRenderers, AfterImageConfig config)
        {
            childRenderers.Clear();
            
            // 为每个子渲染器创建对应的残影渲染器
            foreach (var sourceRenderer in sourceRenderers)
            {
                if (sourceRenderer == null || sourceRenderer == mainRenderer) continue;
                
                // 创建子对象
                GameObject childObj = new GameObject("AfterImageChild");
                childObj.transform.SetParent(transform);
                childObj.transform.localPosition = sourceRenderer.transform.localPosition;
                childObj.transform.localRotation = sourceRenderer.transform.localRotation;
                childObj.transform.localScale = sourceRenderer.transform.localScale;
                
                // 添加渲染器
                SpriteRenderer childRenderer = childObj.AddComponent<SpriteRenderer>();
                
                // 复制属性
                childRenderer.sprite = sourceRenderer.sprite;
                
                if (config.copyFlip)
                {
                    childRenderer.flipX = sourceRenderer.flipX;
                    childRenderer.flipY = sourceRenderer.flipY;
                }
                
                if (config.copySortingOrder)
                {
                    childRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
                    childRenderer.sortingOrder = sourceRenderer.sortingOrder - 1;
                }
                
                if (config.afterImageMaterial != null && materialInstance != null)
                {
                    childRenderer.material = materialInstance;
                }
                else
                {
                    childRenderer.material = sourceRenderer.material;
                }
                
                childRenderer.color = startColor;
                childRenderers.Add(childRenderer);
            }
        }

        /// <summary>
        /// 开始淡出
        /// </summary>
        public void StartFade(float duration, AnimationCurve curve)
        {
            fadeDuration = duration;
            fadeCurve = curve;
            fadeTimer = 0f;
            isActive = true;
        }

        /// <summary>
        /// 更新残影
        /// </summary>
        public void OnUpdate()
        {
            if (!isActive) return;
            
            fadeTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(fadeTimer / fadeDuration);
            float alpha = fadeCurve.Evaluate(progress);
            
            // 更新颜色
            Color currentColor = Color.Lerp(startColor, endColor, progress);
            currentColor.a *= alpha;
            
            if (mainRenderer != null)
            {
                mainRenderer.color = currentColor;
            }
            
            foreach (var renderer in childRenderers)
            {
                if (renderer != null)
                {
                    renderer.color = currentColor;
                }
            }
            
            // 检查是否淡出完成
            if (progress >= 1f)
            {
                isActive = false;
                if (ObjectPoolBase != null)
                {
                    ObjectPoolBase.Release(gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        /// <summary>
        /// 检查是否活跃
        /// </summary>
        public bool IsActive()
        {
            return isActive;
        }

        /// <summary>
        /// 立即完成淡出
        /// </summary>
        public void FadeOutImmediate()
        {
            fadeTimer = fadeDuration;
            OnUpdate();
        }

        /// <summary>
        /// 设置自定义颜色（覆盖配置颜色）
        /// </summary>
        public void SetCustomColors(Color customStart, Color customEnd)
        {
            startColor = customStart;
            endColor = customEnd;
            
            if (mainRenderer != null)
            {
                mainRenderer.color = startColor;
            }
            
            foreach (var renderer in childRenderers)
            {
                if (renderer != null)
                {
                    renderer.color = startColor;
                }
            }
        }
    }
}