using UnityEngine;
namespace JetInAir.AudioSystem
{
    /// <summary>
    /// 音频设置数据
    /// </summary>
    [System.Serializable]
    public class AudioSettings
    {
        [Header("音量设置")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float bgmVolume = 1f;
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(0f, 1f)] public float uiVolume = 1f;
        [Range(0f, 1f)] public float ambientVolume = 1f;
        
        [Header("静音设置")]
        public bool masterMute = false;
        public bool bgmMute = false;
        public bool sfxMute = false;
        public bool uiMute = false;
        public bool ambientMute = false;
        
        // 转换为分贝值用于AudioMixer
        public float MasterVolumeDB => VolumeToDB(masterVolume * (masterMute ? 0f : 1f));
        public float BGMVolumeDB => VolumeToDB(bgmVolume * (bgmMute ? 0f : 1f));
        public float SFXVolumeDB => VolumeToDB(sfxVolume * (sfxMute ? 0f : 1f));
        public float UIVolumeDB => VolumeToDB(uiVolume * (uiMute ? 0f : 1f));
        public float AmbientVolumeDB => VolumeToDB(ambientVolume * (ambientMute ? 0f : 1f));
        
        // 根据轨道类型获取音量
        public float GetVolume(AudioTrackType trackType)
        {
            return trackType switch
            {
                AudioTrackType.Master => masterVolume,
                AudioTrackType.BGM => bgmVolume,
                AudioTrackType.SFX => sfxVolume,
                AudioTrackType.UI => uiVolume,
                AudioTrackType.Ambient => ambientVolume,
                _ => 1f
            };
        }
        
        // 根据轨道类型获取静音状态
        public bool GetMute(AudioTrackType trackType)
        {
            return trackType switch
            {
                AudioTrackType.Master => masterMute,
                AudioTrackType.BGM => bgmMute,
                AudioTrackType.SFX => sfxMute,
                AudioTrackType.UI => uiMute,
                AudioTrackType.Ambient => ambientMute,
                _ => false
            };
        }
        
        // 根据轨道类型设置音量
        public void SetVolume(AudioTrackType trackType, float volume)
        {
            switch (trackType)
            {
                case AudioTrackType.Master: masterVolume = volume; break;
                case AudioTrackType.BGM: bgmVolume = volume; break;
                case AudioTrackType.SFX: sfxVolume = volume; break;
                case AudioTrackType.UI: uiVolume = volume; break;
                case AudioTrackType.Ambient: ambientVolume = volume; break;
            }
        }
        
        // 根据轨道类型设置静音
        public void SetMute(AudioTrackType trackType, bool mute)
        {
            switch (trackType)
            {
                case AudioTrackType.Master: masterMute = mute; break;
                case AudioTrackType.BGM: bgmMute = mute; break;
                case AudioTrackType.SFX: sfxMute = mute; break;
                case AudioTrackType.UI: uiMute = mute; break;
                case AudioTrackType.Ambient: ambientMute = mute; break;
            }
        }
        
        // 切换轨道静音状态
        public void ToggleMute(AudioTrackType trackType)
        {
            SetMute(trackType, !GetMute(trackType));
        }
        
        private float VolumeToDB(float volume)
        {
            if (volume <= 0.0001f) return -80f;
            return 20f * Mathf.Log10(volume);
        }
    }
}