using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

// importiert um 'List'-Klasse nutzen zu können
using Microsoft.Xna.Framework.Content;
using Schloss;
using Vector2 = Microsoft.Xna.Framework.Vector2;

// Creates a "Game Over" Menu that pops up when player lifepoints < 0.
// Shows two Buttons: New Game and End Game 

namespace Schloss;


public class GameOverScene
{
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;

    // vars for the instances of the needed classes
    public MainMenuChoice MainMenuChoice;
    
    private Texture2D _GameOverBackgroundTexture;
    private readonly Texture2D _GameoverTexture;
    private float _stretchBackgroundBy;

    private Button _newGameButton;
    private Vector2 _newGameButtonPosition;
    private  Texture2D _newgameTexture;
    
    private Button _MainmenuButton;
    private Vector2 _MainmenuButtonPosition;
    private readonly Texture2D _MainmenuTexture;
    
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    private bool _win;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedData.json";

    public GameOverOptions SelectedGameOverOption;

    public GameOverScene(bool win = false)
    {
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
        _GameoverTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        _win = win;

        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;

        // Hintergrundbild über gesamtes Fenster strecken
        if (_win) _GameOverBackgroundTexture = Globals.Content.Load<Texture2D>("GameWonBackground");
        else _GameOverBackgroundTexture = Globals.Content.Load<Texture2D>("GameOverMenu_Background");
        if (_GameOverBackgroundTexture.Width > Globals.Graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_GameOverBackgroundTexture.Width / Globals.Graphics.PreferredBackBufferWidth;
        } else if (_GameOverBackgroundTexture.Width < Globals.Graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = Globals.Graphics.PreferredBackBufferWidth / (float)_GameOverBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        _newgameTexture = Globals.Content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _MainmenuTexture = Globals.Content.Load<Texture2D>("Hauptmenu");
        UpdateButtons();
        
       
        _prevMouseState = Mouse.GetState();
        SelectedGameOverOption = GameOverOptions.NothingSelected;
    }

    private void UpdateButtons()
    {
        _currentScreen = ScreenManager.currentScreen;
        // neues Spiel Button
        _newGameButtonPosition = new Vector2(ScreenManager.Pos2.X, ScreenManager.Pos4.Y);
        _newGameButton = new Button("Neues Spiel", _newgameTexture, _newGameButtonPosition,
            new Vector2(_newgameTexture.Width, _newgameTexture.Height) * 1f, () =>
            {
                NewGame();
            });
        //Hauptmenü Button
        _MainmenuButtonPosition = new Vector2(ScreenManager.Pos2.X, ScreenManager.Pos5.Y);
        _MainmenuButton = new Button("Hauptmenü", _MainmenuTexture, _MainmenuButtonPosition,
            new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f, () =>
            {
                ReturnToMainMenu();
            });
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _newGameButton.Update(mouseState, _prevMouseState);
        _MainmenuButton.Update(mouseState, _prevMouseState);
        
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
        if (SelectedGameOverOption == GameOverOptions.NewGame)
        {
            Globals.ResetInGameData();
            Globals.LoadInGameData();
            Globals.LevelScene = new LevelScene(4); // Neuen Hauptraum erschaffen, nach Game Over.
            Globals.InGameScene = Globals.LevelScene;
            Globals.RoomScene = new RoomScene();
            Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
            SelectedGameOverOption = GameOverOptions.NothingSelected;

        }

        if (SelectedGameOverOption == GameOverOptions.ReturnToMainMenu)
        {

            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            SelectedGameOverOption = GameOverOptions.NothingSelected;
            Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
        }
        
    }

    // New game is started by deleting json and changing current scene to LEVEL
    private void NewGame()
    {
        Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
        Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NEWGAME;
    }

    // Ending the game via changing Scene to Hauptmenü
    private void ReturnToMainMenu()
    {
        Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
        Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
    }
    
    // Drawing background and buttons
    public void Draw(SpriteBatch spriteBatch)
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);
                        
        // BACKGROUND
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _GameOverBackgroundTexture.Width, _GameOverBackgroundTexture.Height);
        // Zeichne das Bild
        spriteBatch.Draw(_GameOverBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.WhiteSmoke);

        // BUTTONS
        _newGameButton.Draw(spriteBatch);
        _MainmenuButton.Draw(spriteBatch);
        
        // TILE
       // spriteBatch.Draw(_GameoverTexture, new Vector2(300, 20), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        // spriteBatch.Draw(_MainmenuTexture, new Vector2(500, 100), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        //string title = "GAME OVER";
        // Find the center of the string
        //Vector2 fontOrigin = _font.MeasureString(title) / 2;
        // Draw the string
       // spriteBatch.DrawString(_font, title, new Vector2(410, 55), Color.Black, 0, fontOrigin, 1.5f, SpriteEffects.None, 0.5f);

    }
    
    
}
