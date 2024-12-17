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
    public Vector2 position;
    private Texture2D _gateTexture;
    private const int _scale = 2;
    public Vector2 gatePosition;
    private int frameWidth;
    private int frameHeight;
    private int currentFrame;           // aktueller Frame
    private double timeCounter;         // Zeit f�r den Frame wechsel
    private double frameRate;           // Sekunden pro Frame (z.B 0.1s f�r 10 fps)
    private int totalFrames;            // gesamtzahl der Frames im Sprite Sheet
    private int frameColumns;
    private int frameRows;

    public Gate(ContentManager content, Vector2 pos, int frameColumns, int frameRows)
    {
        _gateTexture = content.Load<Texture2D>("gate");
        position = pos;

        this.frameColumns = frameColumns;
        this.frameRows = frameRows;
        this.frameRate = frameRate;

        Initialize();
    }

    // return position and size of Gate as Rectancle 
    public Rectangle getBoundingBox()
    {
        return new Rectangle((int)position.X, (int)position.Y, _gateTexture.Width * _scale, _gateTexture.Height * _scale);
    }

    private void Initialize()
    {
        frameWidth = _gateTexture.Width / frameColumns;
        frameHeight = _gateTexture.Height / frameRows;
        totalFrames = frameColumns * frameRows;
    }

    public void Update(GameTime gameTime, int entering)
    {
        if (entering == 0) currentFrame = 0;
        else if (entering >= 105) currentFrame = 0;
        else if (entering >= 90) currentFrame = 1;
        else if (entering >= 75) currentFrame = 2;
        else if (entering >= 45) currentFrame = 3;
        else if (entering >= 30) currentFrame = 2;
        else if (entering >= 15) currentFrame = 1;
        else currentFrame = 0;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        int columns = _gateTexture.Width / frameWidth;
        int row = currentFrame / columns;
        int column = currentFrame % columns;

        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);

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