using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss
{
    public class LevelScene : InGameScene
    {
        public LevelScene(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene) : base(content, graphics, mainMenuScene)
        {
            _door = new Door(content, new Vector2(375, -200));
        }

        public void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            // Bewegung des Spielers basierend auf Eingabe
            if (keyboardState.IsKeyDown(Keys.W)) world.position.Y -= 2f;
            if (keyboardState.IsKeyDown(Keys.S)) world.position.Y += 2f;
            if (keyboardState.IsKeyDown(Keys.A)) world.position.X -= 2f;
            if (keyboardState.IsKeyDown(Keys.D)) world.position.X += 2f;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Boden
            DrawFloor(spriteBatch);
            // Zeichne die Tür
            _door.Draw(spriteBatch, world.position);
            // Zeichne das Overlay (falls nötig)
            spriteBatch.Draw(_tutorialOverlay, new Vector2(0, 0), Color.White);
        }
        
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(world.position.X / floor.tileSize) - floor.viewDistance;
            int endX = (int)(world.position.X / floor.tileSize) + floor.viewDistance;
            int startY = (int)(world.position.Y / floor.tileSize) - floor.viewDistance;
            int endY = (int)(world.position.Y / floor.tileSize) + floor.viewDistance;

            Color tileColor = Color.Green;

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

            // Zeichne grauen Boden
            for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
            {
                for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
                {
                    spriteBatch.Draw(_backgroundTexture, new Vector2(x - world.position.X, y - world.position.Y),
                        Color.White);
                }
            }
        }
        
    }
}
