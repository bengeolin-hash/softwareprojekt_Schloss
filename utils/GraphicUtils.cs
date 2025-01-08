using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

public class GraphicUtils
{
    private GraphicsDeviceManager _graphicsDevice;

    public GraphicUtils(GraphicsDeviceManager graphics)
    {
        _graphicsDevice = graphics;
    }
    
    
    // Calculate the scaling factor to stretch or shrink the background texture
    public float StretchBackgroundBy(Texture2D background)
    {
        // No scaling needed if the texture matches the screen width
        float strechBackgroundby = 1;
        
        if (background.Width > _graphicsDevice.PreferredBackBufferWidth)
        {
            //Scale down if the texture is wider than the screen.
            strechBackgroundby = (float)background.Width / _graphicsDevice.PreferredBackBufferWidth;
        }
        else if (background.Width < _graphicsDevice.PreferredBackBufferWidth)
        {
            // Scale up if the texture is narrower than the screen
            strechBackgroundby = _graphicsDevice.PreferredBackBufferWidth / (float)background.Width;
        }

        return strechBackgroundby;
    }
}