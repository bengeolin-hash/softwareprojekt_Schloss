using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class AudioOptionsScene
{
    private readonly Button _muteSoundButton;
    private readonly Vector2 _muteSoundButtonPosition;
    
    private readonly Button _muteMusicButton;
    private readonly Vector2 _muteMusicButtonPosition;
    
    private readonly Texture2D _audioTexture;
    private readonly SpriteFont _font;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";
    
    public bool IsAllSoundMuted;
    public bool IsMusicMuted;
    
    private readonly SliderView _volumeSlider;
    private readonly SliderView _musicSlider;
    
    private readonly ContentManager _content;
    private GraphicsDeviceManager _graphics;
    private readonly GraphicsDevice _graphicsDevice;
    
    public AudioOptionsScene(GraphicsDeviceManager graphics, ContentManager content)
    {
        _font = content.Load<SpriteFont>("font");
        _audioTexture = content.Load<Texture2D>("audioBanner");

        LoadOptions();
        
        _content = content;
        _graphics = graphics;
        _graphicsDevice = graphics.GraphicsDevice; // Zugriff auf GraphicsDevice

        
        // Spiel Stummschalten
        _muteSoundButtonPosition = new Vector2(70, 185);
        _muteSoundButton = new Button("Alle Sounds stumm schalten", _audioTexture, _muteSoundButtonPosition,
            new Vector2(_audioTexture.Width, _audioTexture.Height) * 1f, () =>
            {
                MuteSound();
            });
        
        // Nur Musik stummschalten
        _muteMusicButtonPosition = new Vector2(70, 285); 
        _muteMusicButton = new Button("Musik stumm schalten", _audioTexture, _muteMusicButtonPosition,
            new Vector2(_audioTexture.Width, _audioTexture.Height) * 1f, () =>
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
        
        IsMusicMuted = _optionsData.MusicMuted;
        IsAllSoundMuted = _optionsData.Muted;
        _musicSlider.SliderValue = _optionsData.MusicVolume;
        _volumeSlider.SliderValue = _optionsData.InGamevolume;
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
        _graphicsDevice.Clear(Color.Black);

        _muteSoundButton.Draw(spriteBatch);
        //spriteBatch.Draw(_audioTexture, new Vector2(70, 185), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"Sounds\nstummschalten: {IsAllSoundMuted}", new Vector2(110, 210), Color.Black);
        
        
        _muteMusicButton.Draw(spriteBatch);
        //spriteBatch.Draw(_audioTexture, new Vector2(70, 285), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"Musik\nstummschalten: {IsMusicMuted}", new Vector2(110, 310), Color.Black);
        
        
        spriteBatch.Draw(_audioTexture, new Vector2(330, 160), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"In Game Audio Lautstärke: {_volumeSlider.SliderValue}", new Vector2(350, 180), Color.Black);
        _volumeSlider.Draw(spriteBatch);
        
        
        spriteBatch.Draw(_audioTexture, new Vector2(330, 260), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"Musik Audio Lautstärke: {_musicSlider.SliderValue}", new Vector2(350, 280), Color.Black);
        _musicSlider.Draw(spriteBatch);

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