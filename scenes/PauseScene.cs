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
    private Rectangle _continueButtonHittbox;
    private Rectangle _MainmenuButtonHittbox;
    private Rectangle _explanationButtonHittbox;
    private Rectangle _optionMenuButtonHittbox;
    private Rectangle _saveGameButtonHittbox;

     
    
    private Texture2D _PauseSceneBackgroundTexture;
    private readonly Texture2D _PauseSceneTexture;
    private float _stretchBackgroundBy;

    private Button _continueButton;
    private Vector2 _continueButtonPosition;
    private readonly Texture2D _continueTexture;
    
    private Button _MainmenuButton;
    private Vector2 _MainmenuButtonPosition;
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
        
        _font = content.Load<SpriteFont>("font");
        _PauseSceneTexture = content.Load<Texture2D>("TimerBackgroundNeuErstellt");

        // Hintergrundbild über gesamtes Fenster strecken
        _PauseSceneBackgroundTexture = content.Load<Texture2D>("pauseMenu");
        if (_PauseSceneBackgroundTexture.Width > Globals.Graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_PauseSceneBackgroundTexture.Width / Globals.Graphics.PreferredBackBufferWidth;
        }
        else if (_PauseSceneBackgroundTexture.Width < Globals.Graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = Globals.Graphics.PreferredBackBufferWidth / (float)_PauseSceneBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }


        _continueTexture = content.Load<Texture2D>("ContinueButton");
        _MainmenuTexture = content.Load<Texture2D>("HauptmenüButton");
        _explanationTexture = content.Load<Texture2D>("AnleitungButton");
        _optionMenuTexture = content.Load<Texture2D>("OptionenButton");
        _saveGameTexture = content.Load<Texture2D>("SaveGameButton");

        UpdateButtons();
        
        _prevMouseState = Mouse.GetState();
        SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _continueButton.Update(mouseState, _prevMouseState);
        _MainmenuButton.Update(mouseState, _prevMouseState);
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
        }
        if (SelectedPauseSceneOption == PauseSceneOptions.Explanation)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.EXPLANATION;
            Console.WriteLine("opened Explanation");

        }
        if (SelectedPauseSceneOption == PauseSceneOptions.OptionMenu)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.OPTIONS;
        }

        if (SelectedPauseSceneOption == PauseSceneOptions.SaveGame)
        {
            //TODO: Save the game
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
        _MainmenuButton.Draw(spriteBatch);
        _explanationButton.Draw(spriteBatch);
        _optionMenuButton.Draw(spriteBatch);
        _saveGameButton.Draw(spriteBatch);

        // TITLE   
        //spriteBatch.Draw(_PauseSceneTexture, new Vector2(300, 20), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        //spriteBatch.Draw(_MainmenuTexture, new Vector2(500, 100), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        //string title = "GAME PAUSED";
        // Find the center of the string
        //Vector2 fontOrigin = _font.MeasureString(title) / 2;
        // Draw the string
        //spriteBatch.DrawString(_font, title, new Vector2(410, 55), Color.Black, 0, fontOrigin, 1.5f, SpriteEffects.None, 0.5f);
    }

    private void UpdateButtons()
    {
        Console.WriteLine("Positioning buttons");
        // Positionierung der Buttons
        _buttonSize.X = ScreenManager.buttonSize.X;
        _buttonSize.Y = ScreenManager.buttonSize.Y;
        _gapBetweenButtons = (int)(ScreenManager.gapBetweenButtons*2);
        _positionOfFirstButton.X = ScreenManager.currentScreen.X + ScreenManager.currentScreen.Width / 2;
        _positionOfFirstButton.Y = ScreenManager.currentScreen.Y + _gapBetweenButtons;
        float scale = ScreenManager.scaleFactor;

        _continueButtonHittbox = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y, (int)(_buttonSize.X*scale), (int)(_buttonSize.Y*scale));
        _MainmenuButtonHittbox = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 1 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X*scale),
            (int)(_buttonSize.Y*scale));
        _explanationButtonHittbox = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 2 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X*scale),
            (int)(_buttonSize.Y*scale));
        _optionMenuButtonHittbox = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 3 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X*scale),
            (int)(_buttonSize.Y*scale));
        _saveGameButtonHittbox = new Rectangle((int)_positionOfFirstButton.X - (int)_buttonSize.X / 2,
            (int)_positionOfFirstButton.Y + 4 * (_gapBetweenButtons + (int)_buttonSize.Y), (int)(_buttonSize.X*scale),
            (int)(_buttonSize.Y*scale));
// continue Button
        _continueButtonPosition = new Vector2(_continueButtonHittbox.X, _continueButtonHittbox.Y);
        _continueButton = new Button("Fortsetzen", _continueTexture, _continueButtonPosition,
            new Vector2(_continueTexture.Width, _continueTexture.Height) * 1f,
            () => { SelectedPauseSceneOption = PauseSceneOptions.Continue; });
    

    //Hauptmenü Button
        _MainmenuButtonPosition = new Vector2(_MainmenuButtonHittbox.X, _MainmenuButtonHittbox.Y);
        _MainmenuButton = new Button("Hauptmenu",_MainmenuTexture, _MainmenuButtonPosition,
            new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f, () =>
            {
                SelectedPauseSceneOption = PauseSceneOptions.ReturnToMainMenu;
            });
        
        //explanation Button
        _explanationButtonPosition = new Vector2(_explanationButtonHittbox.X, _explanationButtonHittbox.Y);
        _explanationButton = new Button("Erklärung", _explanationTexture, _explanationButtonPosition,
            new Vector2(_explanationTexture.Width, _explanationTexture.Height) * 1f, () =>
            {
                SelectedPauseSceneOption = PauseSceneOptions.Explanation;
            });
        
        //Otion menu Button
        _optionMenuPosition = new Vector2(_optionMenuButtonHittbox.X, _optionMenuButtonHittbox.Y);
        _optionMenuButton = new Button("Optionen", _optionMenuTexture, _optionMenuPosition,
            new Vector2(_optionMenuTexture.Width, _optionMenuTexture.Height) * 1f, () =>
            {
                SelectedPauseSceneOption = PauseSceneOptions.OptionMenu;
            });
        
        // Save game Button
        _saveGamePosition = new Vector2(_saveGameButtonHittbox.X, _saveGameButtonHittbox.Y);
        _saveGameButton = new Button("Spiel Speichern", _saveGameTexture, _saveGamePosition,
            new Vector2(_saveGameTexture.Width, _saveGameTexture.Height) * 1f,
            () => { SelectedPauseSceneOption = PauseSceneOptions.SaveGame; });
       
        ScreenManager.ScreenWasAdjusted();
       
    }


    
}