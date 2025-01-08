using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Schloss;
using Vector2 = System.Numerics.Vector2;
using Schloss.system;
using Schloss.data;



namespace Schloss;

public class AudioOptionsScene
{
    private readonly Button _muteSoundButton;
    private readonly Vector2 _muteSoundButtonPosition;
    
    private readonly Button _muteMusicButton;
    private readonly Vector2 _muteMusicButtonPosition;
    
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";
    
    public bool IsAllSoundMuted = false;
    public bool IsMusicMuted = false;
    
    private SliderView _volumeSlider;
    private SliderView _musicSlider;
    
    ContentManager _content;

    
    
    public AudioOptionsScene(GraphicsDeviceManager _graphics, ContentManager content)
    {
        _buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");
        _font = content.Load<SpriteFont>("font");

        LoadOptions();
        
        _content = content;
        
        // Spiel Stummschalten
        _muteSoundButtonPosition = new Vector2(100, 200);
        _muteSoundButton = new Button("Alle Sounds stumm schalten", _buttonTexture, _muteSoundButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.2f, () =>
            {
                MuteSound();
            });
        
        // Nur Musik stummschalten
        _muteMusicButtonPosition = new Vector2(100, 300); 
        _muteMusicButton = new Button("Musik stumm schalten", _buttonTexture, _muteMusicButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.2f, () =>
            {
                MuteMusic();
            });
        
        
        
        //
        Vector2 position = new Vector2(350, 200);
        _volumeSlider = new SliderView(content, _graphics, position, _optionsData.InGamevolume);
        
        position = new Vector2(350, 300);
        
        // 
        _musicSlider = new SliderView(content, _graphics, position, _optionsData.MusicVolume);

        
        SoundEffect.MasterVolume = _optionsData.InGamevolume / 100;
        MediaPlayer.Volume = _optionsData.MusicVolume / 100;
    }
    
    public void Update(MouseState mouseState, MouseState _prevMouseState)
    {
        _muteSoundButton.Update(mouseState, _prevMouseState);
        _muteMusicButton.Update(mouseState, _prevMouseState);
        
        _volumeSlider.Update(mouseState);
        _musicSlider.Update(mouseState);

        if (_volumeSlider.IsDragging)
        {
            _optionsData.InGamevolume = (int)_volumeSlider.SliderValue;
            var serializedData = JsonSerializer.Serialize(_optionsData);
            File.WriteAllText(Path, serializedData); 
        }
        if (_musicSlider.IsDragging)
        {
            _optionsData.MusicVolume = (int)_musicSlider.SliderValue;
            var serializedData = JsonSerializer.Serialize(_optionsData);
            File.WriteAllText(Path, serializedData); 
        }
        
        SoundEffect.MasterVolume = _volumeSlider.SliderValue / 100;
        MediaPlayer.Volume = _musicSlider.SliderValue / 100;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _muteSoundButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Sounds\nstummschalten: {IsAllSoundMuted}", new Vector2(110, 210), Color.Black);
        
        _muteMusicButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Musik\nstummschalten: {IsMusicMuted}", new Vector2(110, 310), Color.Black);
        
        
        _volumeSlider.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"In Game Audio Lautstärke: {_volumeSlider.SliderValue}", new Vector2(350, 180), Color.Black);

        
        _musicSlider.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Musik Audio Lautstärke: {_musicSlider.SliderValue}", new Vector2(350, 280), Color.Black);

    }

    private void LoadOptions()
    {
        
        // Load Fullscreen option
        if (File.Exists(Path))
        {
            var fileContents = File.ReadAllText(Path);
            _optionsData = JsonSerializer.Deserialize<SavedOptionsData>(fileContents);
        }
        else
        {
            _optionsData = new SavedOptionsData();
        }
    }
    
    private void MuteMusic()
    {
        _optionsData ??= new SavedOptionsData();

        IsMusicMuted = !IsMusicMuted;
        
        if (!IsMusicMuted)
            MediaPlayer.Play(_content.Load<Song>("backgroundMusic"));
        else
        {
            MediaPlayer.Pause();
        }
        
        _optionsData.MusicMuted = IsMusicMuted;
        
        
        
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