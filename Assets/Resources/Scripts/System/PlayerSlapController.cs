// PlayerSlapController.cs — Slap komikal: dorong objek/pasangan terdekat & sedikit menurunkan mood.
// Input: C (P1) / Numpad4 (P2) / Gamepad East, cooldown singkat.
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Gimersia.System
{
    public class PlayerSlapController : MonoBehaviour
    {
        [SerializeField] private bool _isHusband = true;
        [SerializeField] private int _playerIndex = 0;
        [SerializeField] private Key _keySlap = Key.C;
        [SerializeField] private GamepadButton _padSlap = GamepadButton.East;
        [SerializeField] private float _range = 1.4f;
        [SerializeField] private float _impulse = 4f;
        [SerializeField] private float _cooldown = 0.8f;
        [SerializeField] private float _moodPenalty = 2f;

        public event global::System.Action OnSlapExecuted;

        private float _nextAllowed;

        private void Update()
        {
            if (Time.time < _nextAllowed || !Pressed()) return;
            _nextAllowed = Time.time + _cooldown;
            Slap();
        }

        public void Slap()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, _range);
            Collider nearest = null;
            float best = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                Collider hit = hits[i];
                if (hit.transform.IsChildOf(transform)) continue;
                float d = (hit.transform.position - transform.position).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    nearest = hit;
                }
            }

            if (nearest == null) return;

            Vector3 away = (nearest.transform.position - transform.position).normalized;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f) away = transform.forward;

            Rigidbody body = nearest.attachedRigidbody;
            if (body != null && !body.isKinematic)
            {
                body.AddForce(away * _impulse, ForceMode.VelocityChange);
            }

            MoodChemistrySystem mood = nearest.GetComponentInParent<MoodChemistrySystem>();
            if (mood != null) mood.ModifyMood(-_moodPenalty, "Slap");
            OnSlapExecuted?.Invoke();
        }

        public void Configure(bool isHusband, int playerIndex)
        {
            _isHusband = isHusband;
            _playerIndex = Mathf.Max(0, playerIndex);
            _keySlap = isHusband ? Key.C : Key.Numpad4;
        }

        private bool Pressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb[_keySlap].wasPressedThisFrame) return true;

            return Gamepad.all.Count > _playerIndex
                && Gamepad.all[_playerIndex][_padSlap].wasPressedThisFrame;
        }
    }
}
