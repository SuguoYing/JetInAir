using System.Collections;
using UnityEngine;
namespace JetInAir.AudioSystem
{
    /// <summary>
    /// 声音实例
    /// </summary>
    public class Sound
    {
        public string Name { get; private set; }
        public AudioSource AudioSource { get; private set; }
        public SoundParameter Parameters { get; private set; }
        public AudioTrackType TrackType => Parameters.trackType;
        public bool IsPlaying => AudioSource != null && AudioSource.isPlaying;
        public bool IsFadingOut { get; private set; }
        
        private MonoBehaviour coroutineRunner;
        private Coroutine fadeCoroutine;
        
        public Sound(AudioSource audioSource, SoundParameter parameters, MonoBehaviour runner)
        {
            AudioSource = audioSource;
            Parameters = parameters;
            coroutineRunner = runner;
            Name = parameters.soundName;
            
            ConfigureAudioSource();
        }
        
        /// <summary>
        /// 配置音频源
        /// </summary>
        private void ConfigureAudioSource()
        {
            AudioSource.clip = Parameters.audioClip;
            AudioSource.volume = Parameters.volume;
            AudioSource.pitch = Parameters.pitch;
            AudioSource.loop = Parameters.loop;
            AudioSource.spatialBlend = Parameters.spatialBlend;
            AudioSource.dopplerLevel = Parameters.dopplerLevel;
            AudioSource.spread = Parameters.spread;
            AudioSource.rolloffMode = Parameters.rolloffMode;
            AudioSource.minDistance = Parameters.minDistance;
            AudioSource.maxDistance = Parameters.maxDistance;
            AudioSource.outputAudioMixerGroup = Parameters.outputGroup;
            AudioSource.ignoreListenerPause = Parameters.ignoreListenerPause;
            AudioSource.bypassEffects = Parameters.bypassEffects;
            AudioSource.bypassListenerEffects = Parameters.bypassListenerEffects;
            AudioSource.bypassReverbZones = Parameters.bypassReverbZones;
            AudioSource.priority = Parameters.priority;
        }
        
        /// <summary>
        /// 播放声音
        /// </summary>
        public void Play()
        {
            if (AudioSource == null) return;
            
            if (Parameters.fadeInTime > 0f)
            {
                fadeCoroutine = coroutineRunner.StartCoroutine(FadeIn());
            }
            else
            {
                AudioSource.volume = Parameters.volume;
                AudioSource.Play();
            }
        }
        
        /// <summary>
        /// 停止播放
        /// </summary>
        public void Stop()
        {
            if (AudioSource == null) return;
            
            if (Parameters.fadeOutTime > 0f && AudioSource.isPlaying)
            {
                fadeCoroutine = coroutineRunner.StartCoroutine(FadeOut());
            }
            else
            {
                AudioSource.Stop();
                OnStop();
            }
        }
        
        /// <summary>
        /// 暂停播放
        /// </summary>
        public void Pause()
        {
            AudioSource?.Pause();
        }
        
        /// <summary>
        /// 恢复播放
        /// </summary>
        public void Resume()
        {
            AudioSource?.UnPause();
        }
        
        /// <summary>
        /// 设置音量
        /// </summary>
        public void SetVolume(float volume)
        {
            if (AudioSource != null)
            {
                AudioSource.volume = volume;
            }
        }
        
        /// <summary>
        /// 设置音调
        /// </summary>
        public void SetPitch(float pitch)
        {
            if (AudioSource != null)
            {
                AudioSource.pitch = pitch;
            }
        }
        
        /// <summary>
        /// 淡入效果
        /// </summary>
        private IEnumerator FadeIn()
        {
            float timer = 0f;
            AudioSource.volume = 0f;
            AudioSource.Play();
            
            while (timer < Parameters.fadeInTime)
            {
                timer += Time.deltaTime;
                AudioSource.volume = Mathf.Lerp(0f, Parameters.volume, timer / Parameters.fadeInTime);
                yield return null;
            }
            
            AudioSource.volume = Parameters.volume;
        }
        
        /// <summary>
        /// 淡出效果
        /// </summary>
        private IEnumerator FadeOut()
        {
            IsFadingOut = true;
            float startVolume = AudioSource.volume;
            float timer = 0f;
            
            while (timer < Parameters.fadeOutTime)
            {
                timer += Time.deltaTime;
                AudioSource.volume = Mathf.Lerp(startVolume, 0f, timer / Parameters.fadeOutTime);
                yield return null;
            }
            
            AudioSource.Stop();
            OnStop();
        }
        
        /// <summary>
        /// 停止完成回调
        /// </summary>
        private void OnStop()
        {
            IsFadingOut = false;
            if (fadeCoroutine != null)
            {
                coroutineRunner.StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }
        }
    }
}