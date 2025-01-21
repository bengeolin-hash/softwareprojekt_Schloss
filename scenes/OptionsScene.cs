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
    private readonly GraphicsDevice _graphicsDevice;
    
    private Texture2D optionsBackground;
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
        _graphicsDevice = graphics.GraphicsDevice; // Zugriff auf GraphicsDevice

        _currentView = OptionsSceneTypes.Graphics;
        _graphicsScene = new GraphicOptionsScene(_graphics, content);
        _audioScene = new AudioOptionsScene(_graphics, content);
        
        _buttonTexture = content.Load<Texture2D>("audioBanner");
        _font = content.Load<SpriteFont>("font");


        // Hintergrundbild über gesamtes Fenster strecken
        optionsBackground = content.Load<Texture2D>("optionsBackground");
        if (optionsBackground.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)optionsBackground.Width / _graphics.PreferredBackBufferWidth;
        } else if (optionsBackground.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)optionsBackground.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        
        
        // Optionen Zurücksetzen
        graphicsTabButtonPosition = new Vector2(25, 20);
        
        graphicsTabButton = new Button("Grafik Tab", _buttonTexture,graphicsTabButtonPosition,
            new Vector2(_buttonTexture.Width + 20, _buttonTexture.Height) * 0.8f, () =>
            {
                _currentView = OptionsSceneTypes.Graphics;
            });
        
        audioTabButtonPosition = new Vector2(300, 20);

        audioTabButton = new Button("Audio Tab", _buttonTexture,audioTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f, () =>
            {
                _currentView = OptionsSceneTypes.Audio;
            });
        
        _resetOptionsButtonPosition = new Vector2(590, 20);

        _resetOptionsButton = new Button("Standard Optionen zurücksetzen", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f, () =>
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
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }

    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Hintergrund
        _graphicsDevice.Clear(Color.Black);
        
                
        // BACKGROUND
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle destinationRectangle =
            ScenesClass.CalculateScreenRectangle((int)optionsBackground.Width, (int)optionsBackground.Height, (int) _graphicsDevice.Viewport.Width, (int) _graphicsDevice.Viewport.Height);
        Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, optionsBackground.Width, optionsBackground.Height);
        // Zeichne das Bild
        spriteBatch.Draw(optionsBackground, destinationRectangle, sourceRectangle, Color.WhiteSmoke);
        //spriteBatch.Draw(optionsBackground, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        graphicsTabButton.Draw(spriteBatch);
        string graphics = "Grafik Einstellungen";
        Vector2 fontGraphics = _font.MeasureString(graphics) / 2;
        spriteBatch.DrawString(_font, graphics, new Vector2(130, 50), Color.Black, 0, fontGraphics, 1.1f, SpriteEffects.None, 0.5f);
        
        audioTabButton.Draw(spriteBatch);
        string audio = "Audio Einstellungen";
        Vector2 fontAudio = _font.MeasureString(audio) / 2;
        spriteBatch.DrawString(_font, audio, new Vector2(400, 50), Color.Black, 0, fontAudio, 1.1f, SpriteEffects.None, 0.5f);
        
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
        string optionen = "Optionen zurücksetzen";
        Vector2 fontOptionen = _font.MeasureString(optionen) / 2;
        spriteBatch.DrawString(_font, optionen, new Vector2(690, 50), Color.Black, 0, fontOptionen, 1.0f, SpriteEffects.None, 0.5f);
    }
}
