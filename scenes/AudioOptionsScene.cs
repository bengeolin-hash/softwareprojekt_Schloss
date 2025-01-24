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
    private readonly Button _muteMusicButton;
    private readonly Vector2 _muteMusicButtonPosition;
    
    private readonly Texture2D _audioTexture;
    private readonly SpriteFont _font;
    
    private readonly SliderView _volumeSlider;
    private readonly SliderView _musicSlider;
    
    public AudioOptionsScene()
    {
        _font = Globals.Content.Load<SpriteFont>("font");
        _audioTexture = Globals.Content.Load<Texture2D>("audioBanner");
        
        // In Game Sound Lautstärke
        Vector2 position = new Vector2(350, 200);
        _volumeSlider = new SliderView(position, Globals.InGameSoundVolume);
        
        position = new Vector2(350, 300);
        
        // Musik Lautstärke
        _musicSlider = new SliderView(position, Globals.MusicVolume);

        _musicSlider.SliderValue = Globals.SavedOptionsData.MusicVolume;
        _volumeSlider.SliderValue = Globals.SavedOptionsData.InGamevolume;
    }
    
    public void Update(MouseState mouseState, MouseState _prevMouseState)
    {
        
        _volumeSlider.Update(mouseState);
        _musicSlider.Update(mouseState);

        if (_volumeSlider.IsDragging)
        {
            Globals.InGameSoundVolume = (int)_volumeSlider.SliderValue;
            Globals.SaveOptionData();
        }
        if (_musicSlider.IsDragging)
        {
            Globals.MusicVolume = (int)_musicSlider.SliderValue;
            Globals.SaveOptionData();
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);
        
        spriteBatch.Draw(_audioTexture, new Vector2(330, 160), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"In Game Audio Lautstärke: {Globals.InGameSoundVolume}", new Vector2(350, 180), Color.Black);
        _volumeSlider.Draw(spriteBatch);
        
        
        spriteBatch.Draw(_audioTexture, new Vector2(330, 260), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"Musik Audio Lautstärke: {Globals.MusicVolume}", new Vector2(350, 280), Color.Black);
        _musicSlider.Draw(spriteBatch);

    }
}