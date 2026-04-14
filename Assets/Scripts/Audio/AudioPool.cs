using System.Collections.Generic;
using UnityEngine;
namespace JetInAir.AudioSystem
{
    /// <summary>
    /// 音频对象池
    /// </summary>
    public class AudioPool : MonoBehaviour
    {
        [Header("池配置")]
        [SerializeField] private int initialSize = 10;
        [SerializeField] private int maxSize = 30;
        
        private Stack<AudioSource> availableSources;
        private List<AudioSource> allSources;
        private Transform poolRoot;
        
        public int AvailableCount => availableSources.Count;
        public int TotalCount => allSources.Count;
        
        void Awake()
        {
            InitializePool();
        }
        
        private void InitializePool()
        {
            availableSources = new Stack<AudioSource>();
            allSources = new List<AudioSource>();
            
            // 创建池的根对象
            poolRoot = new GameObject("AudioPool").transform;
            poolRoot.SetParent(transform);
            
            for (int i = 0; i < initialSize; i++)
            {
                CreateAudioSource();
            }
        }
        
        /// <summary>
        /// 获取音频源
        /// </summary>
        public AudioSource GetAudioSource()
        {
            AudioSource source = null;
            
            if (availableSources.Count > 0)
            {
                source = availableSources.Pop();
            }
            else if (allSources.Count < maxSize)
            {
                source = CreateAudioSource();
            }
            else
            {
                Debug.LogWarning("AudioPool: Pool is full, cannot create more AudioSources");
            }
            
            if (source != null)
            {
                source.gameObject.SetActive(true);
            }
            
            return source;
        }
        
        /// <summary>
        /// 回收音频源
        /// </summary>
        public void ReturnAudioSource(AudioSource source)
        {
            if (source == null) return;
            
            source.Stop();
            source.clip = null;
            source.gameObject.SetActive(false);
            source.transform.SetParent(poolRoot);
            
            if (!availableSources.Contains(source))
            {
                availableSources.Push(source);
            }
        }
        
        /// <summary>
        /// 创建新的音频源
        /// </summary>
        private AudioSource CreateAudioSource()
        {
            GameObject go = new GameObject($"AudioSource_{allSources.Count}");
            go.transform.SetParent(poolRoot);
            go.SetActive(false);
            
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            
            allSources.Add(source);
            availableSources.Push(source);
            
            return source;
        }
        
        /// <summary>
        /// 清空对象池
        /// </summary>
        public void Clear()
        {
            foreach (var source in allSources)
            {
                if (source != null)
                    Destroy(source.gameObject);
            }
            
            availableSources.Clear();
            allSources.Clear();
        }
    }
}