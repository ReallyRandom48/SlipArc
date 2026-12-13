#if UNITY_6000_0_OR_NEWER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
namespace Slip
{
    public sealed class UnityControls
    {
        readonly bool[] down = new bool[512], press = new bool[512];
        static int Code(Key k)
        {
            if (k >= Key.A && k <= Key.Z)
                return 65 + (int)k - (int)Key.A;
            if (k >= Key.Digit1 && k <= Key.Digit9)
                return 49 + (int)k - (int)Key.Digit1;
            switch (k)
            {
                case Key.Digit0:
                    return 48;
                case Key.Enter:
                    return 13;
                case Key.PageUp: return 33;
                case Key.PageDown: return 34;
                case Key.Space:
                    return 32;
                case Key.Escape:
                    return 27;
                case Key.UpArrow:
                    return 38;
                case Key.DownArrow:
                    return 40;
                case Key.LeftArrow:
                    return 37;
                case Key.RightArrow:
                    return 39;
                case Key.Backspace:
                    return 8;
                case Key.LeftShift:
                    return 16;
                case Key.LeftCtrl:
                    return 17;
                default:
                    return 0;
            }
        }
        public void Read(Game game)
        {
            System.Array.Clear(press, 0, 512);
            System.Array.Clear(down, 0, 512);
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            foreach (var key in keyboard.allKeys)
            {
                int k = Code(key.keyCode);
                if (k == 0)
                    continue;
                down[k] = key.isPressed;
                press[k] = key.wasPressedThisFrame;
            }
            var p = Gamepad.current;
            PadInput pad = default;
            if (p != null)
            {
                var stick = p.leftStick.ReadValue();
                pad = new PadInput
                {
                    x = stick.x,
                    y = stick.y,
                    gas = p.rightTrigger.ReadValue(),
                    brake = p.leftTrigger.ReadValue(),
                    left = p.leftShoulder.isPressed,
                    right = p.rightShoulder.isPressed,
                    fire = p.buttonSouth.isPressed,
                    rear = p.buttonEast.isPressed,
                    back = p.buttonEast.isPressed,
                    start = p.startButton.isPressed,
                    recover = p.buttonNorth.isPressed,
                    cam = p.buttonWest.isPressed,
                    up = p.dpad.up.isPressed || stick.y > .55f,
                    down = p.dpad.down.isPressed || stick.y < -.55f,
                    prev = p.dpad.left.isPressed || stick.x < -.55f,
                    next = p.dpad.right.isPressed || stick.x > .55f
                };
            }
            game.Input(down, press, pad);
        }
    }
}
#endif
