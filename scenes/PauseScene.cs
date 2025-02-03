using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

// importiert um 'List'-Klasse nutzen zu können
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;

// Creates a "Game Over" Menu that pops up when player lifepoints < 0.
// Shows two Buttons: New Game and End Game 

namespace Schloss;


public class PauseScene
{
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;

    // vars for the instances of the needed classes
    public MainMenuChoice MainMenuChoice;
    
    // Positionierung und Größe der Buttons
    private Vector2 _buttonSize;
    private Vector2 _positionOfFirstButton;
    private int _gapBetweenButtons;
    
    // Hitboxes der Buttons für den Mausklick
    private Rectangle _buttonHitboxContinue;
    private Rectangle _buttonHitboxMainMenu;
    private Rectangle _buttonHitboxOptionMenu;
    private Rectangle _buttonHitboxExplanation;
    private Rectangle _buttonHitboxSaveGame;

     
    
    private Texture2D _PauseSceneBackgroundTexture;
    private readonly Texture2D _PauseSceneTexture;
    private float _stretchBackgroundBy;

    private Button _continueButton;
    private Vector2 _continueButtonPosition;
    private readonly Texture2D _continueTexture;
    
    private Button _mainMenuButton;
    private Vector2 _mainMenuButtonPosition;
    private readonly Texture2D _MainmenuTexture;
    
        
    private Button _explanationButton;
    private Vector2 _explanationButtonPosition;
    private readonly Texture2D _explanationTexture;
    
        
    private Button _optionMenuButton;
    private Vector2 _optionMenuPosition;
    private readonly Texture2D _optionMenuTexture;
    
    private Button _saveGameButton;
    private Vector2 _saveGamePosition;
    private readonly Texture2D _saveGameTexture;
    
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedData.json";

    public PauseSceneOptions SelectedPauseSceneOption;

    public PauseScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;
        
        _font = content.Load<SpriteFont>("JerseyRegularFont");
        _PauseSceneTexture = content.Load<Texture2D>("TimerBackgroundNeuErstellt");

        // Hintergrundbild über gesamtes Fenster strecken
        _PauseSceneBackgroundTexture = content.Load<Texture2D>("pauseMenu");


        _continueTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _MainmenuTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _explanationTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _optionMenuTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _saveGameTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");

        UpdateButtons();
        
        _prevMouseState = Mouse.GetState();
        SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _continueButton.Update(mouseState, _prevMouseState);
        _mainMenuButton.Update(mouseState, _prevMouseState);
        _explanationButton.Update(mouseState, _prevMouseState);
        _optionMenuButton.Update(mouseState, _prevMouseState);
        _saveGameButton.Update(mouseState, _prevMouseState);

        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            UpdateScene();
            _prevMouseState = mouseState;
        }
        // make szene's screen fit the current screen
        if (_currentScreen != ScreenManager.currentScreen)
        {
            UpdateButtons();
        }
    }
   

    public void UpdateScene()
    {
   

        if (SelectedPauseSceneOption == PauseSceneOptions.Continue)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
        }
        if (SelectedPauseSceneOption == PauseSceneOptions.ReturnToMainMenu)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
            Globals.LastActiveScene = Scenes.PAUSE;
        }
        if (SelectedPauseSceneOption == PauseSceneOptions.Explanation)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.EXPLANATION;
            Globals.LastActiveScene = Scenes.PAUSE;
            Console.WriteLine("opened Explanation");

        }
        if (SelectedPauseSceneOption == PauseSceneOptions.OptionMenu)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.OPTIONS;
            Globals.LastActiveScene = Scenes.PAUSE;
        }

        if (SelectedPauseSceneOption == PauseSceneOptions.SaveGame)
        {
            Globals.LastActiveScene = Scenes.PAUSE;
            Globals.SaveInGameData();
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
        }

        SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
        
        //screen anpassen, falls dieser v´mit der maus gezogen wurde
        if (ScreenManager.currentScreen != ScreenManager.prevScreen)
        {
            UpdateButtons();
        }

    }


    
    
    // Drawing background and buttons
    public void Draw(SpriteBatch spriteBatch)
    
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);
        // BACKGROUND
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
       Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _PauseSceneBackgroundTexture.Width, _PauseSceneBackgroundTexture.Height);
        // Zeichne das Bild
        spriteBatch.Draw(_PauseSceneBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.WhiteSmoke);
        
        // BUTTONS
        _continueButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
        _explanationButton.Draw(spriteBatch);
        _optionMenuButton.Draw(spriteBatch);
        _saveGameButton.Draw(spriteBatch);
        
    }

   public void UpdateButtons()
{
    Console.WriteLine("Positioning buttons");
    _currentScreen = ScreenManager.currentScreen;
    
    // Positionierung der Buttons
    float scale = ScreenManager.scaleFactor;
    _buttonSize = ScreenManager.buttonSize;
    
    _buttonHitboxContinue = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos4.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxMainMenu = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos5.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxExplanation = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos6.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxOptionMenu = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos7.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxSaveGame = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos8.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    
    _continueButtonPosition = new Vector2(_buttonHitboxContinue.X, _buttonHitboxContinue.Y);
    _continueButton = new Button("Fortsetzen", _continueTexture, _continueButtonPosition,
        new Vector2(_continueTexture.Width, _continueTexture.Height) * 1f * scale,
        () => { SelectedPauseSceneOption = PauseSceneOptions.Continue; });
    
    _mainMenuButtonPosition = new Vector2(_buttonHitboxMainMenu.X, _buttonHitboxMainMenu.Y);
    _mainMenuButton = new Button("Hauptmenü", _MainmenuTexture, _mainMenuButtonPosition,
        new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f * scale, () =>
        {
            SelectedPauseSceneOption = PauseSceneOptions.ReturnToMainMenu;
        });
    
    _explanationButtonPosition = new Vector2(_buttonHitboxExplanation.X, _buttonHitboxExplanation.Y);
    _explanationButton = new Button("Erklärung", _explanationTexture, _explanationButtonPosition,
        new Vector2(_explanationTexture.Width, _explanationTexture.Height) * 1f * scale, () =>
        {
            SelectedPauseSceneOption = PauseSceneOptions.Explanation;
        });
    
    _optionMenuPosition = new Vector2(_buttonHitboxOptionMenu.X, _buttonHitboxOptionMenu.Y);
    _optionMenuButton = new Button("Optionen", _optionMenuTexture, _optionMenuPosition,
        new Vector2(_optionMenuTexture.Width, _optionMenuTexture.Height) * 1f * scale, () =>
        {
            SelectedPauseSceneOption = PauseSceneOptions.OptionMenu;
        });
    
    _saveGamePosition = new Vector2(_buttonHitboxSaveGame.X, _buttonHitboxSaveGame.Y);
    _saveGameButton = new Button("Spiel Speichern", _saveGameTexture, _saveGamePosition,
        new Vector2(_saveGameTexture.Width, _saveGameTexture.Height) * 1f * scale,
        () => { SelectedPauseSceneOption = PauseSceneOptions.SaveGame; });
    
    ScreenManager.ScreenWasAdjusted();
}



    
}