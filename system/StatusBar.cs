using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class StatusBar
{
    private readonly Texture2D _pixel;
    private readonly int _statusBarWidth;
    private readonly int _statusBarHeight;

    public StatusBar(int width, int height)
    {
        _pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        
        _statusBarWidth = width;
        _statusBarHeight = height;
    }
    
    public void Draw(float value, int maxValue, Color statusBarColor, Vector2 position)
    {
        // Hintergrundbalken (grau)
        Rectangle backgroundRect = new Rectangle((int)position.X, (int)position.Y, this._statusBarWidth, _statusBarHeight);
        Globals.SpriteBatch.Draw(_pixel, backgroundRect, Color.Gray);
        
        int statusBarWidth = (int)(this._statusBarWidth * (value / maxValue)); // Breite basierend auf Lebenspunkten
        Rectangle statusBarRectangle = new Rectangle((int)position.X, (int)position.Y, statusBarWidth, _statusBarHeight);
        Globals.SpriteBatch.Draw(_pixel, position, statusBarRectangle, statusBarColor, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1);
    }
}