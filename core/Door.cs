using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;
/*
     * Door ist eine kleine Klasse f�r die LevelScene und die RoomScene und representiert eine T�r.
     * Wenn sich der Player in der N�he einer T�r befindet, kann mit 'space' von level zu room und zur�ck gewechselt werden.
     * Alle Koordinaten sind im World-Koordinatenraum.
     */

public class Door
{
    public Vector2 position;
    private Texture2D _doorTexture;
    public Rectangle _doorRectangleOpen;
    private Rectangle _doorRectangleClosed;
    private const int _scale = 5;

    // rooms differ in these
    public List<int> army;
    public Vector2 chestPosition;
    public Vector4 chestLoot;
    public int level;
    private int _roomID; // Eine individuelle ID für diesen Raum - alle Räume im Spiel werden mit einem durchgängigen Zähler mit einer individuellen ID versehen.

    private SpriteFont _font;
    
    public Door(Vector2 pos, int roomID)
    {
        _doorTexture = Globals.Content.Load<Texture2D>("allSprites");
        _doorRectangleClosed = new Rectangle(27, 237, 42, 35);
        _doorRectangleOpen = new Rectangle(80, 240, 34, 32);
        position = pos;
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
        _roomID = roomID;
    }

    // return position and size of Door as Rectancle 
    public Rectangle getBoundingBox()
    {
        return new Rectangle((int)position.X, (int)position.Y, _doorTexture.Width * _scale, _doorTexture.Height * _scale);
    }

    // Gibt die _roomID dieser Tür zurück:
    public int GetRoomID()
    {
        return _roomID;
    }
    
    // Set _roomID:
    public void SetRoomID(int newRoomID)
    {
        _roomID = newRoomID;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {        
        _doorRectangleClosed = new Rectangle(31, 240, 34, 35);

        spriteBatch.Draw(_doorTexture,
                position - worldPosition,
                Globals.TestIfRoomIDChestWasOpened(_roomID) ? _doorRectangleOpen : _doorRectangleClosed,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0.1f);
        
        // RoomID neben die Türen schreiben:
        if (!Globals.TestIfRoomIDChestWasOpened(_roomID))
        {
            spriteBatch.DrawString(_font, _roomID.ToString(), new Vector2(
                (position.X - Globals.World.Position.X),
                (position.Y - Globals.World.Position.Y)), Color.Yellow);
        }
        else
        {
            string textOnDoor = ($"{_roomID.ToString()} ERLEDIGT");
            spriteBatch.DrawString(_font, textOnDoor, new Vector2(
                (position.X - Globals.World.Position.X),
                (position.Y - Globals.World.Position.Y)), Color.Yellow);
        }
    }

}