using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class StatusBar
{
    public Texture2D _pixel;
    public int statusBarWidth;
    public int statusBarHeight;

    public StatusBar(int width, int height)
    {
        _pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        
        statusBarWidth = width;
        statusBarHeight = height;
    }
    
    public void Draw(float value, int maxValue, Color statusBarColor, Vector2 position)
    {
        // Hintergrundbalken (grau)
        Rectangle backgroundRect = new Rectangle((int)position.X, (int)position.Y, this.statusBarWidth, statusBarHeight);
        Globals.SpriteBatch.Draw(_pixel, backgroundRect, Color.Gray);
        
        int statusBarWidth = (int)(this.statusBarWidth * (value / maxValue)); // Breite basierend auf Lebenspunkten
        Rectangle statusBarRectangle = new Rectangle((int)position.X, (int)position.Y, statusBarWidth, statusBarHeight);
        Globals.SpriteBatch.Draw(_pixel, position, statusBarRectangle, statusBarColor, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1);
    }
}