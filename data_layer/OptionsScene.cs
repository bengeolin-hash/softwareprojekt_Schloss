using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Schloss.data_layer;
using Schloss.visual_logic_layer;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class OptionsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _OptionsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    private MouseState _prevMouseState;
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;
    
    private OptionsSceneTypes _currentView; 
    private GraphicOptionsScene _graphicsScene;
    private AudioOptionsScene _audioScene;
    
    public bool IsAllSoundMuted { get; set; }
    public bool IsMusicMuted { get; set; }
    
        
    private readonly Button _resetOptionsButton;
    private readonly Vector2 _resetOptionsButtonPosition;
    private SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";

    private Button graphicsTabButton;
    private Button audioTabButton;
    private readonly Vector2 audioTabButtonPosition;
    private readonly Vector2 graphicsTabButtonPosition;


    public OptionsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;

        _currentView = OptionsSceneTypes.Graphics;
        _graphicsScene = new GraphicOptionsScene(_graphics, content);
        _audioScene = new AudioOptionsScene(_graphics, content);
        
        _buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");
        _font = content.Load<SpriteFont>("font");


        // Hintergrundbild über gesamtes Fenster strecken
        _OptionsMenuBackgroundTexture = content.Load<Texture2D>("OptionsMenu_Background");
        if (_OptionsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_OptionsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_OptionsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_OptionsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        
        
        // Optionen Zurücksetzen
        graphicsTabButtonPosition = new Vector2(0, 20);
        
        graphicsTabButton = new Button("Grafik Tab", _buttonTexture,graphicsTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                _currentView = OptionsSceneTypes.Graphics;
            });
        
        audioTabButtonPosition = new Vector2(300, 20);

        audioTabButton = new Button("Audio Tab", _buttonTexture,audioTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                _currentView = OptionsSceneTypes.Audio;
            });
        
        _resetOptionsButtonPosition = new Vector2(0, _graphics.PreferredBackBufferHeight - _buttonTexture.Height * 0.1f);

        _resetOptionsButton = new Button("Standard Optionen zurücksetzen", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.1f, () =>
            {
                ResetOptions();
            });

        _prevMouseState = Mouse.GetState();

        if (_optionsData != null)
        {
            IsAllSoundMuted = _optionsData.Muted;
            IsMusicMuted = _optionsData.MusicMuted;
        }
        else
        {
            _optionsData = new SavedOptionsData();
        }
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        graphicsTabButton.Update(mouseState, _prevMouseState);
        audioTabButton.Update(mouseState, _prevMouseState);
        
        switch (_currentView)
        {
            case OptionsSceneTypes.Graphics:
                _graphicsScene.Update(mouseState, _prevMouseState);
                break;
            case OptionsSceneTypes.Audio:
                _audioScene.Update(mouseState, _prevMouseState);
                IsMusicMuted = _audioScene.IsMusicMuted;
                IsAllSoundMuted = _audioScene.IsAllSoundMuted;
                break;
        }
        
        _resetOptionsButton.Update(mouseState, _prevMouseState);

        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }
    }

    private void ResetOptions()
    {
        _optionsData = new SavedOptionsData();
        Console.WriteLine("Optionen resseted");
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }

    
    public void Draw(SpriteBatch spriteBatch)
    {
        graphicsTabButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, "Grafik", graphicsTabButtonPosition, Color.White);
        
        audioTabButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, "Audio", audioTabButtonPosition, Color.White);

        
        switch (_currentView)
        {
            case OptionsSceneTypes.Graphics:
                _graphicsScene.Draw(spriteBatch);
                break;
            case OptionsSceneTypes.Audio:
                _audioScene.Draw(spriteBatch);
                break;
        }
        
        _resetOptionsButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, "Optionen zuruecksetzen", _resetOptionsButtonPosition, Color.White);
    }
}
