using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;
/*
     * Gate ist eine kleine Klasse f�r die LevelScene und representiert die T�r zum nächsten Level.
     * Wenn sich der Player in der N�he des Gates befindet, kann mit 'space' vom aktuellen ins nächste level gewechselt werden.
     * Alle Koordinaten sind im World-Koordinatenraum.
     */

public class Gate
{
    // Public
    public Vector2 Position;
    public Vector2 GatePosition;
    
    // Private
    private Texture2D _gateTexture;
    private const int Scale = 2;
    private int _frameWidth;
    private int _frameHeight;
    private int _currentFrame;           // aktueller Frame
    private int _totalFrames;            // gesamtzahl der Frames im Sprite Sheet
    private int _frameColumns;
    private int _frameRows;

    public Gate(ContentManager content, Vector2 pos, int frameColumns, int frameRows)
    {
        _gateTexture = content.Load<Texture2D>("gate");
        Position = pos;

        _frameColumns = frameColumns;
        _frameRows = frameRows;
        // KANN WEG? FrameRate wird nicht reingegeben.       _frameRate = frameRate;

        Initialize();
    }

    // return position and size of Gate as Rectancle 
    public Rectangle GetBoundingBox()
    {
        if (Globals.Level == 5) return new Rectangle(0, 0, 0, 0);
        return new Rectangle((int)Position.X, (int)Position.Y, _frameWidth * Scale, _frameHeight * Scale);
    }

    private void Initialize()
    {
        _frameWidth = _gateTexture.Width / _frameColumns;
        _frameHeight = _gateTexture.Height / _frameRows;
        _totalFrames = _frameColumns * _frameRows;
    }

    public void Update(GameTime gameTime, int entering)
    {
        if (entering == 0) _currentFrame = 0;
        else if (entering >= 105) _currentFrame = 0;
        else if (entering >= 90) _currentFrame = 1;
        else if (entering >= 75) _currentFrame = 2;
        else if (entering >= 45) _currentFrame = 3;
        else if (entering >= 30) _currentFrame = 2;
        else if (entering >= 15) _currentFrame = 1;
        else _currentFrame = 0;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        if (Globals.Level == 5) return;
        int columns = _gateTexture.Width / _frameWidth;
        int row = _currentFrame / columns;
        int column = _currentFrame % columns;

        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * _frameWidth, row * _frameHeight, _frameWidth, _frameHeight);

        spriteBatch.Draw(_gateTexture,
                Position - worldPosition,
                sourceRectangle,
                Color.White,
                0f,
                Vector2.Zero,
                Scale,
                SpriteEffects.None,
                0f);
    }

}