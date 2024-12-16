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
    private const int _scale = 5;
    public Vector2 gatePosition;

    public Gate(ContentManager content, Vector2 pos)
    {
        _gateTexture = content.Load<Texture2D>("gate");
        position = pos;
    }

    // return position and size of Gate as Rectancle 
    public Rectangle getBoundingBox()
    {
        return new Rectangle((int)position.X, (int)position.Y, _gateTexture.Width * _scale, _gateTexture.Height * _scale);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        spriteBatch.Draw(_gateTexture,
                position - worldPosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f);
    }

}