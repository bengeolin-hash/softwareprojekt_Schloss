using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss
{
    /* RoomScene is a Class for "Nebenräume" that holds their Information and deals with room-logic
     * floor, walls are drawn and enemies, chests are managed here
     * All coordinates are in World-Coordinatespace
     */

    public class RoomScene : InGameScene
    {
        private  List<Enemy> _enemies; // list of all enemy objects
        private Chest _chest;

        private const int _scale = 5;
        // dimensions of floor
        private int _top = 0;
        private int _bot = 600;     // will be adjusted in draw
        private int _left = 0;
        private int _right = 1000;   // will be adjusted in draw

        private Texture2D _background;

        private World _world;

        public RoomScene(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene, Inventory inventory, ScenesClass activeScene) : base(content, graphics, mainMenuScene, inventory, activeScene)
        {
            _world = new World(Vector2.Zero);
            
            _enemies = new List<Enemy>(4); // number of enemies
            Rectangle r = new Rectangle(_left + (int) _world.position.X, _top + (int) _world.position.Y, _right - _left, _bot - _top);
            _inventory = inventory;
            for (int i = 0; i < 4; i++) { _enemies.Add(new Enemy(4, 1, content, graphics, r)); }  // arguments for enemy: position, texture, type
            _chest = new Chest(content, new Vector2(50, 80), new Vector4(1, 3, 0, 0), inventory);   // position and loot of chest as arguments
            _door = new Door(content, new Vector2(375, -19 * _scale));
            _background = _content.Load<Texture2D>("backgroundTile");
        }

        public World Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            Rectangle bBox = _player.getBoundingBox();
            // Bewegung des Spielers basierend auf Eingabe
            if (_world.position.Y + bBox.Y > _top + 2)
                if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 2f;
            if (_world.position.Y + bBox.Y + bBox.Height < _bot - 2)
                if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 2f;
            if (_world.position.X + bBox.X > _left + 2)
                if (keyboardState.IsKeyDown(Keys.A)) _world.position.X -= 2f;
            if (_world.position.X + bBox.X + bBox.Width < _right + 2)
                if (keyboardState.IsKeyDown(Keys.D)) _world.position.X += 2f;
            
            // Wenn Taste 'O' Gedrückt, können wir die Truhe öffnen
            if (keyboardState.IsKeyDown(Keys.O)) _chest.ChestOpened = true;
            
            foreach (var enemy in _enemies)
            {
                enemy.Update(gameTime, _world);
            }
            
            // Update Chest
            _chest.Update(_world.position);
            if (allItems != null && _chest != null)
            {
                allItems.AddRange(_chest.ReturnListOfItemsDropped()); // Items, die Chest bisher gedroppt hat allItems hinzufügen
                Console.WriteLine($"Items in Room List<Item>: {allItems.Count}");
            }
            return _world;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Raum-Boden
            DrawFloor(spriteBatch);
            _door.Draw(spriteBatch, _world.position);
            foreach (var enemy in _enemies)
            {
                enemy.Draw(spriteBatch, _world.position);
            }
            
            // Draw Chest and all Items it dropped
            _chest.Draw(spriteBatch, _world.position);
            
        }

        // helper function for DrawFloor
        private void DrawPiece(SpriteBatch spriteBatch, Texture2D piece, int x, int y)
        {
            spriteBatch.Draw(piece,
                        new Vector2(x, y) - _world.position,
                        null,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        _scale,
                        SpriteEffects.None,
                        0f);
        }

        // draws Floor and Walls
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            int x, y = 0;
            // draw floor
            for (x = _left; x < _right; x += _background.Width * _scale)
            {
                for (y = _top; y < _bot; y += _background.Height * _scale)
                {
                    DrawPiece(spriteBatch, _background, x, y);
                }
            }
            _bot = y;
            _right = x;
            // draw walls arround (_left,_top) ---- (x,_top)
            //                         |             |
            //                    (_left,y)    ---- (x,y)

            int wallWidth = 5 * _scale;
            int x0 = _left - wallWidth;
            int y0 = _top - wallWidth + _scale;
            int y01 = y0;
            DrawPiece(spriteBatch, _upLeft, x0, y0);    // draw upper left edge
            DrawPiece(spriteBatch, _upRight, x, y0);    // draw upper right edge
            for (y0 += _upLeft.Height * _scale; y0 < y - _midPiece.Height * _scale; y0 += _midPiece.Height * _scale)
            {
                DrawPiece(spriteBatch, _midPiece, x0, y0);
                DrawPiece(spriteBatch, _midPiece, x, y0);
            }
            DrawPiece(spriteBatch, _smallMidPiece, x0, y0);
            DrawPiece(spriteBatch, _smallMidPiece, x, y0);
            DrawPiece(spriteBatch, _downLeft, x0, y -_scale + wallWidth - _downLeft.Height * _scale);
            DrawPiece(spriteBatch, _downRight, x, y - _scale + wallWidth - _downLeft.Height * _scale);
            for (x0 += _upLeft.Width * _scale; x0 < x - _down.Width *_scale; x0 += _down.Width * _scale)
            {
                DrawPiece(spriteBatch, _down, x0, y);
                DrawPiece(spriteBatch, _up, x0, y01);
            }
            DrawPiece(spriteBatch, _smallDown, x - 2 * _smallDown.Width * _scale, y);
            DrawPiece(spriteBatch, _smallDown, x - _smallDown.Width * _scale, y);
            //DrawPiece(spriteBatch, _smallUp, x - 2 * _smallUp.Width * _scale, y01);
            DrawPiece(spriteBatch, _smallUp, x -  _smallUp.Width * _scale, y01);
        }
    }
}
