using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Schloss.data_layer;

namespace Schloss
{
    public class LevelScene : InGameScene
    {
        private Floor _floor;
        private Texture2D _backgroundTexture;
        private Player _player;
        private SoundManager _soundManager;

        public LevelScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, SoundManager soundManager)
            : base(content, graphics, game, mainMenuScene, inventory, player, soundManager)
        {
            _player = player;
            _door = new Door(content, new Vector2(375, -200));
            _backgroundTexture = content.Load<Texture2D>("background");
            _floor = new Floor(10, _backgroundTexture);
            _soundManager = soundManager;
        }

        public override void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();

            // Bewegung des Spielers basierend auf Eingabe
            if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 2f;
            if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 2f;
            if (keyboardState.IsKeyDown(Keys.A)) {_world.position.X -= 2f; _player.goLeft = true; }
            if (keyboardState.IsKeyDown(Keys.D)) {_world.position.X += 2f; _player.goLeft = false; }
            base.Update(gameTime);
        }
        
        public Vector2 GetDoorPosition()
        {
            return _world.position - _door.position;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Boden
            DrawFloor(spriteBatch);
            // Zeichne die Tür
            _door.Draw(spriteBatch, _world.position);
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);
        }
        
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(_world.position.X / _floor.tileSize) - _floor.viewDistance;
            int endX = (int)(_world.position.X / _floor.tileSize) + _floor.viewDistance;
            int startY = (int)(_world.position.Y / _floor.tileSize) - _floor.viewDistance;
            int endY = (int)(_world.position.Y / _floor.tileSize) + _floor.viewDistance;

            Color tileColor = Color.Green;

            // Zeichne sichtbare Tiles
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector2 tilePosition = new Vector2(x * _floor.tileSize - _world.position.X,
                        y * _floor.tileSize - _world.position.Y);
                    spriteBatch.Draw(_floor.tile, tilePosition, tileColor);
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
