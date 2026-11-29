// AudioManager.cs — Singleton Audio Manager for controlling background music, sound effects, and volume levels.
// Fitur: Volume control untuk Music & SFX, integrasi AudioMixer opsional, dan penyimpanan preferensi ke PlayerPrefs.
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer (Optional)")]
    [Tooltip("Referensi AudioMixer utama (Assets/Resources/Audio/AudioMixerProject.mixer).")]
    [SerializeField] private AudioMixer _audioMixer;

    [Tooltip("Nama parameter exposed untuk volume musik pada AudioMixer.")]
    [SerializeField] private string _musicParam = "MusicVol";

    [Tooltip("Nama parameter exposed untuk volume SFX pada AudioMixer.")]
    [SerializeField] private string _sfxParam = "SfxVol";

    [Header("Audio Sources (Optional)")]
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _sfxSource;

    private const string MusicPrefKey = "MusicVolume";
    private const string SfxPrefKey = "SFXVolume";

    public float MusicVolume { get; private set; } = 0.75f;
    public float SFXVolume { get; private set; } = 0.75f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadVolumeSettings();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void LoadVolumeSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(MusicPrefKey, 0.75f);
        SFXVolume = PlayerPrefs.GetFloat(SfxPrefKey, 0.75f);

        ApplyMusicVolume(MusicVolume);
        ApplySFXVolume(SFXVolume);
    }

    /// <summary>
    /// Mengatur volume musik (0.0001f - 1.0f).
    /// </summary>
    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicPrefKey, MusicVolume);
        PlayerPrefs.Save();

        ApplyMusicVolume(MusicVolume);
    }

    /// <summary>
    /// Mengatur volume SFX (0.0001f - 1.0f).
    /// </summary>
    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxPrefKey, SFXVolume);
        PlayerPrefs.Save();

        ApplySFXVolume(SFXVolume);
    }

    private void ApplyMusicVolume(float value)
    {
        if (_musicSource != null)
        {
            _musicSource.volume = value;
        }

        if (_audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
            _audioMixer.SetFloat(_musicParam, db);
        }
    }

    private void ApplySFXVolume(float value)
    {
        if (_sfxSource != null)
        {
            _sfxSource.volume = value;
        }

        if (_audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
            _audioMixer.SetFloat(_sfxParam, db);
        }
    }

    /// <summary>
    /// Memutar SFX satu kali (one shot).
    /// </summary>
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        if (_sfxSource != null)
        {
            _sfxSource.PlayOneShot(clip, SFXVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main != null ? Camera.main.transform.position : Vector3.zero, SFXVolume);
        }
    }
}
