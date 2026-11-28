// PlayerStatusUI.cs — In-game player HUD status display (Avatar portrait, name label, and stamina bar).
// Fitur: Pemantauan stamina dari PlayerStaminaController, diferensiasi warna P1 (Coral) dan P2 (Aqua), peringatan stamina habis.
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStatusUI : MonoBehaviour
{
    public enum PlayerRole
    {
        Husband_P1,
        Wife_P2
    }

    [Header("Player Target")]
    [SerializeField] private PlayerRole _role = PlayerRole.Husband_P1;
    [SerializeField] private PlayerStaminaController _staminaController;

    [Header("UI References")]
    [SerializeField] private Image _portraitImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _staminaSlider;
    [SerializeField] private Image _staminaFillImage;

    [Header("Role Colors (Art Direction)")]
    [Tooltip("Warna aksen P1 Suami (Coral Blush #E38382).")]
    [SerializeField] private Color _p1Color = new Color32(0xE3, 0x83, 0x82, 0xFF);

    [Tooltip("Warna aksen P2 Istri (Pastel Aqua #A8D8DF).")]
    [SerializeField] private Color _p2Color = new Color32(0xA8, 0xD8, 0xDF, 0xFF);

    [Tooltip("Warna peringatan saat stamina habis/lelah (Critical Red #C94F4F).")]
    [SerializeField] private Color _exhaustedColor = new Color32(0xC9, 0x4F, 0x4F, 0xFF);

    [Header("Stamina Settings")]
    [Tooltip("Ambang batas stamina rendah untuk peringatan warna.")]
    [SerializeField] private float _lowStaminaThreshold = 0.2f;

    private void Start()
    {
        initializeVisual();
    }

    private void Update()
    {
        updateStamina();
    }

    /// <summary>
    /// Mengatur target PlayerStaminaController secara manual / via script.
    /// </summary>
    public void SetTargetController(PlayerStaminaController controller, PlayerRole role)
    {
        _staminaController = controller;
        _role = role;
        initializeVisual();
    }

    private void initializeVisual()
    {
        Color roleColor = _role == PlayerRole.Husband_P1 ? _p1Color : _p2Color;

        if (_nameText != null)
        {
            _nameText.text = _role == PlayerRole.Husband_P1 ? "Suami (P1)" : "Istri (P2)";
            _nameText.color = roleColor;
        }

        if (_staminaFillImage != null)
        {
            _staminaFillImage.color = roleColor;
        }
    }

    private void updateStamina()
    {
        if (_staminaController == null || _staminaSlider == null) return;

        float currentStamina = _staminaController.Stamina;
        _staminaSlider.value = currentStamina;

        if (_staminaFillImage != null)
        {
            Color defaultColor = _role == PlayerRole.Husband_P1 ? _p1Color : _p2Color;
            _staminaFillImage.color = currentStamina <= _lowStaminaThreshold ? _exhaustedColor : defaultColor;
        }
    }
}
