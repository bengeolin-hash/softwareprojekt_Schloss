using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class GraphicOptionsScene
{
    private readonly SpriteFont _font;
    private SliderView _brightnessSlider;
    private Vector2 _brightnessSliderPosition;
    private Texture2D _buttonTexture;
    
    public GraphicOptionsScene()
    {
        
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

        _buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");



        // Helligkeit anpassen
        _brightnessSliderPosition = new Vector2(80, 200);
        _brightnessSlider = new SliderView(_brightnessSliderPosition, (int)(Globals.ScreenBrightness * 100))
            {
                SliderValue = Globals.SavedOptionsData.MusicVolume
            };
    }

    public void Update(MouseState mouseState, MouseState prevMouseState)
    {
        MouseState currentMouseState = Mouse.GetState();
        _brightnessSlider.Update(currentMouseState);
        
        if (_brightnessSlider.IsDragging)
        {
            Globals.ScreenBrightness = _brightnessSlider.SliderValue / 100f;
            if (Globals.ScreenBrightness < 0.1)
            {
                Globals.ScreenBrightness = 0.1f;
            }
            Globals.SaveOptionData();
        }
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_buttonTexture, new Vector2(70, 160), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(Globals.CurrentFont, $"Bildschirm Helligkeit: {Globals.ScreenBrightness}", new Vector2(100, 178), Color.Black);
        _brightnessSlider.Draw(spriteBatch);
        
    }
    
}