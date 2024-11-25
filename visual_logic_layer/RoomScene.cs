using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss
{
    public class RoomScene : InGameScene
    {
        private  List<Enemy> _enemies; // list of all enemy objects
        private Chest _chest;

        private const int _scale = 5;

        private Texture2D _background;

        public RoomScene(ContentManager content, GraphicsDeviceManager graphics) : base(content, graphics)
        {
            _enemies = new List<Enemy>(4); // number of enemies
            for (int i = 0; i < 4; i++) { _enemies.Add(new Enemy(4, 1, content, graphics)); }  // arguments for enemy: position, texture, type
            _chest = new Chest();   // position and loot of chest as arguments
            _background  = _content.Load<Texture2D>("backgroundTile");

        }

        public void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            // Bewegung des Spielers basierend auf Eingabe
            // && world.position.X - player.position > -500 + 2
            if (world.position.Y - _player.position.Y > - 500 + 2)
            if (keyboardState.IsKeyDown(Keys.W)) world.position.Y -= 2f;
            if (keyboardState.IsKeyDown(Keys.S)) world.position.Y += 2f;
            if (keyboardState.IsKeyDown(Keys.A)) world.position.X -= 2f;
            if (keyboardState.IsKeyDown(Keys.D)) world.position.X += 2f;
            
            foreach (var enemy in _enemies)
            {
                enemy.Update(gameTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Raum-Boden
            DrawFloor(spriteBatch);

            foreach (var enemy in _enemies)
            {
                enemy.Draw(spriteBatch, world.position);
            }
        }

        private void DrawPiece(SpriteBatch spriteBatch, Texture2D piece, int x, int y)
        {
            spriteBatch.Draw(piece,
                        new Vector2(x, y) - world.position,
                        null,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        _scale,
                        SpriteEffects.None,
                        0f);
        }

        private void DrawFloor(SpriteBatch spriteBatch)
        {
            int x, y = 0;
            // draw floor
            for (x = -500; x < 500; x += _background.Width * _scale)
            {
                for (y = -300; y < 300; y += _background.Height * _scale)
                {
                    DrawPiece(spriteBatch, _background, x, y);
                }
            }

            // draw walls arround (-700,-500) ---- (x,-500)
            //                         |             |
            //                    (-700,y)    ---- (x,y)

            int wallWidth = 5 * _scale;
            int x0 = -500 - wallWidth;
            int y0 = -300 - wallWidth + _scale;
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
                DrawPiece(spriteBatch, _down, x0, y01);
            }
            DrawPiece(spriteBatch, _smallDown, x - 2 * _smallDown.Width * _scale, y);
            DrawPiece(spriteBatch, _smallDown, x - _smallDown.Width * _scale, y);
            DrawPiece(spriteBatch, _smallDown, x - 2 * _smallDown.Width * _scale, y01);
            DrawPiece(spriteBatch, _smallDown, x -  _smallDown.Width * _scale, y01);
        }
    }
}
