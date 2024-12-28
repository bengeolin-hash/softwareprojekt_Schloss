using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Schloss.data_layer;
using Schloss.logic_layer;
using System.Transactions;

namespace Schloss.visual_logic_layer
{
    public class LevelScene : InGameScene
    {
        private Floor _floor;
        private Texture2D _backgroundTexture;
        private Player _player;
        private StatisticsScene _statisticsScene;
        private List<Door> _doorList;
        private Gate _gate;
        private int _level;
        private ContentManager _content;
        private Inventory _inventory;
        private int _enterLevel;
        private Game1 _game;

        // just for demonstration purposes
        private Color[] _floorColors;

<<<<<<< HEAD
        public LevelScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude, int doors)
            : base(content, graphics, mainMenuScene, inventory, player, trude)
        {
            _player = player;
=======
        public LevelScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude, int doors, StatisticsScene statisticsScene)
            : base(content, graphics, mainMenuScene, inventory, player, trude, statisticsScene)
        {
            _player = player;
            _statisticsScene = statisticsScene;
>>>>>>> master
            _level = 1;     // game difficulty for enemy, chest, trude, num doors, graphics
            _content = content;
            _inventory = inventory;
            _game = game;

            _backgroundTexture = content.Load<Texture2D>("background");
            _floor = new Floor(10, _backgroundTexture);
            _gate = new Gate(content, new Vector2(350, 500), 4, 1);
            _floorColors = new Color[4];
            _floorColors[0] = Color.Aqua;
            _floorColors[1] = Color.White;
            _floorColors[2] = Color.BlanchedAlmond;
            _floorColors[3] = Color.Firebrick;
            CreateDoors();
        }

        public override void Update(GameTime gameTime, SoundManager soundManager)
        {
            // check if player is dead
            if (!_player.isAlive())
            {
                Console.WriteLine("Player is dead\n    GAME OVER");
                // open the GameOverScene
                _game.GameOver();
                
            }
            _gate.Update(gameTime, _enterLevel);
            if (_enterLevel > 0) _enterLevel--;
            var keyboardState = Keyboard.GetState();
            HandleKeyInput(keyboardState, Keys.E, () => LevelUp());

            // Bewegung des Spielers basierend auf Eingabe
<<<<<<< HEAD
            if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 2f;
            if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 2f;
            if (keyboardState.IsKeyDown(Keys.A)) {_world.position.X -= 2f; _player.goLeft = true; }
            if (keyboardState.IsKeyDown(Keys.D)) {_world.position.X += 2f; _player.goLeft = false; }
=======
            if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 3f;
            if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 3f;
            if (keyboardState.IsKeyDown(Keys.A)) {_world.position.X -= 3f; _player.goLeft = true; }
            if (keyboardState.IsKeyDown(Keys.D)) {_world.position.X += 3f; _player.goLeft = false; }
>>>>>>> master
            base.Update(gameTime, soundManager);
        }

        private void CreateDoors()
        {
            _doorList = new List<Door>();
            int x_offset = 750 / _level / 2;
            // for now, later randomized
            List<int>[] armies = new List<int>[5];
            //                            + maske
            //                            |  + dieb
            //                            |  |  + dämon
            //                            |  |  |  + troll
            //                            |  |  |  |
            armies[0] = new List<int>() { 1, 2, 0, 0 };
            armies[1] = new List<int>() { 0, 0, 1, 1 };
            armies[2] = new List<int>() { 0, 0, 2, 0 };
            armies[3] = new List<int>() { 1, 1, 1, 1 };
            armies[4] = new List<int>() { 1, 0, 0, 1 };

            // probleme mit der loots > 0
            Vector4[] loots = new Vector4[5];
            loots[0] = new Vector4(1, 3, 1, 1);
            loots[1] = new Vector4(1, 3, 1, 0);
            loots[2] = new Vector4(1, 0, 1, 0);
            loots[3] = new Vector4(1, 0, 1, 1);

            Vector2[] chestPos = new Vector2[4];
            chestPos[0] = new Vector2(50, 80);
            chestPos[1] = new Vector2(850, 500);
            chestPos[2] = new Vector2(850, 80);
            chestPos[3] = new Vector2(50, 500);

            for (int i = 0; i < _level; i++)
            {
                Door door = new Door(_content, new Vector2(750 / _level * i + x_offset, -200));
                door.army = armies[i % 4];
                door.chestLoot = loots[0];
                door.chestPosition = chestPos[i % 4];
                door.level = _level;
                _doorList.Add(door);
            }
        }

    public Vector2 GetDoorPosition(Door door)
        {
            return _world.position - door.position;
        }

        protected override void ChangeScene()
        {
            // Nur den Raum wecheln, wenn Trude auch K.O. ist:
            if (_trude.CheckTrudeKO())
            {
                if (_trude.CheckIfTrudeIsInSameRoom())
                {
                    // Trude erstmal ausblenden, wenn sie im anderen Raum bereits K.O. war:
                    _trude.KickTrudeOutOfRoom();
                }
                else
                {
                    _trude.GetTrudeInRoom();
                }
                
                foreach (Door door in _doorList)
                {
                    /* check if player and door overlap for this we need to do:
                    * 1: use realScene to access correct door and correct world.position
                    * 2: transfer _doors Rectancle in same Coordinatespace as player
                    * 3: for this copy of r is needed to be modified without changing the original
                    */
                    Rectangle r = door.getBoundingBox();
                    Rectangle re = new Rectangle(r.X - (int)_world.position.X,
                        r.Y - (int)_world.position.Y, r.Width, r.Height);
                    Rectangle pr = _player.getBoundingBox();
                    bool isColliding = CollisonManager.CheckCollisionRectangle(re, pr);
                    if (isColliding)
                    {
                        _soundManager.PlaySound(_soundManager._environmentSoundEffects["door"]);
                        _game.ChangeScene(door);
                        break;
                    }
                }
            }
            else
            {
                _trude.SetToAttackMode();
            }
        }

        private void LevelUp()
        {
            Rectangle r = _gate.getBoundingBox();
            Rectangle re = new Rectangle(r.X - (int)_world.position.X,
                           r.Y - (int)_world.position.Y, r.Width, r.Height);
            Rectangle pr = _player.getBoundingBox();
            bool isColliding = re.Contains(pr.Center);
            if (isColliding && _doorList.Count <= _inventory.countOfCurrentKeys)
            {
                _soundManager.PlaySound(_soundManager._environmentSoundEffects["door"]);
                _level++;
                _inventory.countOfCurrentKeys = 0;
                _enterLevel = 120;
                CreateDoors();
<<<<<<< HEAD
            }
=======
                
                // Statistik erhöhen Level durchgespielt:
                _statisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.LevelFinished);
                // Statistik erhöhen Level durchgespielt:
                _statisticsScene.RaiseStatistic((float)base.secondsPerLevel, StatisticsScene.StatisticType.AvarageLevelTime);
                base.secondsPerLevel = 0; // 'base.' hier für die Lesbarkeit - ist aber scheinbar redundant
            }
            
>>>>>>> master
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            // Zeichne den Boden
            DrawFloor(spriteBatch);
            // Zeichne die Türen
            foreach (var door in _doorList)
            {
                door.Draw(spriteBatch, _world.position);
            }
            if (_enterLevel < 60) _gate.Draw(spriteBatch, _world.position);
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(gameTime, spriteBatch);
            if (_enterLevel >= 60) _gate.Draw(spriteBatch, _world.position);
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
                        _floorColors[_level % 4]);
                }
            }
        }
        
    }
}
