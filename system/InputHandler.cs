using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;

namespace Schloss;
/*
 * Mit der Funktion HandleKeyInput() werden die Tastendrücke nur einmal regristiert wenn man eine Taste drückt und nicht
 * mehrere male
 *
 * Hier können dann noch weitere Sachen reinkommen, wie das gedrückt Halten von einer Taste und etc
 */
// Spiel speichern
public class InputHandler
{ 
    KeyboardState _currentKeyboardState;

    // create directory with key and mouse function assignemnts
    Dictionary<Keys, Action> _actions;
    private Dictionary<Keys, bool> _keyStates = new();
    private Dictionary<Keys, bool> _prevKeyStates = new();


    Dictionary<MouseButton, bool> _mouseButtonStates = new Dictionary<MouseButton, bool>();
    public static Dictionary<string, Keys> KeyBindings;


    public InputHandler()
    {
        _actions = new Dictionary<Keys, Action>
        {
            { Keys.Z, ActionZ }, // Swich between Weapons anytime (demo use)
            { Keys.L, ActionL }, // -30 LP from player
            { Keys.T, ActionT }, // -75 LP from Trude
            { Keys.M, ActionM }, // Save
            { Keys.P, ActionP }, // Revive Trude
            { Keys.U, ActionU }, // Trude an oder ausschalten.
            { Keys.C, ActionC }, // Create 1 Ghost
            { Keys.B, ActionB }, // Save
            { Keys.A, ActionA }, // Save
        };
    }

    // Functions 
    protected void ActionA()
    {
        //
    }

    protected void ActionB()
    {
        //
    }

    protected void ActionC()
    {
        /*if (Globals.Inventory.CurrentCast.CastType == CastType.Ghost)
        {
            //ghostsInList.Add(new Ghost(Content, _graphics, Globals.Player, new Vector2(_world.position.X + Mouse.GetState().X, _world.position.Y + Mouse.GetState().Y)));
        }*/

    }

protected void ActionU()
    {
        Globals.Trude.ToggleIfTrudeIsWherePlayerIs();
    }
    
    protected void ActionP()
    {
        Globals.Trude.Revive();
    }
    protected void ActionL()
    {
        Globals.Player.LifePoints -= 30;
        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
        Globals.AchievementsScene.SetUnantastbarDidGetDamage();
    }

    protected void ActionT()
    {
        Globals.Trude.SetLifepoints(-75);
    }
        
    protected void ActionM()
    {
        //Save
    }

    protected void ActionZ()
    {
        if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Sword)
        {
            Console.WriteLine("Sword switched to Dagger");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Dagger,
                new System.Numerics.Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), ItemType.Weapon, Globals.GetWeaponGrade());
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
        {
            Console.WriteLine("Dagger switched to Axe");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Axe,
                new System.Numerics.Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), ItemType.Weapon, Globals.GetWeaponGrade());
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
        {
            Console.WriteLine("Axe switched to Speer");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Speer,
                new System.Numerics.Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), ItemType.Weapon, Globals.GetWeaponGrade());
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
        {
            Console.WriteLine("Speer switched to Sword");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Sword,
                new System.Numerics.Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), ItemType.Weapon, Globals.GetWeaponGrade());
        }            
        else
        {
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Sword,
                new System.Numerics.Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), ItemType.Weapon, Globals.GetWeaponGrade());
        }
    }


    // check all method with checking whether the button was released in the meantime
    protected void CheckAllKeyboardInputs(KeyboardState keyboardState)
    {
        _currentKeyboardState = keyboardState;
        // TODO: check mouse input
        // should we even do a similar thing with the mouse?
        // check all assigned keyboard inputs
        Keys[] pressedKeys = _currentKeyboardState.GetPressedKeys();
        
        foreach (Keys key in pressedKeys)
        {
            if (!_prevKeyStates.ContainsKey(key))
            {
                _prevKeyStates.Add(key, false);
            }
            if (!_prevKeyStates[key]&&_actions.ContainsKey(key))
            {
                _prevKeyStates[key] = true;
                _actions[key]();
                Console.WriteLine($"Action key: {key}");                
            }
        }

        foreach (Keys k in _prevKeyStates.Keys)
        {
            if (!pressedKeys.Contains(k))
            {
                _prevKeyStates[k] = false;
            }
        }
    }

    public void HandleKeyInput(KeyboardState keyboardState, Keys key, Action action)
    {
        if (!_keyStates.ContainsKey(key)) _keyStates[key] = false;

        if (keyboardState.IsKeyDown(key))
        {
            _keyStates[key] = true;
        }
        else if (_keyStates[key])
        {
            _keyStates[key] = false;
            action.Invoke();
        }
    }

    
    protected void HandleMouseInput(MouseState mouseState, MouseButton button, Action action)
    {
        if (!_mouseButtonStates.ContainsKey(button)) 
            _mouseButtonStates[button] = false;

        bool isButtonDown = IsMouseButtonDown(mouseState, button);

        if (isButtonDown)
        {
            _mouseButtonStates[button] = true;
        }
        else if (_mouseButtonStates[button]) // Losgelassen
        {
            _mouseButtonStates[button] = false;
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

    Dictionary<MouseButton, float> _mouseButtonTimers = new Dictionary<MouseButton, float>();

    public void HandleMouseInputWithRepeat(MouseState mouseState, MouseButton button, Action action, float repeatInterval)
    {
        if (!_mouseButtonStates.ContainsKey(button)) _mouseButtonStates[button] = false;
        if (!_mouseButtonTimers.ContainsKey(button)) _mouseButtonTimers[button] = 0f;

        bool isButtonDown = IsMouseButtonDown(mouseState, button);

        if (isButtonDown)
        {
            if (!_mouseButtonStates[button]) // Taste wurde gerade gedrückt
            {
                _mouseButtonTimers[button] = 0f; // Timer zurücksetzen
                action.Invoke(); // Sofortige Aktion bei erstmaligem Drücken
            }
            else
            {
                _mouseButtonStates[button] = true;
                _mouseButtonTimers[button] += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
                if (_mouseButtonTimers[button] >= repeatInterval) // Aktion bei Intervall auslösen
                {
                    _mouseButtonTimers[button] -= repeatInterval; // Timer anpassen
                    action.Invoke();
                }
            }
        }
        else if (_mouseButtonStates[button]) // Taste wurde losgelassen
        {
            _mouseButtonStates[button] = false;
            _mouseButtonTimers[button] = 0f; // Timer zurücksetzen
        }
    }

    
    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }
    



}