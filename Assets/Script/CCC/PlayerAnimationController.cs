using UnityEngine;

[RequireComponent(typeof(PlayerMovementController))]
[RequireComponent(typeof(PlayerStaminaController))]
[RequireComponent(typeof(PlayerCarryController))]
public class PlayerAnimationController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int CarryingHash = Animator.StringToHash("IsCarrying");
    private static readonly int DashingHash = Animator.StringToHash("IsDashing");

    [SerializeField] private Animator _animator;
    [SerializeField] private float _speedDampTime = 0.1f;

    private PlayerMovementController _movement;
    private PlayerStaminaController _stamina;
    private PlayerCarryController _carry;
    private PlayerInteractionController _interaction;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovementController>();
        _stamina = GetComponent<PlayerStaminaController>();
        _carry = GetComponent<PlayerCarryController>();
        _interaction = GetComponent<PlayerInteractionController>();

        if (_animator == null) _animator = GetComponentInChildren<Animator>();

        if (_animator == null)
        {
            Debug.LogError("Animator tidak ditemukan.", this);
            enabled = false;
            return;
        }

        _animator.applyRootMotion = false;
    }

    private void Update()
    {
        Vector3 velocity = _movement.Velocity;
        velocity.y = 0f;

        float speed = _movement.BaseSpeed > 0f ? velocity.magnitude / _movement.BaseSpeed : 0f;
        bool isCoOpLifting = _interaction != null && _interaction.CurrentLift != null;

        _animator.SetFloat(SpeedHash, speed, _speedDampTime, Time.deltaTime);
        _animator.SetBool(GroundedHash, _movement.IsGrounded);
        _animator.SetBool(CarryingHash, _carry.IsCarrying || isCoOpLifting);
        _animator.SetBool(DashingHash, _stamina.IsDashing);
    }
}