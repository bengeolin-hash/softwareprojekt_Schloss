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
    private Vector2 fontPositionGraphics;
    private Vector2 fontPositionAudio;
    private Vector2 fontPositionOptionsreseten;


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
        graphicsTabButtonPosition = new Vector2(25, 20);
        
        graphicsTabButton = new Button("Grafik Tab", _buttonTexture,graphicsTabButtonPosition,
            new Vector2(_buttonTexture.Width + 20, _buttonTexture.Height) * 0.23f, () =>
            {
                _currentView = OptionsSceneTypes.Graphics;
            });
        
        audioTabButtonPosition = new Vector2(300, 20);

        audioTabButton = new Button("Audio Tab", _buttonTexture,audioTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                _currentView = OptionsSceneTypes.Audio;
            });
        
        _resetOptionsButtonPosition = new Vector2(600, 20);

        _resetOptionsButton = new Button("Standard Optionen zurücksetzen", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.2f, () =>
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
        string graphics = "Grafik Einstellungen";
        Vector2 fontGraphics = _font.MeasureString(graphics) / 2;
        spriteBatch.DrawString(_font, graphics, new Vector2(130, 50), Color.Black, 0, fontGraphics, 1.2f, SpriteEffects.None, 0.5f);
        
        audioTabButton.Draw(spriteBatch);
        string audio = "Audio Einstellungen";
        Vector2 fontAudio = _font.MeasureString(audio) / 2;
        spriteBatch.DrawString(_font, audio, new Vector2(400, 50), Color.Black, 0, fontAudio, 1.2f, SpriteEffects.None, 0.5f);
        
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
        string optionen = "Optionen zuruecksetzen";
        Vector2 fontOptionen = _font.MeasureString(optionen) / 2;
        spriteBatch.DrawString(_font, optionen, new Vector2(690, 50), Color.Black, 0, fontOptionen, 1.0f, SpriteEffects.None, 0.5f);
    }
}
