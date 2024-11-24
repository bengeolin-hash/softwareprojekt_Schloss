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

        public RoomScene(ContentManager content, GraphicsDeviceManager graphics) : base(content, graphics)
        {
            _enemies = new List<Enemy>(4); // number of enemies
            for (int i = 0; i < 4; i++) { _enemies.Add(new Enemy(4, 1, content, graphics)); }  // arguments for enemy: position, texture, type
            _chest = new Chest();   // position and loot of chest as arguments
        }

        public void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            // Bewegung des Spielers basierend auf Eingabe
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
                enemy.Draw(spriteBatch);
            }
        }

        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(world.position.X / floor.tileSize) - floor.viewDistance;
            int endX = (int)(world.position.X / floor.tileSize) + floor.viewDistance;
            int startY = (int)(world.position.Y / floor.tileSize) - floor.viewDistance;
            int endY = (int)(world.position.Y / floor.tileSize) + floor.viewDistance;

            Color tileColor = Color.Blue;

            // Zeichne sichtbare Tiles
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector2 tilePosition = new Vector2(x * floor.tileSize - world.position.X,
                        y * floor.tileSize - world.position.Y);
                    spriteBatch.Draw(floor.tile, tilePosition, tileColor);
                }
            }

            // Zeichne grauen Boden für den Bildschirmbereich
            for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
            {
                for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
                {
                    spriteBatch.Draw(_backgroundTexture, new Vector2(x - world.position.X, y - world.position.Y),
                        Color.Blue);
                }
            }
        }
    }
}
