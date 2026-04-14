using System;
using UnityEngine;
using UnityEngine.Audio;

namespace JetInAir.AudioSystem
{
    /// <summary>
    /// 声音参数配置
    /// </summary>
    [Serializable]
    public class SoundParameter
    {
        [Header("基础设置")]
        public string soundName;
        public AudioClip audioClip;
        
        [Header("音频轨道")]
        public AudioTrackType trackType = AudioTrackType.SFX;
        
        [Header("音量设置")]
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0f, 1f)] public float spatialBlend = 0f; // 0=2D, 1=3D
        
        [Header("音调设置")]
        [Range(0.1f, 3f)] public float pitch = 1f;
        
        [Header("循环设置")]
        public bool loop = false;
        
        [Header("淡入淡出设置")]
        public float fadeInTime = 0f;
        public float fadeOutTime = 0f;
        
        [Header("3D音频设置")]
        [Range(0f, 5f)] public float dopplerLevel = 1f;
        [Range(0f, 360f)] public float spread = 0f;
        public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;
        public float minDistance = 1f;
        public float maxDistance = 500f;
        
        [Header("高级设置")]
        public bool ignoreListenerPause = false;
        public bool bypassEffects = false;
        public bool bypassListenerEffects = false;
        public bool bypassReverbZones = false;
        public int priority = 128;
        
        // 内部使用的混合器组（由AudioManager设置）
        [NonSerialized] public AudioMixerGroup outputGroup;
        
        public SoundParameter(string name, AudioClip clip, AudioTrackType type = AudioTrackType.SFX)
        {
            soundName = name;
            audioClip = clip;
            trackType = type;
        }
        
        /// <summary>
        /// 快速创建BGM参数
        /// </summary>
        public static SoundParameter CreateBGM(string name, AudioClip clip, float volume = 0.8f, bool loop = true)
        {
            return new SoundParameter(name, clip, AudioTrackType.BGM)
            {
                volume = volume,
                loop = loop,
                fadeInTime = 2f,
                fadeOutTime = 2f
            };
        }
        
        /// <summary>
        /// 快速创建SFX参数
        /// </summary>
        public static SoundParameter CreateSFX(string name, AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            return new SoundParameter(name, clip, AudioTrackType.SFX)
            {
                volume = volume,
                pitch = pitch,
                loop = false
            };
        }
        
        /// <summary>
        /// 快速创建UI音效参数
        /// </summary>
        public static SoundParameter CreateUI(string name, AudioClip clip, float volume = 1f)
        {
            return new SoundParameter(name, clip, AudioTrackType.UI)
            {
                volume = volume,
                spatialBlend = 0f
            };
        }
        
        /// <summary>
        /// 快速创建环境音效参数
        /// </summary>
        public static SoundParameter CreateAmbient(string name, AudioClip clip, float volume = 0.6f, bool loop = true)
        {
            return new SoundParameter(name, clip, AudioTrackType.Ambient)
            {
                volume = volume,
                loop = loop,
                fadeInTime = 3f,
                fadeOutTime = 3f
            };
        }
    }
}