using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

[RequireComponent(typeof(PlayerMovementController))]
[RequireComponent(typeof(PlayerStaminaController))]
[RequireComponent(typeof(PlayerCarryController))]
public class PlayerAnimationController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int CarryingHash = Animator.StringToHash("IsCarrying");
    private static readonly int DashingHash = Animator.StringToHash("IsDashing");
    private static readonly int SweepingHash = Animator.StringToHash("IsSweeping");
    private static readonly int PanickingHash = Animator.StringToHash("IsPanicking");
    private static readonly int BusyHash = Animator.StringToHash("IsBusy");
    private static readonly int ThrowHash = Animator.StringToHash("Throw");
    private static readonly int HugHash = Animator.StringToHash("Hug");
    private static readonly int HighFiveHash = Animator.StringToHash("HighFive");
    private static readonly int CelebrateHash = Animator.StringToHash("Celebrate");

    [SerializeField] private Animator _animator;
    [SerializeField] private float _speedDampTime = 0.1f;
    [SerializeField] private string _toolTag = "Tool";
    [SerializeField] private float _busySpeed = 0.1f;

    [Header("Emote (Keyboard)")]
    [SerializeField] private Key _keyHug = Key.Digit1;
    [SerializeField] private Key _keyHighFive = Key.Digit2;

    [Header("Emote (Gamepad)")]
    [SerializeField] private GamepadButton _padHug = GamepadButton.DpadUp;
    [SerializeField] private GamepadButton _padHighFive = GamepadButton.DpadRight;

    private PlayerMovementController _movement;
    private PlayerStaminaController _stamina;
    private PlayerCarryController _carry;
    private PlayerInteractionController _interaction;
    private PlayerThrowController _throw;
    private bool _panic;
    private bool _busy;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovementController>();
        _stamina = GetComponent<PlayerStaminaController>();
        _carry = GetComponent<PlayerCarryController>();
        _interaction = GetComponent<PlayerInteractionController>();
        _throw = GetComponent<PlayerThrowController>();

        if (_animator == null) _animator = GetComponentInChildren<Animator>();

        if (_animator == null)
        {
            Debug.LogError("Animator tidak ditemukan.", this);
            enabled = false;
            return;
        }

        _animator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        if (_throw != null) _throw.Thrown += PlayThrow;
    }

    private void OnDisable()
    {
        if (_throw != null) _throw.Thrown -= PlayThrow;
    }

    private void Update()
    {
        Vector3 velocity = _movement.Velocity;
        velocity.y = 0f;

        float speed = _movement.BaseSpeed > 0f ? velocity.magnitude / _movement.BaseSpeed : 0f;
        bool grounded = _movement.IsGrounded;
        bool dashing = _stamina.IsDashing;
        bool lifting = _interaction != null && _interaction.CurrentLift != null;
        bool holdingTool = _carry.IsCarrying && _carry.Current.CompareTag(_toolTag);
        bool carrying = (_carry.IsCarrying && !holdingTool) || lifting;

        _busy = speed > _busySpeed || !grounded || dashing || _carry.IsCarrying || lifting;

        _animator.SetFloat(SpeedHash, speed, _speedDampTime, Time.deltaTime);
        _animator.SetBool(GroundedHash, grounded);
        _animator.SetBool(CarryingHash, carrying);
        _animator.SetBool(DashingHash, dashing);
        _animator.SetBool(SweepingHash, holdingTool && grounded);
        _animator.SetBool(PanickingHash, _panic && grounded && !_carry.IsCarrying && !lifting);
        _animator.SetBool(BusyHash, _busy);

        if (Pressed(_keyHug, _padHug)) PlayEmote(HugHash);
        else if (Pressed(_keyHighFive, _padHighFive)) PlayEmote(HighFiveHash);
    }

    // Panggil dari script game: menang -> PlayCelebrate(), kondisi panik -> SetPanic(true/false).
    public void PlayCelebrate() => PlayEmote(CelebrateHash);

    public void SetPanic(bool panic) => _panic = panic;

    private void PlayThrow() => _animator.SetTrigger(ThrowHash);

    private void PlayEmote(int hash)
    {
        if (!_busy) _animator.SetTrigger(hash);
    }

    private bool Pressed(Key key, GamepadButton button)
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && key != Key.None && kb[key].wasPressedThisFrame) return true;

        int index = _movement.PlayerIndex;
        return Gamepad.all.Count > index && Gamepad.all[index][button].wasPressedThisFrame;
    }

    [ContextMenu("Test Celebrate")]
    private void TestCelebrate() => PlayCelebrate();

    [ContextMenu("Test Panic On/Off")]
    private void TestPanic() => SetPanic(!_panic);
}