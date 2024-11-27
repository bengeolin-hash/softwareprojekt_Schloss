using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Schloss;
/*
 * Mit der Funktion HandleKeyInput() werden die Tastendrücke nur einmal regristiert wenn man eine Taste drückt und nicht
 * mehrere male
 *
 * Hier können dann noch weitere Sachen reinkommen, wie das gedrückt Halten von einer Taste und etc
 */
public class InputHandler
{
    protected void HandleKeyInput(KeyboardState keyboardState, Keys key, Action action)
    {
        if (!keyStates.ContainsKey(key)) keyStates[key] = false;

        if (keyboardState.IsKeyDown(key))
        {
            keyStates[key] = true;
        }
        else if (keyStates[key])
        {
            keyStates[key] = false;
            action.Invoke();
        }
    }

    private Dictionary<Keys, bool> keyStates = new();
    
    Dictionary<MouseButton, bool> mouseButtonStates = new Dictionary<MouseButton, bool>();

    protected void HandleMouseInput(MouseState mouseState, MouseButton button, Action action)
    {
        if (!mouseButtonStates.ContainsKey(button)) 
            mouseButtonStates[button] = false;

        bool isButtonDown = IsMouseButtonDown(mouseState, button);

        if (isButtonDown)
        {
            mouseButtonStates[button] = true;
        }
        else if (mouseButtonStates[button]) // Losgelassen
        {
            mouseButtonStates[button] = false;
            action.Invoke();
        }
    }

// Hilfsfunktion, um den Zustand der jeweiligen Maustaste zu prüfen
    bool IsMouseButtonDown(MouseState mouseState, MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => mouseState.LeftButton == ButtonState.Pressed,
            MouseButton.Right => mouseState.RightButton == ButtonState.Pressed,
            MouseButton.Middle => mouseState.MiddleButton == ButtonState.Pressed,
            _ => false
        };
    }

    Dictionary<MouseButton, float> mouseButtonTimers = new Dictionary<MouseButton, float>();

    public void HandleMouseInputWithRepeat(MouseState mouseState, MouseButton button, Action action, float repeatInterval, GameTime gameTime)
    {
        if (!mouseButtonStates.ContainsKey(button)) mouseButtonStates[button] = false;
        if (!mouseButtonTimers.ContainsKey(button)) mouseButtonTimers[button] = 0f;

        bool isButtonDown = IsMouseButtonDown(mouseState, button);

        if (isButtonDown)
        {
            if (!mouseButtonStates[button]) // Taste wurde gerade gedrückt
            {
                mouseButtonTimers[button] = 0f; // Timer zurücksetzen
                action.Invoke(); // Sofortige Aktion bei erstmaligem Drücken
            }
            else
            {
                mouseButtonStates[button] = true;
                mouseButtonTimers[button] += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (mouseButtonTimers[button] >= repeatInterval) // Aktion bei Intervall auslösen
                {
                    mouseButtonTimers[button] -= repeatInterval; // Timer anpassen
                    action.Invoke();
                }
            }
        }
        else if (mouseButtonStates[button]) // Taste wurde losgelassen
        {
            mouseButtonStates[button] = false;
            mouseButtonTimers[button] = 0f; // Timer zurücksetzen
        }
    }

    
    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }

}