using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Pillar: Collidable
{
    private Texture2D _texture;
    private Texture2D _pixel;
    public Vector2 _position;
    private Random _random;
    
    // The range in which the pillars will be created
    private int _rangeWidth;     
    private int _rangeHeight;
    private TileManager _tileManager;
    protected GraphicsDeviceManager _graphics;
    
    public Pillar(ContentManager content, Vector2 position, int rangeWidth, int rangeHeight)
    {
        _texture = content.Load<Texture2D>("Pillar");
        _position = position;
        _rangeWidth = rangeWidth;
        _rangeHeight = rangeHeight;
        _random = new Random();
        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width, _texture.Height);

    }

    public void RandomizePosition()
    {
        int x = _random.Next(0, _rangeWidth - _texture.Width);
        int y = _random.Next(0, _rangeHeight - _texture.Height);
        _position = new Vector2(x, y);
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, _position, Color.White);
    }
    
    
}