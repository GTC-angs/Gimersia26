// UIManager.cs — Manages menu navigation, pop-up panels (Option, Credit, Exit, SelectLevel), and scene transitions.
// Fitur: Public button callbacks untuk Unity Button OnClick, penanganan tombol Escape/Gamepad Cancel, audio sliders (Music & SFX), dan fokus awal Gamepad.
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using Gimersia.System;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject creditPanel;
    [SerializeField] private GameObject exitPanel;
    [SerializeField] private GameObject selectLevelPanel;

    [Header("Audio Settings (Option Panel)")]
    [Tooltip("Slider pengatur volume Musik.")]
    [SerializeField] private Slider musicSlider;

    [Tooltip("Slider pengatur volume Sound Effect (SFX).")]
    [SerializeField] private Slider sfxSlider;

    [Header("Level Settings")]
    [SerializeField] private int LevelID = 1;

    // Tolong ai kerjakan kayak gini, bikin fungsi buat aktifin panel terus kalau salah satu  panel aktif yang lain nonaktif
    [Header("Option Panel")]
    [SerializeField] private GameObject gameplay; // disini nanti ada tombol panah kanan kiri, klik kanan ke panel graphics, klik kiri ke control
    [SerializeField] private GameObject graphics; // kanan ke option kiri ke gameplay 
    [SerializeField] private GameObject audioOption; // dst
    [SerializeField] private GameObject control;
    //  buatin fungsi buat aktifin panelnya aja, sama buat supaya panel nonaktif ketika kena geserr


    [Header("Gamepad Navigation (Optional)")]
    [Tooltip("Tombol UI pertama yang otomatis dipilih saat scene dimulai (mencegah kursor gamepad hilang).")]
    [SerializeField] private GameObject firstSelectedButton;

    public enum UIState
    {
        Neutral,
        Option,
        Credit,
        Exit,
        SelectLevel
    }

    private UIState UIStates = UIState.Neutral;

    public UIState CurrentState => UIStates;

    private void Start()
    {
        UIStates = UIState.Neutral;

        InitializeAudioSliders();

        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    private void Update()
    {
        bool backPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

        if (backPressed)
        {
            if (UIStates != UIState.Neutral)
            {
                CloseAllPanels();
            }
        }
    }

    private void InitializeAudioSliders()
    {
        float savedMusic = AudioManager.Instance != null
            ? AudioManager.Instance.MusicVolume
            : PlayerPrefs.GetFloat("MusicVolume", 0.75f);

        float savedSFX = AudioManager.Instance != null
            ? AudioManager.Instance.SFXVolume
            : PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFX;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    // ==================== AUDIO METHODS ====================

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
        }
    }

    public void SetSFXVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat("SFXVolume", value);
        }
    }

    // ==================== PANEL METHODS ====================

    public void Play()
    {
        if (selectLevelPanel != null)
        {
            CloseAllPanels();
            selectLevelPanel.SetActive(true);
            UIStates = UIState.SelectLevel;
        }
        else
        {
            LoadLevel(1);
        }
    }

    public void Option()
    {
        CloseAllPanels();
        if (optionPanel != null) optionPanel.SetActive(true);
        UIStates = UIState.Option;
    }

    public void Credit()
    {
        CloseAllPanels();
        if (creditPanel != null) creditPanel.SetActive(true);
        UIStates = UIState.Credit;
    }

    public void Exit()
    {
        if (exitPanel != null)
        {
            CloseAllPanels();
            exitPanel.SetActive(true);
            UIStates = UIState.Exit;
        }
        else
        {
            ConfirmExit();
        }
    }

    public void ConfirmExit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void CloseAllPanels()
    {
        if (optionPanel != null) optionPanel.SetActive(false);
        if (creditPanel != null) creditPanel.SetActive(false);
        if (exitPanel != null) exitPanel.SetActive(false);
        if (selectLevelPanel != null) selectLevelPanel.SetActive(false);

        UIStates = UIState.Neutral;
    }

    // ==================== SCENE TRANSITIONS ====================

    public void NextLevel()
    {
        int nextLevel = LevelID + 1;
        string nextLevelText = $"Level {nextLevel}";
        SceneManager.LoadScene(nextLevelText);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevel(int levelNumber)
    {
        SceneManager.LoadScene($"Level {levelNumber}");
    }
}
