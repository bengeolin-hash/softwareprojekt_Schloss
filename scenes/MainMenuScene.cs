using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Content;
using Rectangle = System.Drawing.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class MainMenuScene
{
    private GraphicsDeviceManager _graphics;

    // Diese Variablen geben nach außen, was gedrückt wurde
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;

    // Positionierung und Größe der Buttons
    private Vector2 _buttonSize;
    private Vector2 _positionOfFirstButton;
    private int _gapBetweenButtons;
    private MouseState _prevMouseState;
    private readonly Texture2D _buttonTexture;
    private SpriteFont _font;
    public GraphicsDevice GraphicsDevice { get; set; }

    // Button Texturen
    private Texture2D _buttonTextureButtonNeuesSpiel;
    private Texture2D _buttonTextureButtonSpielLaden;
    private Texture2D _buttonTextureButtonAchievements;
    private Texture2D _buttonTextureButtonStatistiken;
    private Texture2D _buttonTextureButtonOptionen;
    private Texture2D _buttonTextureButtonControls;
    private Texture2D _mainMenuBackgroundTexture;

    private Texture2D _buttonTextureButtonSpielBeenden;

    // Hitboxes der Buttons für den Mausklick
    private Rectangle _buttonHitboxButtonNeuesSpiel;
    private Rectangle _buttonHitboxButtonSpielLaden;
    private Rectangle _buttonHitboxButtonAchievements;
    private Rectangle _buttonHitboxButtonStatistiken;
    private Rectangle _buttonHitboxButtonOptionen;
    private Rectangle _buttonHitboxButtonControls;
    private Rectangle _buttonHitboxButtonSpielBeenden;
    
    private float _stretchBackgroundBy;
    private SpriteBatch _spriteBatch;
    private readonly ContentManager _content;

    public MainMenuScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _content = content;

        _buttonTextureButtonNeuesSpiel = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _buttonTextureButtonSpielLaden = content.Load<Texture2D>("MainMenuButton_SpielLaden");
        _buttonTextureButtonAchievements = content.Load<Texture2D>("MainMenuButton_Achievements");
        _buttonTextureButtonStatistiken = content.Load<Texture2D>("MainMenuButton_Statistiken");
        _buttonTextureButtonOptionen = content.Load<Texture2D>("MainMenuButton_Optionen");
        _buttonTextureButtonControls = content.Load<Texture2D>("MainMenuButton_Controls");
        _buttonTextureButtonSpielBeenden = content.Load<Texture2D>("MainMenuButton_SpielBeenden");

        // Hintergrundbild über gesamtes Fenster strecken
        _mainMenuBackgroundTexture = content.Load<Texture2D>("MainMenu_Background");
        if (_mainMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_mainMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        }
        else if (_mainMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_mainMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        _activeScene = activeScene;
        MainMenuChoice = MainMenuChoice.NOTCHOSEN;

        // Positionierung der Buttons
        _buttonSize.X = 200;
        _buttonSize.Y = 65;
        _gapBetweenButtons = 10;
        _positionOfFirstButton.X = _graphics.PreferredBackBufferWidth / 2;
        _positionOfFirstButton.Y = _gapBetweenButtons;

        _buttonHitboxButtonNeuesSpiel = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y, (int)(_buttonSize.X), (int)(_buttonSize.Y));
        _buttonHitboxButtonSpielLaden = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 1 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
        _buttonHitboxButtonAchievements = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 2 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
        _buttonHitboxButtonStatistiken = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 3 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
        _buttonHitboxButtonOptionen = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 4 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
        _buttonHitboxButtonControls = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 5 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
        _buttonHitboxButtonSpielBeenden = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 6 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X),
            (int)(_buttonSize.Y));
    }

    public void Update()
    {
        Input();
    }

    private void Input()
    {
        MouseState mouse = Mouse.GetState();
        Point mousePosition = mouse.Position;
        var keyboardState = Keyboard.GetState();

        // Die einzelnen Buttons schalten um, welchen Enum State von MainMenuChoice gewählt wurde
        if (Mouse.GetState().LeftButton == ButtonState.Pressed)
        {
            if (_buttonHitboxButtonNeuesSpiel.Contains(mousePosition.X, mousePosition.Y))
            {
                MainMenuChoice =
                    MainMenuChoice
                        .NEWGAME; // Wenn im MainMenuChoice 'NEWGAME' ausgewählt ist, wird die Json-Datei resettet
                _activeScene.activeScene = Scenes.LEVEL;
                Console.WriteLine($"Button 'Neues Spiel' pressed: {MainMenuChoice.ToString()}");
            }
            else if (_buttonHitboxButtonSpielLaden.Contains(mousePosition.X, mousePosition.Y))
            {
                MainMenuChoice =
                    MainMenuChoice
                        .LOADGAME; // // Wenn im MainMenuChoice 'LOADGAME' ausgewählt ist, wird aus der Json-Datei geladen
                _activeScene.activeScene = Scenes.LEVEL;
                Console.WriteLine($"Button 'Spiel Laden' pressed: {MainMenuChoice.ToString()}");
            }
            else if (_buttonHitboxButtonAchievements.Contains(mousePosition.X, mousePosition.Y))
            {
                _activeScene.activeScene = Scenes.ACHIEVEMENTS;
            }
            else if (_buttonHitboxButtonStatistiken.Contains(mousePosition.X, mousePosition.Y))
            {
                _activeScene.activeScene = Scenes.STATISTICS;
            }
            else if (_buttonHitboxButtonOptionen.Contains(mousePosition.X, mousePosition.Y))
            {
                _activeScene.activeScene = Scenes.OPTIONS;
            }
            else if (_buttonHitboxButtonControls.Contains(mousePosition.X, mousePosition.Y))
            {
                _activeScene.activeScene = Scenes.CONTROLS;
            }
            else if (_buttonHitboxButtonSpielBeenden.Contains(mousePosition.X, mousePosition.Y))
            {
                _activeScene.activeScene = Scenes.EXIT; // Diese Scene führt dazu, dass das Spiel geschlossen wird
            }
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_mainMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero,
                1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonNeuesSpiel,
                new Vector2(_buttonHitboxButtonNeuesSpiel.X, _buttonHitboxButtonNeuesSpiel.Y), null, Color.White, 0f,
                Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonSpielLaden,
                new Vector2(_buttonHitboxButtonSpielLaden.X, _buttonHitboxButtonSpielLaden.Y), null, Color.White, 0f,
                Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonAchievements,
                new Vector2(_buttonHitboxButtonAchievements.X, _buttonHitboxButtonAchievements.Y), null, Color.White,
                0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonStatistiken,
                new Vector2(_buttonHitboxButtonStatistiken.X, _buttonHitboxButtonStatistiken.Y), null, Color.White, 0f,
                Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonOptionen,
                new Vector2(_buttonHitboxButtonOptionen.X, _buttonHitboxButtonOptionen.Y), null, Color.White, 0f,
                Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonControls,
                new Vector2(_buttonHitboxButtonControls.X, _buttonHitboxButtonControls.Y), null, Color.White,
                0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_buttonTextureButtonSpielBeenden,
                new Vector2(_buttonHitboxButtonSpielBeenden.X, _buttonHitboxButtonSpielBeenden.Y), null, Color.White,
                0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }

public static class Content
{
}
    