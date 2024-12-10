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

namespace Schloss;


public class OptionsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _OptionsMenuBackgroundTexture;
    private float _stretchBackgroundBy;
    
    private readonly Button _fullscreenButton;
    private readonly Vector2 _fullscreenButtonPosition;
    
    private readonly Button _muteSoundButton;
    private readonly Vector2 _muteSoundButtonPosition;
    
    private readonly Button _muteMusicButton;
    private readonly Vector2 _muteMusicButtonPosition;
    
    private readonly Button _resetOptionsButton;
    private readonly Vector2 _resetOptionsButtonPosition;
    
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";
    
    public bool IsAllSoundMuted;
    public bool IsMusicMuted;
    
    public OptionsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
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


        _buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");
        
        // Vollbildschirm aktivieren
        _fullscreenButtonPosition = new Vector2(100, 100);
        _fullscreenButton = new Button("Vollbidschirm", _buttonTexture, _fullscreenButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                ChangeFullscreenState();
            });
        
        // Spiel Stummschalten
        _muteSoundButtonPosition = new Vector2(100, 200);
        _muteSoundButton = new Button("Alle Sounds stumm schalten", _buttonTexture, _muteSoundButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                MuteSound();
            });
        
        // Nur Musik stummschalten
        _muteMusicButtonPosition = new Vector2(100, 300); 
        _muteMusicButton = new Button("Musik stumm schalten", _buttonTexture, _muteMusicButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                MuteMusic();
            });

        // Optionen Zurücksetzen
        _resetOptionsButtonPosition = new Vector2(100, 400);
        
        _resetOptionsButton = new Button("Standard Optionen\n zurücksetzen", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.23f, () =>
            {
                ResetOptions();
            });

        _prevMouseState = Mouse.GetState();
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _fullscreenButton.Update(mouseState, _prevMouseState);
        _muteSoundButton.Update(mouseState, _prevMouseState);
        _muteMusicButton.Update(mouseState, _prevMouseState);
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

    private void MuteMusic()
    {
        if (IsMusicMuted && IsAllSoundMuted) IsAllSoundMuted = true;
        
        IsMusicMuted = !IsMusicMuted;
        _optionsData ??= new SavedOptionsData();
        
        _optionsData.MusicMuted = IsMusicMuted;
        
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_OptionsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        _fullscreenButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Vollbildschirm: {_graphics.IsFullScreen}", _fullscreenButtonPosition, Color.White);
        
        _muteSoundButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Sounds\nstummschalten: {IsAllSoundMuted}", _muteSoundButtonPosition, Color.White);
        
        _muteMusicButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Musik\nstummschalten: {IsMusicMuted}", _muteMusicButtonPosition, Color.White);
        
        _resetOptionsButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, "Optionen zuruecksetzen", _resetOptionsButtonPosition, Color.White);

    }
    
    private void ChangeFullscreenState()
    {
        _optionsData ??= new SavedOptionsData();

        _optionsData.FullScreen = _graphics.IsFullScreen switch
        {
            true => false,
            false => true
        };
        
        _graphics.IsFullScreen = _optionsData.FullScreen;
        _graphics.ApplyChanges();
            
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }

    private void MuteSound()
    {
        _optionsData ??= new SavedOptionsData();
        
        _optionsData.Muted = IsAllSoundMuted switch
        {
            true => false,
            false => true
        };
        
        IsAllSoundMuted = _optionsData.Muted;
        if (IsAllSoundMuted) IsMusicMuted = true;
        
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }
}
