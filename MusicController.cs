using OverallTK.Generic;
using UnityEngine;

namespace Aliya_TheRemainingStars
{
    /// <summary>
    /// 音乐控制器 - 提供静态属性和方法控制游戏音乐播放
    /// 可用音乐ID：背景、追逐、结局、沙滩、休憩、八音盒、金唱片、神秘电台、NASA
    /// </summary>
    public static class MusicController
    {
        private static AudioMgr audioMgr => SingletonMono<AudioMgr>.GetInstance();

        /// <summary>
        /// 当前背景音乐ID（只读）
        /// </summary>
        public static string CurrentBGMusicId
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.NowBGMusicId;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取当前背景音乐ID");
                return null;
            }
        }

        /// <summary>
        /// 背景音乐音量 (0.0 - 1.0)
        /// </summary>
        public static float BGMVolume
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.BGMVolume;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取背景音乐音量");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.BGMVolume = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置背景音乐音量");
                }
            }
        }

        /// <summary>
        /// 收音机音量 (0.0 - 1.0)
        /// </summary>
        public static float RadioVolume
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.RadioVolume;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取收音机音量");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.RadioVolume = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置收音机音量");
                }
            }
        }

        /// <summary>
        /// 音效音量 (0.0 - 1.0)
        /// </summary>
        public static float SoundVolume
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.SoundVolume;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取音效音量");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.SoundVolume = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置音效音量");
                }
            }
        }

        /// <summary>
        /// 背景音乐是否在后台播放
        /// </summary>
        public static bool BGMusicPlayingInBack
        {
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.ChangeIsBgmPlayingInBack(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置后台播放");
                }
            }
        }

        /// <summary>
        /// 背景音乐音量修饰百分比 (0.0 - 1.0)
        /// </summary>
        public static float BGMAudioModifyVolumePercent
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.BGMAudioModifyVolumePercent;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取背景音乐音量修饰百分比");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.BGMAudioModifyVolumePercent = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置背景音乐音量修饰百分比");
                }
            }
        }

        /// <summary>
        /// 收音机噪音音量修饰百分比 (0.0 - 1.0)
        /// </summary>
        public static float RadioNoiseModifyVolumePercent
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.RadioNoiseModifyVolumePercent;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取收音机噪音音量修饰百分比");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.RadioNoiseModifyVolumePercent = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置收音机噪音音量修饰百分比");
                }
            }
        }

        /// <summary>
        /// 收音机音乐音量修饰百分比 (0.0 - 1.0)
        /// </summary>
        public static float RadioMusicModifyVolumePercent
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.RadioMusicModifyVolumePercent;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取收音机音乐音量修饰百分比");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.RadioMusicModifyVolumePercent = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置收音机音乐音量修饰百分比");
                }
            }
        }

        /// <summary>
        /// 所有收音机音频音量修饰百分比 (0.0 - 1.0)
        /// </summary>
        public static float AllRadioAudioModifyVolumePercent
        {
            get
            {
                if (audioMgr != null)
                {
                    return audioMgr.AllRadioAudioModifyVolumePercent;
                }
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法获取所有收音机音频音量修饰百分比");
                return 0f;
            }
            set
            {
                if (audioMgr != null)
                {
                    audioMgr.AllRadioAudioModifyVolumePercent = Mathf.Clamp01(value);
                }
                else
                {
                    Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法设置所有收音机音频音量修饰百分比");
                }
            }
        }

        static string lastMusicID = null;

        /// <summary>
        /// 切换背景音乐
        /// </summary>
        /// <param name="musicId">音乐ID（如：背景、追逐、结局、沙滩、休憩等）</param>
        public static void ChangeBGMusic(string musicId)
        {
            if (musicId == lastMusicID)
                return;
            lastMusicID = musicId;
            if (audioMgr != null)
            {
                audioMgr.ChangeBGMusic(musicId);
            }
            else
            {
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法切换背景音乐");
            }
        }

        /// <summary>
        /// 播放按钮点击音效
        /// </summary>
        public static void PlayBtnClickSound()
        {
            if (audioMgr != null)
            {
                audioMgr.PlayBtnClickSound();
            }
            else
            {
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法播放按钮点击音效");
            }
        }

        /// <summary>
        /// 播放开关点击音效
        /// </summary>
        public static void PlayToggleClickSound()
        {
            if (audioMgr != null)
            {
                audioMgr.PlayToggleClickSound();
            }
            else
            {
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法播放开关点击音效");
            }
        }

        /// <summary>
        /// 播放消息发送音效
        /// </summary>
        public static void PlayMsgSentSound()
        {
            if (audioMgr != null)
            {
                audioMgr.PlayMsgSentSound();
            }
            else
            {
                Debug.LogWarning("[MusicController] AudioMgr实例不存在，无法播放消息发送音效");
            }
        }
    }
}
