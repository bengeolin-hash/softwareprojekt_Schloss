using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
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
    private static bool _cooldown = false;
    private static double _cooldownTimer = 0;

    // 
    KeyboardState _currentKeyboardState;

    // create directory with key and mouse function assignemnts
    Dictionary<Keys, Action> actions;
    private Dictionary<Keys, bool> keyStates = new();
    private Dictionary<Keys, bool> _prevKeyStates = new();


    Dictionary<MouseButton, bool> mouseButtonStates = new Dictionary<MouseButton, bool>();
    public static Dictionary<string, Keys> KeyBindings = new Dictionary<string, Keys>
    {
        { "Nach oben", Keys.W },
        { "Nach unten", Keys.S },
        { "Nach links", Keys.A },
        { "Nach rechts", Keys.D },
        { "Heiltrank", Keys.H },
        { "Zauber", Keys.C },
        { "Truhe öffnen", Keys.E },
        { "Item aufheben", Keys.F },
        { "Zum nächsten Level", Keys.E },
        { "Dash", Keys.LeftControl },
        { "Raum wechseln", Keys.Space},
    };


    public InputHandler()
    {
        actions = new Dictionary<Keys, Action>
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
        Globals.Player.lifePoints -= 30;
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
                new System.Numerics.Vector2(Globals.Player.position.X, Globals.Player.position.Y), ItemType.Weapon);
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
        {
            Console.WriteLine("Dagger switched to Axe");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Axe,
                new System.Numerics.Vector2(Globals.Player.position.X, Globals.Player.position.Y), ItemType.Weapon);
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
        {
            Console.WriteLine("Axe switched to Speer");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Speer,
                new System.Numerics.Vector2(Globals.Player.position.X, Globals.Player.position.Y), ItemType.Weapon);
        }
        else if (Globals.Inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
        {
            Console.WriteLine("Speer switched to Sword");
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Sword,
                new System.Numerics.Vector2(Globals.Player.position.X, Globals.Player.position.Y), ItemType.Weapon);
        }            
        else
        {
            Globals.Inventory.CurrentWeapon = new Weapon(WeaponType.Sword,
                new System.Numerics.Vector2(Globals.Player.position.X, Globals.Player.position.Y), ItemType.Weapon);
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
            if (!_prevKeyStates[key]&&actions.ContainsKey(key))
            {
                _prevKeyStates[key] = true;
                actions[key]();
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

    public void HandleMouseInputWithRepeat(MouseState mouseState, MouseButton button, Action action, float repeatInterval)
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
                mouseButtonTimers[button] += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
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