using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace JetInAir.AudioSystem
{
    /// <summary>
    /// 音频管理器
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("音频混合器")] [SerializeField] private AudioMixer audioMixer;

        [Header("音频轨道")] [SerializeField] private AudioMixerGroup masterGroup;
        [SerializeField] private AudioMixerGroup bgmGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup uiGroup;
        [SerializeField] private AudioMixerGroup ambientGroup;

        [Header("调试信息")] [SerializeField] private bool showDebugInfo = true;

        private static AudioManager instance;

        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<AudioManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("AudioManager");
                        instance = go.AddComponent<AudioManager>();
                        DontDestroyOnLoad(go);
                    }
                }

                return instance;
            }
        }

        private AudioPool audioPool;
        private AudioSettings audioSettings;
        private Dictionary<string, Sound> activeSounds;
        private Dictionary<AudioTrackType, List<Sound>> trackSounds;

        // 音频轨道参数名称
        private const string MASTER_VOLUME_PARAM = "MasterVolume";
        private const string BGM_VOLUME_PARAM = "BGMVolume";
        private const string SFX_VOLUME_PARAM = "SFXVolume";
        private const string UI_VOLUME_PARAM = "UIVolume";
        private const string AMBIENT_VOLUME_PARAM = "AmbientVolume";

        public AudioSettings Settings => audioSettings;

        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 初始化音频管理器
        /// </summary>
        private void Initialize()
        {
            // 创建音频池
            audioPool = gameObject.AddComponent<AudioPool>();

            // 初始化字典
            activeSounds = new Dictionary<string, Sound>();
            trackSounds = new Dictionary<AudioTrackType, List<Sound>>();

            // 初始化轨道字典
            foreach (AudioTrackType trackType in Enum.GetValues(typeof(AudioTrackType)))
            {
                trackSounds[trackType] = new List<Sound>();
            }

            // 加载音频设置
            audioSettings = new AudioSettings();
            // LoadAudioSettings();

            // 应用初始设置
            ApplyAudioSettings();
        }

        /// <summary>
        /// 播放声音
        /// </summary>
        public Sound PlaySound(SoundParameter parameters)
        {
            if (parameters.audioClip == null)
            {
                Debug.LogWarning($"AudioManager: AudioClip is null for sound {parameters.soundName}");
                return null;
            }

            // 设置对应的混合器组
            parameters.outputGroup = GetMixerGroupForTrack(parameters.trackType);

            // 获取音频源
            AudioSource audioSource = audioPool.GetAudioSource();
            if (audioSource == null)
            {
                Debug.LogWarning("AudioManager: No available AudioSource in pool");
                return null;
            }

            // 创建声音实例
            Sound sound = new Sound(audioSource, parameters, this);

            // 注册声音
            RegisterSound(sound);

            // 播放声音
            sound.Play();

            // 非循环声音自动回收
            if (!parameters.loop)
            {
                StartCoroutine(AutoRecycleSound(sound, parameters.audioClip.length / parameters.pitch));
            }

            return sound;
        }

        /// <summary>
        /// 根据轨道类型播放声音（简化方法）
        /// </summary>
        public Sound PlaySound(AudioTrackType trackType, AudioClip clip, string soundName = null, float volume = 1f,
            bool loop = false)
        {
            var parameters = new SoundParameter(soundName ?? clip.name, clip, trackType)
            {
                volume = volume,
                loop = loop
            };

            return PlaySound(parameters);
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        public Sound PlayBGM(AudioClip clip, string soundName = null, float volume = 0.8f)
        {
            return PlaySound(AudioTrackType.BGM, clip, soundName, volume, true);
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        public Sound PlaySFX(AudioClip clip, string soundName = null, float volume = 1f, float pitch = 1f)
        {
            var parameters = SoundParameter.CreateSFX(soundName ?? clip.name, clip, volume, pitch);
            return PlaySound(parameters);
        }

        /// <summary>
        /// 播放UI音效
        /// </summary>
        public Sound PlayUI(AudioClip clip, string soundName = null, float volume = 1f)
        {
            return PlaySound(AudioTrackType.UI, clip, soundName, volume, false);
        }

        /// <summary>
        /// 播放环境音效
        /// </summary>
        public Sound PlayAmbient(AudioClip clip, string soundName = null, float volume = 0.6f)
        {
            return PlaySound(AudioTrackType.Ambient, clip, soundName, volume, true);
        }

        /// <summary>
        /// 停止声音
        /// </summary>
        public void StopSound(string soundName)
        {
            if (activeSounds.TryGetValue(soundName, out Sound sound))
            {
                sound.Stop();
            }
        }

        /// <summary>
        /// 停止所有声音
        /// </summary>
        public void StopAllSounds()
        {
            foreach (var sound in activeSounds.Values)
            {
                sound.Stop();
            }
        }

        /// <summary>
        /// 停止指定轨道的所有声音
        /// </summary>
        public void StopAllSoundsInTrack(AudioTrackType trackType)
        {
            if (trackSounds.TryGetValue(trackType, out List<Sound> sounds))
            {
                foreach (var sound in sounds)
                {
                    sound.Stop();
                }
            }
        }

        /// <summary>
        /// 暂停所有声音
        /// </summary>
        public void PauseAllSounds()
        {
            foreach (var sound in activeSounds.Values)
            {
                sound.Pause();
            }
        }

        /// <summary>
        /// 恢复所有声音
        /// </summary>
        public void ResumeAllSounds()
        {
            foreach (var sound in activeSounds.Values)
            {
                sound.Resume();
            }
        }

        /// <summary>
        /// 设置轨道音量
        /// </summary>
        public void SetTrackVolume(AudioTrackType trackType, float volume)
        {
            audioSettings.SetVolume(trackType, volume);
        }

        /// <summary>
        /// 设置轨道静音
        /// </summary>
        public void SetTrackMute(AudioTrackType trackType, bool mute)
        {
            audioSettings.SetMute(trackType, mute);
        }

        /// <summary>
        /// 切换轨道静音
        /// </summary>
        public void ToggleTrackMute(AudioTrackType trackType)
        {
            audioSettings.ToggleMute(trackType);
        }

        /// <summary>
        /// 获取轨道音量
        /// </summary>
        public float GetTrackVolume(AudioTrackType trackType)
        {
            return audioSettings.GetVolume(trackType);
        }

        /// <summary>
        /// 获取轨道静音状态
        /// </summary>
        public bool GetTrackMute(AudioTrackType trackType)
        {
            return audioSettings.GetMute(trackType);
        }

        /// <summary>
        /// 根据轨道类型获取对应的混合器组
        /// </summary>
        private AudioMixerGroup GetMixerGroupForTrack(AudioTrackType trackType)
        {
            return trackType switch
            {
                AudioTrackType.Master => masterGroup,
                AudioTrackType.BGM => bgmGroup,
                AudioTrackType.SFX => sfxGroup,
                AudioTrackType.UI => uiGroup,
                AudioTrackType.Ambient => ambientGroup,
                _ => masterGroup
            };
        }

        /// <summary>
        /// 注册声音
        /// </summary>
        private void RegisterSound(Sound sound)
        {
            string soundName = sound.Name;
            int counter = 1;

            // 确保名称唯一
            while (activeSounds.ContainsKey(soundName))
            {
                soundName = $"{sound.Name}_{counter}";
                counter++;
            }

            activeSounds[soundName] = sound;

            // 按轨道分类
            AudioTrackType trackType = sound.TrackType;
            if (trackSounds.ContainsKey(trackType))
            {
                trackSounds[trackType].Add(sound);
            }
        }

        /// <summary>
        /// 注销声音
        /// </summary>
        private void UnregisterSound(Sound sound)
        {
            // 从活动声音中移除
            foreach (var kvp in activeSounds)
            {
                if (kvp.Value == sound)
                {
                    activeSounds.Remove(kvp.Key);
                    break;
                }
            }

            // 从轨道声音中移除
            AudioTrackType trackType = sound.TrackType;
            if (trackSounds.ContainsKey(trackType))
            {
                trackSounds[trackType].Remove(sound);
            }
        }

        /// <summary>
        /// 自动回收声音
        /// </summary>
        private IEnumerator AutoRecycleSound(Sound sound, float duration)
        {
            yield return new WaitForSeconds(duration);

            if (sound != null && !sound.IsPlaying && !sound.IsFadingOut)
            {
                RecycleSound(sound);
            }
        }

        /// <summary>
        /// 回收声音
        /// </summary>
        private void RecycleSound(Sound sound)
        {
            UnregisterSound(sound);
            audioPool.ReturnAudioSource(sound.AudioSource);
        }

        /// <summary>
        /// 应用音频设置到混合器
        /// </summary>
        private void ApplyAudioSettings()
        {
            if (audioMixer != null)
            {
                audioMixer.SetFloat(MASTER_VOLUME_PARAM, audioSettings.MasterVolumeDB);
                audioMixer.SetFloat(BGM_VOLUME_PARAM, audioSettings.BGMVolumeDB);
                audioMixer.SetFloat(SFX_VOLUME_PARAM, audioSettings.SFXVolumeDB);
                audioMixer.SetFloat(UI_VOLUME_PARAM, audioSettings.UIVolumeDB);
                audioMixer.SetFloat(AMBIENT_VOLUME_PARAM, audioSettings.AmbientVolumeDB);
            }
        }

        /// <summary>
        /// 保存音频设置
        /// </summary>
        public void SaveAudioSettings()
        {
            PlayerPrefs.SetFloat("MasterVolume", audioSettings.masterVolume);
            PlayerPrefs.SetFloat("BGMVolume", audioSettings.bgmVolume);
            PlayerPrefs.SetFloat("SFXVolume", audioSettings.sfxVolume);
            PlayerPrefs.SetFloat("UIVolume", audioSettings.uiVolume);
            PlayerPrefs.SetFloat("AmbientVolume", audioSettings.ambientVolume);

            PlayerPrefs.SetInt("MasterMute", audioSettings.masterMute ? 1 : 0);
            PlayerPrefs.SetInt("BGMMute", audioSettings.bgmMute ? 1 : 0);
            PlayerPrefs.SetInt("SFXMute", audioSettings.sfxMute ? 1 : 0);
            PlayerPrefs.SetInt("UIMute", audioSettings.uiMute ? 1 : 0);
            PlayerPrefs.SetInt("AmbientMute", audioSettings.ambientMute ? 1 : 0);

            PlayerPrefs.Save();
        }

        /// <summary>
        /// 加载音频设置
        /// </summary>
        // public void LoadAudioSettings()
        // {
        //     audioSettings.masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        //     audioSettings.bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        //     audioSettings.sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        //     audioSettings.uiVolume = PlayerPrefs.GetFloat("UIVolume", 1f);
        //     audioSettings.ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 1f);
        //
        //     audioSettings.masterMute = PlayerPrefs.GetInt("MasterMute", 0) == 1;
        //     audioSettings.bgmMute = PlayerPrefs.GetInt("BGMMute", 0) == 1;
        //     audioSettings.sfxMute = PlayerPrefs.GetInt("SFXMute", 0) == 1;
        //     audioSettings.uiMute = PlayerPrefs.GetInt("UIMute", 0) == 1;
        //     audioSettings.ambientMute = PlayerPrefs.GetInt("AmbientMute", 0) == 1;
        // }

        void OnGUI()
        {
            if (!showDebugInfo) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 400));
            GUILayout.Label("=== Audio Manager Debug ===");
            GUILayout.Label($"Active Sounds: {activeSounds.Count}");
            GUILayout.Label($"Pool Available: {audioPool.AvailableCount}");
            GUILayout.Label($"Pool Total: {audioPool.TotalCount}");

            GUILayout.Space(10);
            GUILayout.Label("Volume Settings:");
            GUILayout.Label($"Master: {audioSettings.masterVolume:F2} {(audioSettings.masterMute ? "(Muted)" : "")}");
            GUILayout.Label($"BGM: {audioSettings.bgmVolume:F2} {(audioSettings.bgmMute ? "(Muted)" : "")}");
            GUILayout.Label($"SFX: {audioSettings.sfxVolume:F2} {(audioSettings.sfxMute ? "(Muted)" : "")}");
            GUILayout.Label($"UI: {audioSettings.uiVolume:F2} {(audioSettings.uiMute ? "(Muted)" : "")}");
            GUILayout.Label(
                $"Ambient: {audioSettings.ambientVolume:F2} {(audioSettings.ambientMute ? "(Muted)" : "")}");

            GUILayout.Space(10);
            GUILayout.Label("Active Sounds by Track:");
            foreach (AudioTrackType trackType in Enum.GetValues(typeof(AudioTrackType)))
            {
                int count = trackSounds.ContainsKey(trackType) ? trackSounds[trackType].Count : 0;
                GUILayout.Label($"  {trackType}: {count}");
            }

            GUILayout.EndArea();
        }
    }
}