using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;

namespace MonoLibrary.Input;

public struct ActionBindings(List<Keys> keys, List<MouseButton> mouseButtons, List<Buttons> buttons)
{
    public IReadOnlyList<Keys> Keys { get; private set; } = keys;
    public IReadOnlyList<MouseButton> MouseButtons { get; private set; } = mouseButtons;
    public IReadOnlyList<Buttons> GamePadButtons { get; private set; } = buttons;

    public void SetBindings(List<Keys> keys, List<MouseButton> mouseButtons, List<Buttons> buttons)
    {
        Keys = keys;
        MouseButtons = mouseButtons;
        GamePadButtons = buttons;
    }
}

public class InputBuffer
{
    public static byte Length { get; private set; }
    public byte Index { get; private set; } = Length++;
    public void DecrementIndex()
    {
        Index--;
    }
    public static void DecrementLength()
    {
        Length--;
    }
}

public class InputController<TAction>() where TAction : Enum
{
    private readonly Dictionary<TAction, ActionBindings> _keyBindings = [];
    private readonly Dictionary<TAction, InputBuffer> _buffer = [];

    public void SetBinding(TAction action, ActionBindings binds)
    {
        _keyBindings[action] = binds;
    }

    public void DebufferInput(TAction action)
    {
        int index = _buffer[action].Index;
        _buffer.Remove(action);

        foreach (InputBuffer input in _buffer.Values)
        {
            if (input.Index > index)
            {
                input.DecrementIndex();
            }
        }

        InputBuffer.DecrementLength();
    }

    public void Update(int playerIndex = 0)
    {
        foreach (TAction action in _keyBindings.Keys)
        {
            if (_buffer.ContainsKey(action) && IsActionReleased(action, playerIndex))
            {
                DebufferInput(action);
            }
        }

        foreach (TAction action in _keyBindings.Keys)
        {
            if (WasActionJustPressed(action, playerIndex))
            {
                _buffer[action] = new();
            }
        }
    }

    private bool CheckBinding(TAction action, Func<Keys, bool> keys, Func<MouseButton, bool> mouseButtons, Func<Buttons, bool> buttons)
    {
        ActionBindings binds = _keyBindings[action];

        foreach (Keys key in binds.Keys)
        {
            if (keys(key)) return true;
        }

        foreach (MouseButton button in binds.MouseButtons)
        {
            if (mouseButtons(button)) return true;
        }

        foreach (Buttons gamePadButton in binds.GamePadButtons)
        {
            if (buttons(gamePadButton)) return true;
        }

        return false;
    }

    public bool IsActionPressed(TAction action, int playerIndex = 0)
    {
        return CheckBinding(action, Core.InputManager.Keyboard.IsKeyDown, Core.InputManager.Mouse.IsButtonDown, Core.InputManager.GamePads[playerIndex].IsButtonDown);
    }

    public bool IsActionReleased(TAction action, int playerIndex = 0)
    {
        return CheckBinding(action, Core.InputManager.Keyboard.IsKeyUp, Core.InputManager.Mouse.IsButtonUp, Core.InputManager.GamePads[playerIndex].IsButtonUp);
    }

    public bool WasActionJustPressed(TAction action, int playerIndex = 0)
    {
        return CheckBinding(action, Core.InputManager.Keyboard.WasKeyJustPressed, Core.InputManager.Mouse.WasButtonJustPressed, Core.InputManager.GamePads[playerIndex].WasButtonJustPressed);
    }

    public bool WasActionJustReleased(TAction action, int playerIndex = 0)
    {
        return CheckBinding(action, Core.InputManager.Keyboard.WasKeyJustReleased, Core.InputManager.Mouse.WasButtonJustReleased, Core.InputManager.GamePads[playerIndex].WasButtonJustReleased);
    }

    public bool IsActionBuffered(TAction action, int playerIndex = 0)
    {
        return _buffer.ContainsKey(action);
    }
}