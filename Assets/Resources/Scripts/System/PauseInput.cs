// PauseInput.cs — Toggle pause via Escape (keyboard) atau Start (gamepad), New Input System.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gimersia.System
{
    public class PauseInput : MonoBehaviour
    {
        private PauseMenuUI _pause;

        private void Awake()
        {
            _pause = FindFirstObjectByType<PauseMenuUI>();
        }

        private void Update()
        {
            if (_pause == null) return;

            bool pressed = false;
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) pressed = true;

            Gamepad pad = Gamepad.current;
            if (pad != null && pad.startButton.wasPressedThisFrame) pressed = true;

            if (pressed) _pause.TogglePause();
        }
    }
}
