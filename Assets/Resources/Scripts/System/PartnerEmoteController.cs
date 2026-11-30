// PartnerEmoteController.cs — Radial emote input (New Input System) untuk pasangan.
// Fitur: hold Q (P1) / Numpad . (P2) / LB gamepad, pilih emote dengan A/D atau D-pad, lepas untuk eksekusi.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gimersia.System
{
    public class PartnerEmoteController : MonoBehaviour
    {
        public enum EmoteType
        {
            Hug = 0,
            HighFive = 1,
            Cheer = 2,
            Tease = 3
        }

        [SerializeField] private bool _isHusband = true;
        [SerializeField] private int _playerIndex = 0;
        [SerializeField] private float _selectionDeadzone = 0.3f;

        private MoodChemistrySystem _mood;
        private EmoteType _selection = EmoteType.Hug;
        private bool _holding;

        public bool IsWheelOpen => _holding;
        public EmoteType Selection => _selection;

        private void Awake()
        {
            _mood = GetComponent<MoodChemistrySystem>();
        }

        private void Update()
        {
            bool held = IsHoldPressed();
            if (held && !_holding)
            {
                _holding = true;
                _selection = EmoteType.Hug;
            }

            if (_holding && held)
            {
                if (IsNextPressed()) _selection = (EmoteType)(((int)_selection + 1) % 4);
                if (IsPrevPressed()) _selection = (EmoteType)(((int)_selection + 3) % 4);

                Gamepad pad = _playerIndex < Gamepad.all.Count ? Gamepad.all[_playerIndex] : null;
                if (pad != null && Mathf.Abs(pad.leftStick.x.ReadValue()) > _selectionDeadzone)
                {
                    float x = pad.leftStick.x.ReadValue();
                    _selection = x > 0f ? EmoteType.HighFive : EmoteType.Hug;
                }
            }

            if (!held && _holding)
            {
                _holding = false;
                Execute(_selection);
            }
        }

        public void Execute(EmoteType emote)
        {
            if (_mood == null) return;

            switch (emote)
            {
                case EmoteType.Hug:
                    _mood.TryExecuteHug();
                    break;
                case EmoteType.HighFive:
                    _mood.TryExecuteHighFive();
                    break;
                case EmoteType.Cheer:
                    _mood.ModifyMood(8f, "Cheer Emote");
                    break;
                case EmoteType.Tease:
                    _mood.ModifyMood(6f, "Tease Emote");
                    break;
            }
        }

        private bool IsHoldPressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (_isHusband && kb.qKey.isPressed) return true;
                if (!_isHusband && kb.numpadPeriodKey.isPressed) return true;
            }

            Gamepad pad = _playerIndex < Gamepad.all.Count ? Gamepad.all[_playerIndex] : null;
            return pad != null && pad.leftShoulder.isPressed;
        }

        private bool IsNextPressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (_isHusband && kb.dKey.wasPressedThisFrame) return true;
                if (!_isHusband && kb.numpad2Key.wasPressedThisFrame) return true;
            }

            Gamepad pad = _playerIndex < Gamepad.all.Count ? Gamepad.all[_playerIndex] : null;
            return pad != null && pad.dpad.right.wasPressedThisFrame;
        }

        private bool IsPrevPressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (_isHusband && kb.aKey.wasPressedThisFrame) return true;
                if (!_isHusband && kb.numpad1Key.wasPressedThisFrame) return true;
            }

            Gamepad pad = _playerIndex < Gamepad.all.Count ? Gamepad.all[_playerIndex] : null;
            return pad != null && pad.dpad.left.wasPressedThisFrame;
        }
    }
}
