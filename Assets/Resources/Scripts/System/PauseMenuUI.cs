// PauseMenuUI.cs — Esc/Start pause dengan Resume, Restart, Level Select, Settings, Quit.
using UnityEngine;
using UnityEngine.UI;

namespace Gimersia.System
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _levelSelectPanel;
        [SerializeField] private float _volumeStep = 0.1f;

        private float _master = 1f;
        private float _sfx = 0.9f;
        private float _music = 0.45f;
        private bool _isPaused;

        public bool IsPaused => _isPaused;

        private void Awake()
        {
            BindButtons();
            SetActive(_pausePanel, false);
            SetActive(_settingsPanel, false);
            SetActive(_levelSelectPanel, false);
        }

        private void BindButtons()
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                switch (b.name)
                {
                    case "Btn_Resume": b.onClick.AddListener(Resume); break;
                    case "Btn_Restart": b.onClick.AddListener(Restart); break;
                    case "Btn_LevelSelect": b.onClick.AddListener(OpenLevelSelect); break;
                    case "Btn_Settings": b.onClick.AddListener(OpenSettings); break;
                    case "Btn_Quit": b.onClick.AddListener(Quit); break;
                    case "Btn_SettingsBack": b.onClick.AddListener(CloseSettings); break;
                    case "Btn_LevelBack": b.onClick.AddListener(CloseLevelSelect); break;
                    case "Btn_MasterMinus": b.onClick.AddListener(() => ChangeVolume(0, -_volumeStep)); break;
                    case "Btn_MasterPlus": b.onClick.AddListener(() => ChangeVolume(0, _volumeStep)); break;
                    case "Btn_SfxMinus": b.onClick.AddListener(() => ChangeVolume(1, -_volumeStep)); break;
                    case "Btn_SfxPlus": b.onClick.AddListener(() => ChangeVolume(1, _volumeStep)); break;
                    case "Btn_MusicMinus": b.onClick.AddListener(() => ChangeVolume(2, -_volumeStep)); break;
                    case "Btn_MusicPlus": b.onClick.AddListener(() => ChangeVolume(2, _volumeStep)); break;
                }
            }
        }

        public void TogglePause()
        {
            if (_isPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (_isPaused) return;
            _isPaused = true;
            Time.timeScale = 0f;
            SetActive(_pausePanel, true);
            SetActive(_settingsPanel, false);
            SetActive(_levelSelectPanel, false);
            LevelTimeManager.Instance?.PauseTimer();
            SelectFirst(_pausePanel);
        }

        public void Resume()
        {
            if (!_isPaused) return;
            _isPaused = false;
            Time.timeScale = 1f;
            SetActive(_pausePanel, false);
            SetActive(_settingsPanel, false);
            SetActive(_levelSelectPanel, false);
            LevelTimeManager.Instance?.ResumeTimer();
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            LevelProgressionManager.Instance?.RestartCurrentLevel();
        }

        public void OpenSettings()
        {
            SetActive(_pausePanel, false);
            SetActive(_settingsPanel, true);
            SelectFirst(_settingsPanel);
        }

        public void CloseSettings()
        {
            SetActive(_settingsPanel, false);
            SetActive(_pausePanel, true);
            SelectFirst(_pausePanel);
        }

        public void OpenLevelSelect()
        {
            SetActive(_pausePanel, false);
            SetActive(_levelSelectPanel, true);
            SelectFirst(_levelSelectPanel);
        }

        public void CloseLevelSelect()
        {
            SetActive(_levelSelectPanel, false);
            SetActive(_pausePanel, true);
            SelectFirst(_pausePanel);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ChangeVolume(int channel, float delta)
        {
            if (channel == 0) _master = Mathf.Clamp01(_master + delta);
            else if (channel == 1) _sfx = Mathf.Clamp01(_sfx + delta);
            else _music = Mathf.Clamp01(_music + delta);
            AudioManager.Instance?.SetVolumes(_master, _sfx, _music);
        }

        private static void SetActive(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }

        private static void SelectFirst(GameObject panel)
        {
            if (panel == null || UnityEngine.EventSystems.EventSystem.current == null) return;
            Button[] buttons = panel.GetComponentsInChildren<Button>(true);
            if (buttons.Length > 0) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
        }
    }
}
