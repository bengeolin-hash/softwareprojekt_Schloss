using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss
{
    public class WallManager
    {
        private readonly Texture2D _upLeft, _upRight, _downLeft, _downRight, _up, _down, _midPiece, _smallMidPiece, _smallDown, _smallUp;
        private readonly int _scale;
        
        // dimensions of floor
        private static int _top;
        private static int _bot;
        private static int _left;
        private static int _right;

        private readonly Texture2D _background;


        public WallManager(int scale, int top, int bot, int left, int right)
        {
            _scale = scale;
            
            // Wall-Sprites
            _down = Globals.Content.Load<Texture2D>("WallSprites/down");
            _smallDown = Globals.Content.Load<Texture2D>("WallSprites/smallDown");
            _downLeft = Globals.Content.Load<Texture2D>("WallSprites/downLeft");
            _downRight = Globals.Content.Load<Texture2D>("WallSprites/downRight");
            _midPiece = Globals.Content.Load<Texture2D>("WallSprites/midPiece");
            _smallMidPiece = Globals.Content.Load<Texture2D>("WallSprites/smallMidPiece");
            _up = Globals.Content.Load<Texture2D>("WallSprites/up");
            _smallUp = Globals.Content.Load<Texture2D>("WallSprites/smallUp");
            _upLeft = Globals.Content.Load<Texture2D>("WallSprites/upLeft");
            _upRight = Globals.Content.Load<Texture2D>("WallSprites/upRight");
            _background = Globals.Content.Load<Texture2D>("backgroundTile");
            
            _top = top;
            _bot = bot;
            _left = left;
            _right = right;
        }

        public void MakeWall(int left, int top, int width, int height)
        {
            var wall = new Wall
            {
                CurrentBbox = new Rectangle(left, top, width, height)
            };
            Globals.TileManager.Register(wall);
        }
        
        public void DrawWalls(int left, int top, int right, int bottom)
        {
            int wallWidth = 5 * _scale;
            int x0 = left - wallWidth;
            int y0 = top - wallWidth + _scale;
            int y01 = y0;

            // Draw corners
            DrawPiece(_upLeft, x0, y0);
            DrawPiece(_upRight, right, y0);
            DrawPiece(_downLeft, x0, bottom - _scale + wallWidth - _downLeft.Height * _scale);
            DrawPiece(_downRight, right, bottom - _scale + wallWidth - _downRight.Height * _scale);

            // Draw vertical walls
            for (y0 += _upLeft.Height * _scale; y0 < bottom - _midPiece.Height * _scale; y0 += _midPiece.Height * _scale)
            {
                DrawPiece(_midPiece, x0, y0);
                DrawPiece(_midPiece, right, y0);
            }
            DrawPiece( _smallMidPiece, x0, y0);
            DrawPiece( _smallMidPiece, right, y0);

            // Draw horizontal walls
            for (x0 += _upLeft.Width * _scale; x0 < right - _down.Width * _scale; x0 += _down.Width * _scale)
            {
                DrawPiece(_down, x0, bottom);
                DrawPiece(_up, x0, y01);
            }

            // Small pieces
            DrawPiece(_smallDown, right - 2 * _smallDown.Width * _scale, bottom);
            DrawPiece(_smallDown, right - _smallDown.Width * _scale, bottom);
            DrawPiece(_smallUp, right - _smallUp.Width * _scale, y01);
        }

        private void DrawPiece(Texture2D piece, int x, int y)
        {
            // Wenn im 5. Level, dann wmalen wir den Boden in rot:
            if (Globals.Level >= 5)
            {
                Globals.SpriteBatch.Draw(piece,
                    new Vector2(x, y) - Globals.World.Position,
                    null,
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    _scale,
                    SpriteEffects.None,
                    0f);
            }
            else
            {
                Globals.SpriteBatch.Draw(piece,
                    new Vector2(x, y) - Globals.World.Position,
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    _scale,
                    SpriteEffects.None,
                    0f);
            }
        }
        
        // draws Floor and Walls
        public void DrawFloor()
        {
            int x, y = 0;
            // draw floor
            for (x = _left; x < _right; x += _background.Width * _scale)
            {
                for (y = _top; y < _bot; y += _background.Height * _scale)
                {
                    DrawPiece(_background, x, y);
                }
            }
            // System.Diagnostics.Debug.Assert(_bot == y);
            // System.Diagnostics.Debug.Assert(_right == x);
            // draw walls arround (_left,_top) ---- (x,_top)
            //                         |             |
            //                    (_left,y)    ---- (x,y)

            int wallWidth = 5 * _scale;
            int x0 = _left - wallWidth;
            int y0 = _top - wallWidth + _scale;
            int y01 = y0;
            DrawPiece(_upLeft, x0, y0); // draw upper left edge
            DrawPiece(_upRight, x, y0); // draw upper right edge
            for (y0 += _upLeft.Height * _scale; y0 < y - _midPiece.Height * _scale; y0 += _midPiece.Height * _scale)
            {
                DrawPiece(_midPiece, x0, y0);
                DrawPiece(_midPiece, x, y0);
            }

            DrawPiece(_smallMidPiece, x0, y0);
            DrawPiece(_smallMidPiece, x, y0);
            DrawPiece(_downLeft, x0, y - _scale + wallWidth - _downLeft.Height * _scale);
            DrawPiece(_downRight, x, y - _scale + wallWidth - _downLeft.Height * _scale);
            for (x0 += _upLeft.Width * _scale; x0 < x - _down.Width * _scale; x0 += _down.Width * _scale)
            {
                DrawPiece(_down, x0, y);
                DrawPiece(_up, x0, y01);
            }

            DrawPiece(_smallDown, x - 2 * _smallDown.Width * _scale, y);
            DrawPiece(_smallDown, x - _smallDown.Width * _scale, y);
            //DrawPiece(spriteBatch, _smallUp, x - 2 * _smallUp.Width * Scale, y01);
            DrawPiece(_smallDown, x - _smallDown.Width * _scale, y01);
        }

    }
}