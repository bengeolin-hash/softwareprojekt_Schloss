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


public class PauseScene
{
    // vars for the instances of the needed classes
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _PauseSceneBackgroundTexture;
    private readonly Texture2D _PauseSceneTexture;
    private float _stretchBackgroundBy;

    private readonly Button _newGameButton;
    private readonly Vector2 _newGameButtonPosition;
    private readonly Texture2D _newgameTexture;
    
    private readonly Button _MainmenuButton;
    private readonly Vector2 _MainmenuButtonPosition;
    private readonly Texture2D _MainmenuTexture;
    
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedData.json";

    public PauseSceneOptions SelectedPauseSceneOption; 
    
    public PauseScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _activeScene = activeScene;
        _font = content.Load<SpriteFont>("font");
        _PauseSceneTexture = content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        
        // Hintergrundbild über gesamtes Fenster strecken
        _PauseSceneBackgroundTexture = content.Load<Texture2D>("pauseMenu");
        if (_PauseSceneBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_PauseSceneBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_PauseSceneBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_PauseSceneBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }


        _newgameTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        _MainmenuTexture = content.Load<Texture2D>("Hauptmenu");
        
        // neues Spiel Button
        _newGameButtonPosition = new Vector2(100, 100);
        _newGameButton = new Button("MainMenuButton_NeuesSpiel", _newgameTexture, _newGameButtonPosition,
            new Vector2(_newgameTexture.Width, _newgameTexture.Height) * 1f, () =>
            {
                NewGame();
            });
        //Hauptmenü Button
        _MainmenuButtonPosition = new Vector2(500, 100);
        _MainmenuButton = new Button("Hauptmenu", _MainmenuTexture, _MainmenuButtonPosition,
            new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f, () =>
            {
                ReturnToMainMenu();
            });
        
       
        _prevMouseState = Mouse.GetState();
        SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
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
    }

    public void UpdateScene()
    {
        if (SelectedPauseSceneOption == PauseSceneOptions.NewGame)
        {
            MainMenuChoice = MainMenuChoice.NEWGAME;
            SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
        }

        if (SelectedPauseSceneOption == PauseSceneOptions.ReturnToMainMenu)
        {
            MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            SelectedPauseSceneOption = PauseSceneOptions.NothingSelected;
            _activeScene.activeScene = Scenes.MAINMENU;
        }
    }

    // New game is started by deleting json and changing current scene to LEVEL
    private void NewGame()
    {
        SelectedPauseSceneOption = PauseSceneOptions.NewGame;
    }

    // Ending the game via changing Scene to Hauptmenü
    private void ReturnToMainMenu()
    {
        SelectedPauseSceneOption = PauseSceneOptions.ReturnToMainMenu;
    }
    
    // Drawing background and buttons
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_PauseSceneBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1.2f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        spriteBatch.Draw(_PauseSceneTexture, new Vector2(300, 20), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        spriteBatch.Draw(_MainmenuTexture, new Vector2(500, 100), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
        
        _newGameButton.Draw(spriteBatch);
        _MainmenuButton.Draw(spriteBatch);
        string gameover = "GAME PAUSED";
        // Find the center of the string
        Vector2 fontOrigin = _font.MeasureString(gameover) / 2;
        // Draw the string
        spriteBatch.DrawString(_font, gameover, new Vector2(410, 55), Color.Black, 0, fontOrigin, 1.5f, SpriteEffects.None, 0.5f);
        
        /*_newGameButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Neues Spiel", _newGameButtonPosition, Color.Black);
        
        _MainmenuButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Zurück zum Hauptmenu", _MainmenuButtonPosition, Color.Black);
        */
        
    }
    
    
}