using System;
using System.Collections.Generic;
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
}