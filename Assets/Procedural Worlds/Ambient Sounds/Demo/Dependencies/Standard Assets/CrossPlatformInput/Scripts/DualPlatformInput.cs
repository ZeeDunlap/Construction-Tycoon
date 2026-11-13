using UnityEngine;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace UnityStandardAssets.CrossPlatformInput
{
    /// <summary>
    /// Routes input to the legacy Input Manager or the new Input System package,
    /// depending on the active input handler configured in Player Settings.
    /// </summary>
    public static class DualPlatformInput
    {
        public static float GetAxis(string name, bool raw)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return GetAxisNewInputSystem(name);
#else
            return raw ? Input.GetAxisRaw(name) : Input.GetAxis(name);
#endif
        }

        public static bool GetButton(string name)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return GetButtonNewInputSystem(name, false, false);
#else
            return Input.GetButton(name);
#endif
        }

        public static bool GetButtonDown(string name)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return GetButtonNewInputSystem(name, true, false);
#else
            return Input.GetButtonDown(name);
#endif
        }

        public static bool GetButtonUp(string name)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return GetButtonNewInputSystem(name, false, true);
#else
            return Input.GetButtonUp(name);
#endif
        }

        public static bool GetKey(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return IsKeyPressed(key);
#else
            return Input.GetKey(key);
#endif
        }

        public static bool GetKeyUp(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return WasKeyReleased(key);
#else
            return Input.GetKeyUp(key);
#endif
        }

        public static bool GetMouseButtonUp(int button)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return WasMouseButtonReleased(button);
#else
            return Input.GetMouseButtonUp(button);
#endif
        }

        public static bool GetMouseButton(int button)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return IsMouseButtonPressed(button);
#else
            return Input.GetMouseButton(button);
#endif
        }

        public static Vector3 MousePosition()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Mouse.current != null ? (Vector3)Mouse.current.position.ReadValue() : Vector3.zero;
#else
            return Input.mousePosition;
#endif
        }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        private static float GetAxisNewInputSystem(string name)
        {
            switch (name)
            {
                case "Horizontal":
                    return ReadHorizontalAxis();
                case "Vertical":
                    return ReadVerticalAxis();
                case "Mouse X":
                    return Mouse.current != null ? Mouse.current.delta.x.ReadValue() : 0f;
                case "Mouse Y":
                    return Mouse.current != null ? Mouse.current.delta.y.ReadValue() : 0f;
                default:
                    return 0f;
            }
        }

        private static float ReadHorizontalAxis()
        {
            float value = 0f;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    value -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    value += 1f;
                }
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                float stick = gamepad.leftStick.x.ReadValue();
                if (Mathf.Abs(stick) > Mathf.Abs(value))
                {
                    value = stick;
                }
            }

            return Mathf.Clamp(value, -1f, 1f);
        }

        private static float ReadVerticalAxis()
        {
            float value = 0f;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                {
                    value -= 1f;
                }

                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                {
                    value += 1f;
                }
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                float stick = gamepad.leftStick.y.ReadValue();
                if (Mathf.Abs(stick) > Mathf.Abs(value))
                {
                    value = stick;
                }
            }

            return Mathf.Clamp(value, -1f, 1f);
        }

        private static bool GetButtonNewInputSystem(string name, bool down, bool up)
        {
            switch (name)
            {
                case "Jump":
                    return ReadJumpButton(down, up);
                default:
                    return false;
            }
        }

        private static bool ReadJumpButton(bool down, bool up)
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            if (down)
            {
                return (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                    || (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);
            }

            if (up)
            {
                return (keyboard != null && keyboard.spaceKey.wasReleasedThisFrame)
                    || (gamepad != null && gamepad.buttonSouth.wasReleasedThisFrame);
            }

            return (keyboard != null && keyboard.spaceKey.isPressed)
                || (gamepad != null && gamepad.buttonSouth.isPressed);
        }

        private static bool IsKeyPressed(KeyCode key)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            switch (key)
            {
                case KeyCode.LeftShift:
                    return keyboard.leftShiftKey.isPressed
                        || (Gamepad.current != null && Gamepad.current.leftShoulder.isPressed);
                case KeyCode.RightShift:
                    return keyboard.rightShiftKey.isPressed;
                default:
                    Key inputSystemKey = KeyFromKeyCode(key);
                    return inputSystemKey != Key.None && keyboard[inputSystemKey].isPressed;
            }
        }

        private static bool WasKeyReleased(KeyCode key)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            switch (key)
            {
                case KeyCode.LeftShift:
                    return keyboard.leftShiftKey.wasReleasedThisFrame;
                case KeyCode.RightShift:
                    return keyboard.rightShiftKey.wasReleasedThisFrame;
                case KeyCode.Escape:
                    return keyboard.escapeKey.wasReleasedThisFrame;
                default:
                    Key inputSystemKey = KeyFromKeyCode(key);
                    return inputSystemKey != Key.None && keyboard[inputSystemKey].wasReleasedThisFrame;
            }
        }

        private static bool WasMouseButtonReleased(int button)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return false;
            }

            switch (button)
            {
                case 0:
                    return mouse.leftButton.wasReleasedThisFrame;
                case 1:
                    return mouse.rightButton.wasReleasedThisFrame;
                case 2:
                    return mouse.middleButton.wasReleasedThisFrame;
                default:
                    return false;
            }
        }

        private static bool IsMouseButtonPressed(int button)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return false;
            }

            switch (button)
            {
                case 0:
                    return mouse.leftButton.isPressed;
                case 1:
                    return mouse.rightButton.isPressed;
                case 2:
                    return mouse.middleButton.isPressed;
                default:
                    return false;
            }
        }

        private static Key KeyFromKeyCode(KeyCode keyCode)
        {
            if (System.Enum.TryParse(keyCode.ToString(), out Key key))
            {
                return key;
            }

            return Key.None;
        }
#endif
    }
}
