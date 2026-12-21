using UnityEngine;
using UnityEngine.InputSystem;

namespace TechLine.UI
{
    public sealed class UnityInputProvider : IInputProvider
    {
        public Vector2 PointerScreenPosition
        {
            get { return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero; }
        }

        public bool PrimaryDown
        {
            get { return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame; }
        }

        public bool SecondaryDown
        {
            get { return Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame; }
        }

        public bool RotatePressed
        {
            get { return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame; }
        }

        public int HotbarIndex
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard == null)
                    return -1;
                if (keyboard.digit1Key.wasPressedThisFrame) return 0;
                if (keyboard.digit2Key.wasPressedThisFrame) return 1;
                if (keyboard.digit3Key.wasPressedThisFrame) return 2;
                if (keyboard.digit4Key.wasPressedThisFrame) return 3;
                if (keyboard.digit5Key.wasPressedThisFrame) return 4;
                return -1;
            }
        }

        public Vector2 MoveAxis
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard == null)
                    return Vector2.zero;

                float x = 0f;
                float y = 0f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
                return new Vector2(x, y);
            }
        }

        public float ScrollDelta
        {
            get { return Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f; }
        }
    }
}
