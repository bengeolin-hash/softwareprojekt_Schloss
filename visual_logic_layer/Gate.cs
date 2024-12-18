using System;
using System.Collections.Generic;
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
    public Vector2 position;
    public Vector2 gatePosition;
    
    // Private
    private Texture2D _gateTexture;
    private const int _scale = 2;
    private int _frameWidth;
    private int _frameHeight;
    private int _currentFrame;           // aktueller Frame
    private double _timeCounter;         // Zeit f�r den Frame wechsel
    private double _frameRate;           // Sekunden pro Frame (z.B 0.1s f�r 10 fps)
    private int _totalFrames;            // gesamtzahl der Frames im Sprite Sheet
    private int _frameColumns;
    private int _frameRows;

    public Gate(ContentManager content, Vector2 pos, int frameColumns, int frameRows)
    {
        _gateTexture = content.Load<Texture2D>("gate");
        position = pos;

        _frameColumns = frameColumns;
        _frameRows = frameRows;
        // KANN WEG? FrameRate wird nicht reingegeben.       _frameRate = frameRate;

        Initialize();
    }

    // return position and size of Gate as Rectancle 
    public Rectangle getBoundingBox()
    {
        return new Rectangle((int)position.X, (int)position.Y, _gateTexture.Width * _scale, _gateTexture.Height * _scale);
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
        int columns = _gateTexture.Width / _frameWidth;
        int row = _currentFrame / columns;
        int column = _currentFrame % columns;

        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * _frameWidth, row * _frameHeight, _frameWidth, _frameHeight);

        spriteBatch.Draw(_gateTexture,
                position - worldPosition,
                sourceRectangle,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f);
    }

}