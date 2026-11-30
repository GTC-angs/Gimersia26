// LevelSelectUI.cs — 4 stage buttons yang memanggil LevelProgressionManager.LoadStage.
using UnityEngine;
using UnityEngine.UI;

namespace Gimersia.System
{
    public class LevelSelectUI : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;

        private void Awake()
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b.name.StartsWith("Stage") && int.TryParse(b.name.Substring(5), out int stage))
                {
                    int captured = stage;
                    b.onClick.AddListener(() => Load(captured));
                }
            }
            if (_panel != null) _panel.SetActive(false);
        }

        public void Open()
        {
            if (_panel != null) _panel.SetActive(true);
        }

        public void Close()
        {
            if (_panel != null) _panel.SetActive(false);
        }

        private void Load(int stage)
        {
            LevelProgressionManager.Instance?.LoadStage(stage);
        }
    }
}
