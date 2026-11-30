// PlayerToolSwitcher.cs — Wheel radial untuk mengganti alat (Hand/Broom/Mop/Duster).
// Fitur: tahan tombol switch untuk membuka wheel, A/D (atau d-pad) memilih, lepas untuk pakai.
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using data.gameplay;

public class PlayerToolSwitcher : MonoBehaviour
{
    public enum EquippedTool
    {
        Hand = 0,
        Broom = 1,
        Mop = 2,
        Duster = 3,
        None = 4
    }

    [SerializeField] private bool _isHusband = true;
    [SerializeField] private int _playerIndex = 0;
    [SerializeField] private Key _keySwitch = Key.R;
    [SerializeField] private GamepadButton _padSwitch = GamepadButton.DpadUp;

    private PlayerCleaner _cleaner;
    private EquippedTool _pending = EquippedTool.Hand;
    private bool _held;

    public EquippedTool CurrentTool { get; private set; } = EquippedTool.Hand;
    public EquippedTool PendingTool => _pending;
    public bool IsWheelOpen => _held;
    public bool CanGrab => CurrentTool == EquippedTool.Hand;
    public bool CanThrow => CurrentTool == EquippedTool.Hand;

    public bool CanClean(GrimeLevel level)
    {
        return CurrentTool switch
        {
            EquippedTool.Broom => level == GrimeLevel.Dust,
            EquippedTool.Duster => level == GrimeLevel.Dust,
            EquippedTool.Mop => level == GrimeLevel.Spill || level == GrimeLevel.Puddle,
            _ => false
        };
    }

    public string ToolName => CurrentTool switch
    {
        EquippedTool.Broom => "Sapu",
        EquippedTool.Mop => "Pel",
        EquippedTool.Duster => "Kemoceng",
        _ => "Tangan"
    };

    private void Awake()
    {
        _cleaner = GetComponent<PlayerCleaner>();
        ApplyTool();
    }

    private void Update()
    {
        bool held = HoldPressed();
        if (held && !_held)
        {
            _held = true;
            _pending = CurrentTool;
        }

        if (_held && held)
        {
            if (NextPressed()) _pending = (EquippedTool)(((int)_pending + 1) % 4);
            if (PrevPressed()) _pending = (EquippedTool)(((int)_pending + 3) % 4);
        }

        if (!held && _held)
        {
            _held = false;
            CurrentTool = _pending;
            ApplyTool();
        }
    }

    public void Cycle()
    {
        CurrentTool = (EquippedTool)(((int)CurrentTool + 1) % 4);
        _pending = CurrentTool;
        ApplyTool();
    }

    private void ApplyTool()
    {
        if (_cleaner == null) return;
        CleaningToolType tool = CurrentTool switch
        {
            EquippedTool.Broom => CleaningToolType.Broom,
            EquippedTool.Mop => CleaningToolType.Mop,
            EquippedTool.Duster => CleaningToolType.Duster,
            _ => CleaningToolType.None
        };
        _cleaner.SetTool(tool);
    }

    public void Configure(bool isHusband, int playerIndex, EquippedTool tool)
    {
        _isHusband = isHusband;
        _playerIndex = Mathf.Max(0, playerIndex);
        _keySwitch = isHusband ? Key.R : Key.Numpad3;
        CurrentTool = tool;
        _pending = tool;
        ApplyTool();
    }

    private bool HoldPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb[_keySwitch].isPressed) return true;

        return Gamepad.all.Count > _playerIndex
            && Gamepad.all[_playerIndex][_padSwitch].isPressed;
    }

    private bool NextPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (_isHusband && kb.dKey.wasPressedThisFrame) return true;
            if (!_isHusband && kb.numpad2Key.wasPressedThisFrame) return true;
        }

        Gamepad pad = Gamepad.all.Count > _playerIndex ? Gamepad.all[_playerIndex] : null;
        return pad != null && pad.dpad.right.wasPressedThisFrame;
    }

    private bool PrevPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (_isHusband && kb.aKey.wasPressedThisFrame) return true;
            if (!_isHusband && kb.numpad1Key.wasPressedThisFrame) return true;
        }

        Gamepad pad = Gamepad.all.Count > _playerIndex ? Gamepad.all[_playerIndex] : null;
        return pad != null && pad.dpad.left.wasPressedThisFrame;
    }
}
