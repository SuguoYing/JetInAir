using UnityEngine;
using JetInAir.EffectSystem;
using System.Collections;

namespace JetInAir.EffectSystem
{
    public class WaterSplash : MonoBehaviour, IPoolObject
    {
        [Header("Animator组件")]
        public Animator splashAnimator;
        
        [Header("Blend Tree参数")]
        public string intensityParameter = "Intensity";
        public float fadeOutDuration = 1f;           // 淡出持续时间
        public float minIntensity = 0f;              // 最小强度
        public float maxIntensity = 1f;              // 最大强度
        
        [Header("大小控制")]
        public AnimationCurve sizeByIntensity = AnimationCurve.Linear(0, 0.5f, 1, 1.5f);
        public float baseSize = 1f;                  // 基础大小
        
        // 运行时变量
        private float currentIntensity;
        private Coroutine fadeOutCoroutine;
        private bool isFadingOut = false;
        private Vector3 originalScale;
        
        public ObjectPoolBase ObjectPoolBase { get; set; }

        public void Awake()
        {
            originalScale = transform.localScale;
        }

        public void OnGet()
        {
            gameObject.SetActive(true);
            
            // 重置状态
            isFadingOut = false;
            transform.localScale = originalScale;
            
            // 停止可能的淡出协程
            if (fadeOutCoroutine != null)
            {
                StopCoroutine(fadeOutCoroutine);
                fadeOutCoroutine = null;
            }
            
            // 设置初始强度（在外部通过SetSplashParameters设置）
        }

        public void OnRelease()
        {
            // 开始淡出效果
            if (gameObject.activeInHierarchy && !isFadingOut)
            {
                fadeOutCoroutine = StartCoroutine(FadeOutAndRelease());
            }
            else
            {
                CompleteRelease();
            }
        }
        
        private IEnumerator FadeOutAndRelease()
        {
            isFadingOut = true;
            float fadeTimer = 0f;
            float startIntensity = currentIntensity;
            
            while (fadeTimer < fadeOutDuration && currentIntensity > minIntensity)
            {
                fadeTimer += Time.deltaTime;
                float progress = fadeTimer / fadeOutDuration;
                
                // 计算淡出强度
                currentIntensity = Mathf.Lerp(startIntensity, minIntensity, progress);
                
                // 更新Animator参数
                if (splashAnimator != null)
                {
                    splashAnimator.SetFloat(intensityParameter, currentIntensity);
                }
                
                // 更新大小
                UpdateSize();
                
                yield return null;
            }
            
            // 确保强度为最小值
            currentIntensity = minIntensity;
            if (splashAnimator != null)
            {
                splashAnimator.SetFloat(intensityParameter, currentIntensity);
            }
            
            CompleteRelease();
        }
        
        private void CompleteRelease()
        {
            if (fadeOutCoroutine != null)
            {
                StopCoroutine(fadeOutCoroutine);
                fadeOutCoroutine = null;
            }
            
            gameObject.SetActive(false);
        }

        public void Update()
        {
            // 可以在这里添加其他更新逻辑
        }
        
        /// <summary>
        /// 设置水花参数
        /// </summary>
        /// <param name="sizeMultiplier">大小乘数</param>
        /// <param name="intensity">强度</param>
        public void SetSplashParameters(float sizeMultiplier, float intensity)
        {
            // 设置初始强度
            currentIntensity = Mathf.Clamp01(intensity) * (maxIntensity - minIntensity) + minIntensity;
            
            // 更新Animator参数
            if (splashAnimator != null)
            {
                splashAnimator.SetFloat(intensityParameter, currentIntensity);
            }
            
            // 更新大小
            baseSize = sizeMultiplier;
            UpdateSize();
            
            // 如果强度很低，直接开始淡出
            if (currentIntensity <= minIntensity + 0.1f && !isFadingOut)
            {
                OnRelease();
            }
        }
        
        /// <summary>
        /// 根据当前强度更新大小
        /// </summary>
        private void UpdateSize()
        {
            float sizeFactor = sizeByIntensity.Evaluate(currentIntensity);
            transform.localScale = originalScale * (baseSize * sizeFactor);
        }
        
        /// <summary>
        /// 立即设置强度（不经过淡出）
        /// </summary>
        /// <param name="intensity">强度值</param>
        public void SetIntensityImmediate(float intensity)
        {
            currentIntensity = Mathf.Clamp(intensity, minIntensity, maxIntensity);
            
            if (splashAnimator != null)
            {
                splashAnimator.SetFloat(intensityParameter, currentIntensity);
            }
            
            UpdateSize();
        }
        
        /// <summary>
        /// 开始淡出
        /// </summary>
        public void StartFadeOut()
        {
            if (!isFadingOut)
            {
                OnRelease();
            }
        }
        
        /// <summary>
        /// 获取当前强度
        /// </summary>
        public float GetCurrentIntensity()
        {
            return currentIntensity;
        }
        
        /// <summary>
        /// 检查是否正在淡出
        /// </summary>
        public bool IsFadingOut()
        {
            return isFadingOut;
        }
        
        // 动画事件回调
        public void OnSplashPeak()
        {
            // 水花达到峰值时的回调
        }
        
        public void OnSplashComplete()
        {
            // 动画播放完成时的回调
            // 可以在这里开始淡出
            if (!isFadingOut)
            {
                StartFadeOut();
            }
        }
    }
}