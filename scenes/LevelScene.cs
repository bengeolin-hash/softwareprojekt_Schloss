using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using System.Transactions;


namespace Schloss
{
    public class LevelScene : InGameScene
    {
        private Floor _floor;
        private Texture2D _backgroundTexture;
        public List<Door> _doorList;
        private Gate _gate;
        private int _enterLevel;
        private TileManager _tileManager;
        
        Texture2D spriteSheet;

        // just for demonstration purposes
        private Color[] _floorColors;

        public LevelScene(Game1 game, int doors)
            : base(game)
        {

            _game = game;
            
            
            _backgroundTexture = Globals.Content.Load<Texture2D>("background");
            spriteSheet = Globals.Content.Load<Texture2D>("allSprites");
            _floor = new Floor(10, _backgroundTexture);
            _gate = new Gate(Globals.Content, new Vector2(350, 500), 4, 1);
            _floorColors = new Color[4];
            _floorColors[0] = Color.Aqua;
            _floorColors[1] = Color.White;
            _floorColors[2] = Color.BlanchedAlmond;
            _floorColors[3] = Color.Firebrick;
            CreateDoors();
            AdjustLevel();
        }

        public override void Update()
        {
            var keyboardState = Keyboard.GetState();
            
            // PLAYER
            if (!Globals.Player.isAlive()) _game.GameOver();
            
            // LEVEL
            _gate.Update(Globals.GameTime, _enterLevel);
            if (_enterLevel > 0) _enterLevel--;
            
            // KEYBOARD
            Globals.Input.HandleKeyInput(keyboardState, Keys.E, () => LevelUp());
            
            // BASE-FUNCTION
            base.Update();

        }

        void CreateWall(SpriteBatch spriteBatch)
        {
            Rectangle wallTextureRect = new Rectangle(100, 100, 128, 128);
            spriteBatch.Draw(spriteSheet, new Vector2(200, 200) - Globals.World.position, wallTextureRect, Color.White);
        }

        private void CreateDoors()
        {
            _doorList = new List<Door>();
            int x_offset = 750 / Globals.Level / 2;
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

            for (int i = 0; i < Globals.Level; i++)
            {
                Door door = new Door(new Vector2(750f / Globals.Level * i + x_offset, -200));
                door.army = armies[i % 4];
                door.chestLoot = loots[0];
                door.chestPosition = chestPos[i % 4];
                door.level = Globals.Level;
                _doorList.Add(door);
            }
        }

    public Vector2 GetDoorPosition(Door door)
        {
            return Globals.World.position - door.position;
        }

        protected override void ChangeScene()
        {
            Console.WriteLine($"Trude wird auf KO getestet: {Globals.Trude.CheckTrudeKO()}");
            // Nur den Raum wecheln, wenn Trude auch K.O. ist:
            if (Globals.Trude.CheckTrudeKO())
            {
                if (Globals.Trude.CheckIfTrudeIsInSameRoom())
                {
                    // Trude erstmal ausblenden, wenn sie im anderen Raum bereits K.O. war:
                    Globals.Trude.KickTrudeOutOfRoom();
                }
                else
                {
                    Globals.Trude.GetTrudeInRoom();
                }
                
                foreach (Door door in _doorList)
                {
                    /* check if player and door overlap for this we need to do:
                    * 1: use realScene to access correct door and correct world.position
                    * 2: transfer _doors Rectancle in same Coordinatespace as player
                    * 3: for this copy of r is needed to be modified without changing the original
                    */
                    Rectangle r = door.getBoundingBox();
                    Rectangle pr = Globals.Player.getWorldBBox();
                    bool isColliding = CollisonManager.CheckCollisionRectangle(r, pr);
                    if (isColliding)
                    {
                        Globals.SoundManager._environmentSoundEffects["door"].Play();
                        _game.ChangeScene(door);
                        break;
                    }
                }
            }
            else
            {
                Globals.Trude.SetToAttackMode();
            }
        }

        private void LevelUp()
        {
            Rectangle r = _gate.getBoundingBox();
            Rectangle re = new Rectangle(r.X - (int)Globals.World.position.X,
                           r.Y - (int)Globals.World.position.Y, r.Width, r.Height);
            Rectangle pr = Globals.Player.getBoundingBox();
            bool isColliding = re.Contains(pr.Center);
            if (isColliding && _doorList.Count <= Globals.Inventory.countOfCurrentKeys)
            {
                Globals.SoundManager._environmentSoundEffects["door"].Play();
                
                Globals.Inventory.countOfCurrentKeys = 0;
                _enterLevel = 120;
                CreateDoors();
                
                // Achievement-Variablen (bools und Zähler) fürs nächste Level resetten:
                Globals.AchievementsScene.StartInNewLevel();
                // Check 'Geschwindigkeit ist alles' Achievement:
                Globals.AchievementsScene.CheckGeschwindigkeitAfterLevelDone(base.secondsPerLevel);
                // Statistik erhöhen Level durchgespielt:
                Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.LevelFinished);
                // Statistik erhöhen Level durchgespielt:
                Globals.StatisticsScene.RaiseStatistic((float)base.secondsPerLevel, StatisticsScene.StatisticType.AvarageLevelTime);
                base.secondsPerLevel = 0; // 'base.' hier für die Lesbarkeit - ist aber scheinbar redundant
                
                levelFinished = true;
                Globals.SaveInGameData();
            }
            
        }

        public void AdjustLevel()
        {
            _tileManager = new TileManager(100);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            CreateWall(spriteBatch);
            // Zeichne den Boden
            DrawFloor(spriteBatch);
            // Zeichne die Türen
            foreach (var door in _doorList)
            {
                door.Draw(spriteBatch, Globals.World.position);
            }
            if (_enterLevel < 60) _gate.Draw(spriteBatch, Globals.World.position);
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);
            if (_enterLevel >= 60) _gate.Draw(spriteBatch, Globals.World.position);
        }
        
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(Globals.World.position.X / _floor.tileSize) - _floor.viewDistance;
            int endX = (int)(Globals.World.position.X / _floor.tileSize) + _floor.viewDistance;
            int startY = (int)(Globals.World.position.Y / _floor.tileSize) - _floor.viewDistance;
            int endY = (int)(Globals.World.position.Y / _floor.tileSize) + _floor.viewDistance;

            Color tileColor = Color.Green;

            // Zeichne sichtbare Tiles
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector2 tilePosition = new Vector2(x * _floor.tileSize - Globals.World.position.X,
                        y * _floor.tileSize - Globals.World.position.Y);
                    spriteBatch.Draw(_floor.tile, tilePosition, tileColor);
                }
            }

            // Zeichne grauen Boden
            for (int x = 0; x < Globals.Graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
            {
                for (int y = 0; y < Globals.Graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
                {
                    spriteBatch.Draw(_backgroundTexture, new Vector2(x - Globals.World.position.X, y - Globals.World.position.Y),
                        _floorColors[Globals.Level % 4]);
                }
            }
        }
        
    }
}
