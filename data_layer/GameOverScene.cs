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
using Schloss.visual_logic_layer;
using Rectangle = System.Drawing.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

// Creates a "Game Over" Menu that pops up when player lifepoints < 0.
// Shows two Buttons: New Game and End Game 

namespace Schloss.data_layer;


public class GameOverScene
{
    // vars for the instances of the needed classes
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _GameOverBackgroundTexture;
    private float _stretchBackgroundBy;

    private readonly Button _newGameButton;
    private readonly Vector2 _newGameButtonPosition;
    
    private readonly Button _endGameButton;
    private readonly Vector2 _endGameButtonPosition;
    
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedData.json";
    
    
    public GameOverScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _activeScene = activeScene;
        _font = content.Load<SpriteFont>("font");
        
        // Hintergrundbild über gesamtes Fenster strecken
        _GameOverBackgroundTexture = content.Load<Texture2D>("GameOverMenu_Background");
        if (_GameOverBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_GameOverBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_GameOverBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_GameOverBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }


        _buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");
       

        
        // neues Spiel Button
        _newGameButtonPosition = new Vector2(100, 100);
        _newGameButton = new Button("MainMenuButton_NeuesSpiel", _buttonTexture, _newGameButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                NewGame();
            });
        // Spiel Beenden Button
        _endGameButtonPosition = new Vector2(100, 200);
        _endGameButton = new Button("MainMenuButton_SpielBeenden", _buttonTexture, _endGameButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                EndGame();
            });
        
       
        _prevMouseState = Mouse.GetState();
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _newGameButton.Update(mouseState, _prevMouseState);
        _endGameButton.Update(mouseState, _prevMouseState);
        
        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }
    }

    // New game is started by deleting json and changing current scene to LEVEL
    private void NewGame()
    {
        MainMenuChoice = MainMenuChoice.NEWGAME; // Wenn im MainMenuChoice 'NEWGAME' ausgewählt ist, wird die Json-Datei resettet
        
        _activeScene.activeScene = Scenes.LEVEL;
        Console.WriteLine($"Button 'Neues Spiel' pressed: {MainMenuChoice.ToString()}");;
    }

    // Ending the game via changing Scene to EXIT
    private void EndGame()
    {
        _activeScene.activeScene = Scenes.EXIT; // Diese Scene führt dazu, dass das Spiel gecshlossen wird

    }
    
    // Drawing background and buttons
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_GameOverBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        _newGameButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"neues Spiel", _newGameButtonPosition, Color.White);
        
        _endGameButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Spiel beenden", _endGameButtonPosition, Color.White);
        
        
    }
    
    
}
