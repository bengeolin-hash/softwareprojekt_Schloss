using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.Marshalling;
using System.Text.Json;
using Microsoft.Xna.Framework.Content;
using Rectangle = System.Drawing.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class MainMenuScene
{
    private GraphicsDeviceManager _graphics;
    private readonly GraphicsDevice _graphicsDevice;

    public static bool Techdemo;
    private readonly SpriteFont _font;

    // Diese Variablen geben nach außen, was gedrückt wurde
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;

    // Positionierung und Größe der Buttons
    private Vector2 _buttonSize;
    private Vector2 _positionOfFirstButton;
    private int _gapBetweenButtons;
    private MouseState _prevMouseState;
    public GraphicsDevice GraphicsDevice { get; set; }

    private  Texture2D _mainMenuBackgroundTexture;
    
    // Button Texturen
    private readonly Texture2D _buttonTextureButtonNeuesSpiel;
    private readonly Texture2D _buttonTextureButtonSpielLaden;
    private readonly Texture2D _buttonTextureButtonAchievements;
    private readonly Texture2D _buttonTextureButtonStatistiken;
    private readonly Texture2D _buttonTextureButtonOptionen;
    private readonly Texture2D _buttonTextureButtonControls;
    private readonly Texture2D _buttonTextureButtonSpielBeenden;
    private readonly Texture2D _buttonTextureButtonTechDemo;
    
    private readonly Button _newGameButton;
    private readonly Vector2 _newGameButtonPosition;   
    private readonly Button _loadGameButton;
    private readonly Vector2 _loadGameButtonPosition;   
    private readonly Button _achievementsButton;
    private readonly Vector2 _achievementsButtonPosition;   
    private readonly Button _statisticsButton;
    private readonly Vector2 _statisticsButtonPosition;   
    private readonly Button _optionsButton;
    private readonly Vector2 _optionsButtonPosition;   
    private readonly Button _controlsButton;
    private readonly Vector2 _controlsButtonPosition;   
    private readonly Button _exitButton;
    private readonly Vector2 _exitButtonPosition;
    private readonly Button _techDemoButton;
    private readonly Vector2 _techDemoButtonPosition;
    
    // Hitboxes der Buttons für den Mausklick
    private Rectangle _buttonHitboxButtonNeuesSpiel;
    private Rectangle _buttonHitboxButtonSpielLaden;
    private Rectangle _buttonHitboxButtonAchievements;
    private Rectangle _buttonHitboxButtonStatistiken;
    private Rectangle _buttonHitboxButtonOptionen;
    private Rectangle _buttonHitboxButtonControls;
    private Rectangle _buttonHitboxButtonSpielBeenden;
    private Rectangle _buttonHitboxButtonTechDemo;
    
    private float _stretchBackgroundBy;
    private readonly ContentManager _content;

    public MainMenuScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _graphicsDevice = graphics.GraphicsDevice; // Zugriff auf GraphicsDevice

        _content = content;
        _font = content.Load<SpriteFont>("font");

        _buttonTextureButtonNeuesSpiel = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _buttonTextureButtonSpielLaden = content.Load<Texture2D>("MainMenuButton_SpielLaden");
        _buttonTextureButtonAchievements = content.Load<Texture2D>("MainMenuButton_Achievements");
        _buttonTextureButtonStatistiken = content.Load<Texture2D>("MainMenuButton_Statistiken");
        _buttonTextureButtonOptionen = content.Load<Texture2D>("MainMenuButton_Optionen");
        _buttonTextureButtonControls = content.Load<Texture2D>("MainMenuButton_Controls");
        _buttonTextureButtonSpielBeenden = content.Load<Texture2D>("MainMenuButton_SpielBeenden");
        _buttonTextureButtonTechDemo = content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        
        _mainMenuBackgroundTexture = _content.Load<Texture2D>("MainMenu_Background");

        _activeScene = activeScene;
        MainMenuChoice = MainMenuChoice.NOTCHOSEN;

        // Positionierung der Buttons
        _buttonSize.X = 200;
        _buttonSize.Y = 65;
        _gapBetweenButtons = 10;
        _positionOfFirstButton.X = _graphics.GraphicsDevice.Viewport.Width / 2;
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
        
        _buttonHitboxButtonTechDemo = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2 - 250,
            (int)_positionOfFirstButton.Y, (int)(_buttonSize.X), (int)(_buttonSize.Y));
        
        _techDemoButtonPosition = new Vector2(_buttonHitboxButtonTechDemo.X, _buttonHitboxButtonTechDemo.Y);
        _techDemoButton = new Button("Tech Demo", _buttonTextureButtonTechDemo, _techDemoButtonPosition,
            new Vector2(_buttonTextureButtonTechDemo.Width, _buttonTextureButtonTechDemo.Height) * 1f, () =>
            {
                Techdemo = !Techdemo;
            });
        
        _newGameButtonPosition = new Vector2(_buttonHitboxButtonNeuesSpiel.X, _buttonHitboxButtonNeuesSpiel.Y);
        _newGameButton = new Button("Neues Spiel", _buttonTextureButtonNeuesSpiel, _newGameButtonPosition,
            new Vector2(_buttonTextureButtonNeuesSpiel.Width, _buttonTextureButtonNeuesSpiel.Height) * 1f, () =>
            {
                MainMenuChoice =
                    MainMenuChoice
                        .NEWGAME; // Wenn im MainMenuChoice 'NEWGAME' ausgewählt ist, wird die Json-Datei resettet
                _activeScene.activeScene = Scenes.LEVEL;
            });
        _loadGameButtonPosition = new Vector2(_buttonHitboxButtonSpielLaden.X, _buttonHitboxButtonSpielLaden.Y);
        _loadGameButton = new Button("Spiel laden", _buttonTextureButtonSpielLaden, _loadGameButtonPosition,
            new Vector2(_buttonTextureButtonSpielLaden.Width, _buttonTextureButtonSpielLaden.Height) * 1f, () =>
            {
                MainMenuChoice =
                    MainMenuChoice
                        .LOADGAME; // Wenn im MainMenuChoice 'LOADGAME' ausgewählt ist, wird aus der Json-Datei geladen
                _activeScene.activeScene = Scenes.LEVEL;
            });
        _achievementsButtonPosition = new Vector2(_buttonHitboxButtonAchievements.X, _buttonHitboxButtonAchievements.Y);
        _achievementsButton = new Button("Achievements", _buttonTextureButtonAchievements, _achievementsButtonPosition,
            new Vector2(_buttonTextureButtonAchievements.Width, _buttonTextureButtonAchievements.Height) * 1f, () =>
            {
                _activeScene.activeScene = Scenes.ACHIEVEMENTS;
            });
        _statisticsButtonPosition = new Vector2(_buttonHitboxButtonStatistiken.X, _buttonHitboxButtonStatistiken.Y);
        _statisticsButton = new Button("Statistiken", _buttonTextureButtonStatistiken, _statisticsButtonPosition,
            new Vector2(_buttonTextureButtonStatistiken.Width, _buttonTextureButtonStatistiken.Height) * 1f, () =>
            {
                _activeScene.activeScene = Scenes.STATISTICS;
            });
        _optionsButtonPosition = new Vector2(_buttonHitboxButtonOptionen.X, _buttonHitboxButtonOptionen.Y);
        _optionsButton = new Button("Optionen", _buttonTextureButtonOptionen, _optionsButtonPosition,
            new Vector2(_buttonTextureButtonOptionen.Width, _buttonTextureButtonOptionen.Height) * 1f, () =>
            {
                _activeScene.activeScene = Scenes.OPTIONS;
            });
        _controlsButtonPosition = new Vector2(_buttonHitboxButtonControls.X, _buttonHitboxButtonControls.Y);
        _controlsButton = new Button("Controls", _buttonTextureButtonControls, _controlsButtonPosition,
            new Vector2(_buttonTextureButtonControls.Width, _buttonTextureButtonControls.Height) * 1f, () =>
            {
                _activeScene.activeScene = Scenes.CONTROLS;
            });
        _exitButtonPosition = new Vector2(_buttonHitboxButtonSpielBeenden.X, _buttonHitboxButtonSpielBeenden.Y);
        _exitButton = new Button("Exit", _buttonTextureButtonSpielBeenden, _exitButtonPosition,
            new Vector2(_buttonTextureButtonSpielBeenden.Width, _buttonTextureButtonSpielBeenden.Height) * 1f, () =>
            {
                _activeScene.activeScene = Scenes.EXIT;
            });
    }

    public void Update()
    {
        Input();
        
        // Hintergrundbild über gesamtes Fenster strecken
        _stretchBackgroundBy = 1.0f;
        if (_mainMenuBackgroundTexture.Width * _stretchBackgroundBy < _graphics.GraphicsDevice.Viewport.Width)
        {
            _stretchBackgroundBy = (float)_mainMenuBackgroundTexture.Width / _graphics.GraphicsDevice.Viewport.Width;
        }
        else if (_mainMenuBackgroundTexture.Width < _graphics.GraphicsDevice.Viewport.Width)
        {
            _stretchBackgroundBy = _graphics.GraphicsDevice.Viewport.Width / (float)_mainMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }
    }



    private void Input()
    {
        MouseState mouse = Mouse.GetState();
        Point mousePosition = mouse.Position;
        var keyboardState = Keyboard.GetState();
        _newGameButton.Update(mouse, _prevMouseState);
        _loadGameButton.Update(mouse, _prevMouseState);
        _achievementsButton.Update(mouse, _prevMouseState);
        _statisticsButton.Update(mouse, _prevMouseState);
        _optionsButton.Update(mouse, _prevMouseState);
        _controlsButton.Update(mouse, _prevMouseState);
        _exitButton.Update(mouse, _prevMouseState);
        _techDemoButton.Update(mouse, _prevMouseState);
        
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
            // Hintergrund
            _graphicsDevice.Clear(Color.Black);

        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle destinationRectangle =
            ScenesClass.CalculateScreenRectangle((int)_mainMenuBackgroundTexture.Width, (int)_mainMenuBackgroundTexture.Height, (int) _graphicsDevice.Viewport.Width, (int) _graphicsDevice.Viewport.Height);
            Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _mainMenuBackgroundTexture.Width, _mainMenuBackgroundTexture.Height);

        // Zeichne das Bild
            spriteBatch.Draw(_mainMenuBackgroundTexture, destinationRectangle, sourceRectangle, Color.WhiteSmoke);


            
            //spriteBatch.Draw(_mainMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
            
            _newGameButton.Draw(spriteBatch);
            _loadGameButton.Draw(spriteBatch);
            _achievementsButton.Draw(spriteBatch);
            _statisticsButton.Draw(spriteBatch);
            _optionsButton.Draw(spriteBatch);
            _controlsButton.Draw(spriteBatch);
            _exitButton.Draw(spriteBatch);
            _techDemoButton.Draw(spriteBatch);
            spriteBatch.DrawString(_font, $"TechDemo\n aktiviert: {Techdemo}", new Vector2(_buttonHitboxButtonTechDemo.X + 20, _buttonHitboxButtonTechDemo.Y + 15), Color.Black, 0f, Vector2.Zero,
                1.5f * _stretchBackgroundBy, SpriteEffects.None, 0f);
            /*spriteBatch.Draw(_buttonTextureButtonNeuesSpiel,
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
                0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);*/
        } 

    }