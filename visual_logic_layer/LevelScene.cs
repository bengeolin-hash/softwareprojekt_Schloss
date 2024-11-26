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
        private World _world;
        
        public LevelScene(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene, ScenesClass activeScene, Inventory inventory)
            : base(content, graphics, mainMenuScene, activeScene, inventory)
        {
            _inventory = inventory;
            _door = new Door(content, new Vector2(375, -200));

            if (Load() != null)
            {
                _world = new World(new(Load().X_position, Load().Y_position));
            }
        }

        public World Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            // Bewegung des Spielers basierend auf Eingabe
            if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 2f;
            if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 2f;
            if (keyboardState.IsKeyDown(Keys.A)) {_world.position.X -= 2f; /* geht nicht falscher player _player.goLeft = true; */ }
            if (keyboardState.IsKeyDown(Keys.D)) {_world.position.X += 2f; /* _player.goLeft = false; */ }
            
            return _world;
        }
        
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Boden
            DrawFloor(spriteBatch);
            // Zeichne die Tür
            _door.Draw(spriteBatch, _world.position);
            // Zeichne das Overlay (falls nötig)
            spriteBatch.Draw(_tutorialOverlay, new Vector2(0, 0), Color.White);
        }
        
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(_world.position.X / floor.tileSize) - floor.viewDistance;
            int endX = (int)(_world.position.X / floor.tileSize) + floor.viewDistance;
            int startY = (int)(_world.position.Y / floor.tileSize) - floor.viewDistance;
            int endY = (int)(_world.position.Y / floor.tileSize) + floor.viewDistance;

            Color tileColor = Color.Green;

            // Zeichne sichtbare Tiles
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector2 tilePosition = new Vector2(x * floor.tileSize - _world.position.X,
                        y * floor.tileSize - _world.position.Y);
                    spriteBatch.Draw(floor.tile, tilePosition, tileColor);
                }
            }

            // Zeichne grauen Boden
            for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
            {
                for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
                {
                    spriteBatch.Draw(_backgroundTexture, new Vector2(x - _world.position.X, y - _world.position.Y),
                        Color.White);
                }
            }
        }
        
    }
}
