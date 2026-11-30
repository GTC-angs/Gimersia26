// RadialMenuUI.cs — Wheel radial World-Space ala GTA V untuk Emote & Switch Tool.
// Fitur: hierarchy UI dibuat di Editor (tidak dibuat saat runtime), script hanya menggerakkan & mewarnai.
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Gimersia.System
{
    public class RadialMenuUI : MonoBehaviour
    {
        public enum WheelMode { Emote, Tool }

        [SerializeField] private WheelMode _mode = WheelMode.Emote;
        [SerializeField] private RectTransform _wheelRoot;
        [SerializeField] private Image[] _slices;
        [SerializeField] private TextMeshProUGUI[] _labels;
        [SerializeField] private Image _hub;
        [SerializeField] private TextMeshProUGUI _hubLabel;
        [SerializeField] private Vector3 _followOffset = new Vector3(0f, 1.7f, 0f);
        [SerializeField] private float _selectedScale = 1.14f;

        private PartnerEmoteController _emote;
        private PlayerToolSwitcher _tool;
        private Canvas _canvas;

        private static readonly string[] EmoteLabels = { "Tos", "Peluk", "Semangat", "Iseng" };
        private static readonly string[] ToolLabels = { "Sapu", "Tangan", "Kemoceng", "Pel" };

        private void Awake()
        {
            _emote = GetComponent<PartnerEmoteController>();
            _tool = GetComponent<PlayerToolSwitcher>();
            if (_wheelRoot != null) _canvas = _wheelRoot.GetComponent<Canvas>();

            Sprite ring = MakeRingSprite();
            if (_slices != null)
                for (int i = 0; i < _slices.Length; i++)
                    if (_slices[i] != null) _slices[i].sprite = MakeWedgeSprite(i);
            if (_hub != null) _hub.sprite = ring;

            SetActive(false);
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (_canvas == null || cam == null) return;

            bool open = _mode == WheelMode.Emote
                ? (_emote != null && _emote.IsWheelOpen)
                : (_tool != null && _tool.IsWheelOpen);

            if (!open)
            {
                SetActive(false);
                return;
            }

            SetActive(true);
            _canvas.transform.position = transform.position + _followOffset;
            _canvas.transform.rotation = Quaternion.LookRotation(
                _canvas.transform.position - cam.transform.position, Vector3.up);

            int selected = SelectionIndex();
            for (int i = 0; i < _slices.Length; i++)
            {
                bool active = i == selected;
                if (_slices[i] != null)
                {
                    _slices[i].rectTransform.localScale = Vector3.one * (active ? _selectedScale : 1f);
                    _slices[i].color = WheelColor(i, active);
                }
                if (_labels[i] != null)
                    _labels[i].color = active
                        ? new Color(0.145f, 0.122f, 0.267f, 1f)
                        : new Color(0.29f, 0.26f, 0.4f, 0.75f);
            }

            if (_hubLabel != null && _labels != null && selected < _labels.Length && _labels[selected] != null)
                _hubLabel.text = _labels[selected].text;
        }

        private void SetActive(bool active)
        {
            if (_wheelRoot != null && _wheelRoot.gameObject.activeSelf != active)
                _wheelRoot.gameObject.SetActive(active);
        }

        private int SelectionIndex()
        {
            if (_mode == WheelMode.Emote)
                return _emote != null ? (int)_emote.Selection : 0;
            return _tool != null ? (int)_tool.PendingTool : 0;
        }

        private Color WheelColor(int index, bool active)
        {
            Color c;
            switch (index)
            {
                case 0: c = new Color(0.894f, 0.518f, 0.510f, 1f); break;
                case 1: c = new Color(0.659f, 0.847f, 0.875f, 1f); break;
                case 2: c = new Color(0.949f, 0.976f, 0.949f, 1f); break;
                default: c = new Color(0.949f, 0.820f, 0.400f, 1f); break;
            }
            if (!active) c.a = 0.55f;
            return c;
        }

        private static Sprite MakeWedgeSprite(int index)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / half;
                    float a = (Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 360f) % 360f;
                    int sector = ((int)((a + 45f) / 90f)) % 4;
                    float offset = (a + 45f) % 90f;
                    bool inRange = r > 0.34f && r < 0.95f;
                    bool gap = Mathf.Abs(offset - 45f) > 42f;
                    pixels[y * size + x] = inRange && sector == index && !gap
                        ? new Color32(255, 255, 255, 255)
                        : new Color32(255, 255, 255, 0);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeRingSprite()
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / half;
                    pixels[y * size + x] = (r > 0.95f && r < 1f) || r < 0.3f
                        ? new Color32(255, 255, 255, 255)
                        : new Color32(255, 255, 255, 0);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
