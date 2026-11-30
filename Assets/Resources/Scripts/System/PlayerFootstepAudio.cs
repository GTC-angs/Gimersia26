// PlayerFootstepAudio.cs — Footstep tile/wood saat pemain berjalan di tanah.
using UnityEngine;

namespace Gimersia.System
{
    [RequireComponent(typeof(PlayerMovementController))]
    public class PlayerFootstepAudio : MonoBehaviour
    {
        [SerializeField] private float _stepInterval = 0.34f;
        [SerializeField] private float _minSpeed = 0.6f;
        [SerializeField] private float _groundProbe = 0.35f;

        private PlayerMovementController _move;
        private float _nextStep;

        private void Awake()
        {
            _move = GetComponent<PlayerMovementController>();
        }

        private void Update()
        {
            if (!_move.IsGrounded || Time.time < _nextStep) return;
            Vector3 v = _move.Velocity;
            if (new Vector2(v.x, v.z).magnitude < _minSpeed) return;

            _nextStep = Time.time + _stepInterval;

            bool wood = false;
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down,
                    out RaycastHit hit, _groundProbe))
            {
                string n = hit.collider.name.ToLowerInvariant();
                wood = n.Contains("wood") || n.Contains("kayu") || n.Contains("parquet");
            }

            AudioManager.Instance?.Play(wood ? SoundKey.FootstepWood : SoundKey.FootstepTile);
        }
    }
}
