using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Vector2 = System.Numerics.Vector2;

/*namespace Schloss;

public class GraphicOptionsScene
{
    private readonly Button _fullscreenButton;
    private readonly Vector2 _fullscreenButtonPosition;

    private readonly SpriteFont _font;
    private SliderView BrightnessSlider;
    private Vector2 BrightnessSliderPosition;
    private Texture2D buttonTexture;
    
    public GraphicOptionsScene()
    {
        
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

        buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");



        // Helligkeit anpassen
        BrightnessSliderPosition = new Vector2(80, 200);
        BrightnessSlider = new SliderView(BrightnessSliderPosition, (int)(Globals.ScreenBrightness * 100))
            {
                SliderValue = Globals.SavedOptionsData.MusicVolume
            };
    }

    public void Update(MouseState mouseState, MouseState prevMouseState)
    {
        MouseState currentMouseState = Mouse.GetState();
        BrightnessSlider.Update(currentMouseState);
        
        if (BrightnessSlider.IsDragging)
        {
            Globals.ScreenBrightness = BrightnessSlider.SliderValue / 100f;
            if (Globals.ScreenBrightness < 0.1)
            {
                Globals.ScreenBrightness = 0.1f;
            }
            Globals.SaveOptionData();
        }
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(buttonTexture, new Vector2(70, 160), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(_font, $"Bildschirm Helligkeit: {Globals.ScreenBrightness}", new Vector2(100, 178), Color.Black);
        BrightnessSlider.Draw(spriteBatch);
        
    }
    


}*/