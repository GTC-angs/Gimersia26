// AudioManager.cs — Auto-load semua audio dari Resources/Audio dan memetakan ke SoundKey.
// Fitur: singleton, SFX random variant, BGM peaceful/rush/kritis/win/fail, volume master/music/sfx.
using System.Collections.Generic;
using UnityEngine;

namespace Gimersia.System
{
    public enum SoundKey
    {
        Dash, Doorbell, Drop, Fail, FemaleGiggle, FootstepTile, FootstepWood,
        GrabContact, HighFive, Hug, MaleGrunt, Snap, Sweep, Throw, WetMop, Win,
        MusicPeaceful, MusicRush, MusicRushCritical, MusicFail, MusicWin
    }

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _sfxVolume = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.45f;
        [SerializeField] private int _sfxSources = 4;

        private readonly Dictionary<SoundKey, List<AudioClip>> _clips = new Dictionary<SoundKey, List<AudioClip>>();
        private AudioSource[] _sfxPool;
        private int _sfxCursor;
        private AudioSource _musicSource;

        public int LoadedClipCount { get; private set; }
        public float MusicVolume => _musicVolume;
        public float SFXVolume => _sfxVolume;

        public void SetMusicVolume(float value)
        {
            _musicVolume = Mathf.Clamp01(value);
            if (_musicSource != null) _musicSource.volume = _masterVolume * _musicVolume;
        }

        public void SetSFXVolume(float value)
        {
            _sfxVolume = Mathf.Clamp01(value);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;

            BuildPool();
            LoadClips();
            PlayMusic(SoundKey.MusicPeaceful);
        }

        private void BuildPool()
        {
            _sfxPool = new AudioSource[Mathf.Max(1, _sfxSources)];
            for (int i = 0; i < _sfxPool.Length; i++)
            {
                GameObject go = new GameObject("AudioSource_SFX_" + i);
                go.transform.SetParent(transform, false);
                AudioSource src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = false;
                src.spatialBlend = 0f;
                _sfxPool[i] = src;
            }

            GameObject musicGo = new GameObject("AudioSource_Music");
            musicGo.transform.SetParent(transform, false);
            _musicSource = musicGo.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;
        }

        private void LoadClips()
        {
            AudioClip[] all = Resources.LoadAll<AudioClip>("Audio");
            for (int i = 0; i < all.Length; i++)
            {
                SoundKey? key = Classify(all[i].name);
                if (!key.HasValue) continue;
                if (!_clips.TryGetValue(key.Value, out List<AudioClip> list))
                {
                    list = new List<AudioClip>();
                    _clips[key.Value] = list;
                }
                list.Add(all[i]);
                LoadedClipCount++;
            }
        }

        private static SoundKey? Classify(string name)
        {
            string n = name.ToLowerInvariant();
            if (n.StartsWith("dash_")) return SoundKey.Dash;
            if (n.StartsWith("doorbell_") || n.StartsWith("dorr")) return SoundKey.Doorbell;
            if (n.StartsWith("drop_")) return SoundKey.Drop;
            if (n.StartsWith("fail_bgm")) return SoundKey.MusicFail;
            if (n.StartsWith("fail_")) return SoundKey.Fail;
            if (n.StartsWith("female_giggle")) return SoundKey.FemaleGiggle;
            if (n.StartsWith("footsteps tile")) return SoundKey.FootstepTile;
            if (n.StartsWith("footsteps wood")) return SoundKey.FootstepWood;
            if (n.StartsWith("grab_contact")) return SoundKey.GrabContact;
            if (n.StartsWith("high_five")) return SoundKey.HighFive;
            if (n.StartsWith("hug_")) return SoundKey.Hug;
            if (n.StartsWith("male_grunts")) return SoundKey.MaleGrunt;
            if (n.StartsWith("snap_")) return SoundKey.Snap;
            if (n.StartsWith("sweep_")) return SoundKey.Sweep;
            if (n.StartsWith("throw_")) return SoundKey.Throw;
            if (n.StartsWith("wet_mop")) return SoundKey.WetMop;
            if (n.StartsWith("win_bgm")) return SoundKey.MusicWin;
            if (n.StartsWith("win_")) return SoundKey.Win;
            if (n.StartsWith("peaceful_")) return SoundKey.MusicPeaceful;
            if (n.StartsWith("rush_"))
                return n.Contains("30dtk") ? SoundKey.MusicRushCritical : SoundKey.MusicRush;
            return null;
        }

        public void Play(SoundKey key)
        {
            if (!_clips.TryGetValue(key, out List<AudioClip> list) || list.Count == 0) return;
            AudioClip clip = list[Random.Range(0, list.Count)];
            AudioSource src = NextSource();
            src.clip = clip;
            src.volume = _masterVolume * _sfxVolume;
            src.Play();
        }

        public void PlayMusic(SoundKey key)
        {
            if (!_clips.TryGetValue(key, out List<AudioClip> list) || list.Count == 0) return;
            AudioClip clip = list[Random.Range(0, list.Count)];
            if (_musicSource.clip == clip && _musicSource.isPlaying) return;
            _musicSource.clip = clip;
            _musicSource.volume = _masterVolume * _musicVolume;
            _musicSource.Play();
        }

        public void StopMusic() => _musicSource?.Stop();

        public void SetVolumes(float master, float sfx, float music)
        {
            _masterVolume = Mathf.Clamp01(master);
            _sfxVolume = Mathf.Clamp01(sfx);
            _musicVolume = Mathf.Clamp01(music);
            if (_musicSource != null) _musicSource.volume = _masterVolume * _musicVolume;
        }

        private AudioSource NextSource()
        {
            AudioSource src = _sfxPool[_sfxCursor % _sfxPool.Length];
            _sfxCursor++;
            return src;
        }
    }
}
