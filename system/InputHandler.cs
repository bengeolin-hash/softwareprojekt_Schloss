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
    // Obejcts needed in the functions, given by the current scene (level or room)
    private GraphicsDeviceManager _graphics;
    private MainMenuScene _mainMenuScene;
    private Inventory _inventory;
    private Player _player;
    private Trude _trude;
    ContentManager _content;
    private StatisticsScene _statisticsScene;
    private AchievementsScene _achievementsScene;

    private static bool _cooldown = false;
    private static double _cooldownTimer = 0;

    // 
    KeyboardState _currentKeyboardState;

    // create directory with key and mouse function assignemnts
    Dictionary<Keys, Action> actions;
    private Dictionary<Keys, bool> keyStates = new();
    private Dictionary<Keys, bool> _prevKeyStates = new();


    Dictionary<MouseButton, bool> mouseButtonStates = new Dictionary<MouseButton, bool>();


    public InputHandler(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene,
        Inventory inventory, Player player, Trude trude, StatisticsScene statisticsScene,
        AchievementsScene achievementsScene)
    {
        _content = content;
        _graphics = graphics;
        _mainMenuScene = mainMenuScene;
        _inventory = inventory;
        _player = player;
        _trude = trude;
        _statisticsScene = statisticsScene;
        _achievementsScene = achievementsScene;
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
        if (_inventory.CurrentCast.CastType == CastType.Ghost)
        {
            //ghostsInList.Add(new Ghost(Content, _graphics, _player, new Vector2(_world.position.X + Mouse.GetState().X, _world.position.Y + Mouse.GetState().Y)));
        }

    }

protected void ActionU()
    {
        _trude.ToggleIfTrudeIsWherePlayerIs();
    }
    
    protected void ActionP()
    {
        _trude.Revive();
    }
    protected void ActionL()
    {
        _player.lifePoints -= 30;
        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
        _achievementsScene.SetUnantastbarDidGetDamage();
    }

    protected void ActionT()
    {
        _trude.SetLifepoints(-75);
    }
        
    protected void ActionM()
    {
        //Save
    }

    protected void ActionZ()
    {
        if (_inventory.CurrentWeapon.WeaponType is WeaponType.Sword)
        {
            Console.WriteLine("Sword switched to Dagger");
            _inventory.CurrentWeapon = new Weapon(WeaponType.Dagger, _content,
                new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
        }
        else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
        {
            Console.WriteLine("Dagger switched to Axe");
            _inventory.CurrentWeapon = new Weapon(WeaponType.Axe, _content,
                new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
        }
        else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
        {
            Console.WriteLine("Axe switched to Speer");
            _inventory.CurrentWeapon = new Weapon(WeaponType.Speer, _content,
                new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
        }
        else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
        {
            Console.WriteLine("Speer switched to Sword");
            _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
        }            
        else
        {
            _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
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