using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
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

        public Chest _chest;
        private Door _door;
        private bool _allEnemyListsAreEnmty = false; // Ob es noch Gegener in den Unterlisten von _enemies gibt oder nicht.
        private List<Pillar> _pillars; // Liste aller Säule im Raum.
        private static Random _random = new Random();
        private int _numberOfPillars = 4;
        private Statue _statue;
        private Book _book;
        
        // private TileManager _tileManager;
        private double savedCountdownTime = 60; // Speichert die verbleibende Zeit
        private static double countdownTime = 60;
        
        WallManager _wallManager;
        
        public RoomScene()
            : base()
        {
            Globals.World = new World(new(0,0));
            
            EnemiesAreAllDead = false;
            AllItems = new List<Item>();
            _door = new Door(new Vector2(375, -19 * Scale));
            _pillars = new List<Pillar>();
            _statue = new Statue(Globals.Content, Globals.World);
            _statue.RandomizePosition();
            _statue.LoadStatue();
            _book = new Book(Globals.Content, Globals.World);
            _book.RandomizeBook();
            _book.SpawnBook();
            

            for (int i = 0; i < _numberOfPillars; i++)
            {
                // make sure the new pillars are being created at unique locations.
                bool locationIsUnique;
                Pillar pillar = new Pillar(Globals.Content, new Vector2(0, 0), Globals.World);
                do
                {
                    //_pillar.InitializeRange(_top, _bot, _left, _right);
                    pillar.RandomizePosition();

                    locationIsUnique = true;

                    foreach (var existingPillar in _pillars)
                    {
                        if (existingPillar._position == pillar._position)
                        {
                            locationIsUnique = false;
                            break;
                        }
                    }
                }
                while(!locationIsUnique);
                
                _pillars.Add(pillar);
            }

            SpeechBubbles[4].AlreadyShown = true;
            CurrentSpeechBubble = SpeechBubbles[5];
        }

        private void Initialize(Door door)
        {
            Globals.TileManager = new TileManager(100);
            foreach (var pillar in _pillars)
            {
                Globals.TileManager.Register(pillar);
            }
            
            var background =  Globals.Content.Load<Texture2D>("backgroundTile");

            
            Globals.TileManager.Register(_statue);
            int type = 0;
            Rectangle r = new Rectangle(Left, Top, Right - Left, Bottom - Top);
            Enemies = new List<List<Enemy>>(door.army.Count); // number of enemies
            foreach (int x in door.army)
            {
                Enemies.Add(new List<Enemy>());
                for (int i = 0; i < x; i++)
                {
                    Enemy enemy = new Enemy( r, type, door.level);
                    enemy.moveIfPossible(0, 0, Globals.World, Globals.TileManager);
                    Enemies[type].Add(enemy);
                }
                type++;
            }
            _allEnemyListsAreEnmty = false; // Die Liste der Enemies ist wieder gefüllt.
            {
                int x, y = 0;
                for (x = Left; x < Right; x += background.Width * Scale) { }
                for (y = Top; y < Bottom; y += background.Height * Scale) { }
                Bottom = y;
                Right = x;
            }
            _wallManager = new WallManager(Scale, Top, Bottom, Left, Right);
            
            _wallManager.MakeWall(Left - 1, Top, 1, Bottom - Top);
            _wallManager.MakeWall(Right,    Top, 1, Bottom - Top);
            _wallManager.MakeWall(Left, Top - 1, 375 - Left, 1);
            _wallManager.MakeWall(375 + _door.getBoundingBox().Width, Top - 1, Right - (375 + _door.getBoundingBox().Width), 1);
            _wallManager.MakeWall(375, -19  * Scale - 1, _door.getBoundingBox().Width, 1);
            _wallManager.MakeWall(Left, Bottom    , Right - Left, 1);
            Globals.Player.moveIfPossible(0, 0, Globals.World, Globals.TileManager);
            
            
        }
        
        public override void Update()
        {
            var mouseState = Mouse.GetState();
            var keyboardState = Keyboard.GetState();

            if (EnemiesAreAllDead && !SpeechBubbles[6].AlreadyShown)
            {
                SpeechBubbles[5].AlreadyShown = true;
                CurrentSpeechBubble = SpeechBubbles[6];
            }
            
            // Trigger puzzles if the timer in room scene ends.
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM && Globals.CountdownTime <= 0)
            {
                // Achievement Lichtgeschwindigkeit jetzt nicht mehr in dieser Ebene möglich:
                Globals.AchievementsScene.SetLichtgeschwZeitWarAbgelaufen();
                
                // Go To Puzzle Scene:
                Globals.CurrentlyActiveScene.activeScene = Scenes.PUZZLE;
            }
            
            // If puzzle is solved, switch to level scene.
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.PUZZLE && Globals.PuzzleScene.PuzzleIsSolved)
            {
                Globals.LevelScene.AdjustLevel();
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                Globals.InGameScene = Globals.LevelScene;
                BonusTime += Globals.CountdownTime;
                ResetTimer();
            }
            
            Rectangle roomArea = new Rectangle(Left, Top, Right - Left, Bottom - Top);
            foreach (var enemyList in Enemies) foreach (var enemy in enemyList)
            {
                enemy.Update(Globals.TileManager, roomArea);
            }

            // KEYBOARD
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Item aufheben"], PickUpItemsAroundChest); // picking up& droppign Items of same Type

            
            if (IsEnemyInRange(MinimumDistanceToPickUpItem, _chest.ChestRectangle) && EnemiesAreAllDead)
            {
                if (!SpeechBubbles[7].AlreadyShown)
                {
                    SpeechBubbles[6].AlreadyShown = true;
                    CurrentSpeechBubble = SpeechBubbles[7];
                }
            }
            
            if (IsEnemyInRange(MinimumDistanceToPickUpItem + 50, _statue.currentBbox))
            {
                if (!SpeechBubbles[16].AlreadyShown)
                {
                    CurrentSpeechBubble = SpeechBubbles[16];
                }
            }

            if (_statue._isBroken)
            {
                SpeechBubbles[16].AlreadyShown = true;
            }
            
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Truhe öffnen"], OpenChestAndSpillItems);

            
            if (mouseState.LeftButton == ButtonState.Released) Globals.Player.attacking = false;
                        
            // CHEST            
            // _chest.Update(Globals.World.position);
            
            //Statue
            _statue.Update(Globals.GameTime);
            
            // BASE-FUNCTION
            base.Update();
        }
        public void RemoveDeadEnemies()
        {
            foreach (var enemyList in Enemies)
            foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemy.WillBeKilledNextUpdate)
                {
                    enemyList.Remove(enemy);
                    // Statistik Gegner getötet erhöhen:
                    Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                }
            }
            

        }
        
        
        public void OpenChestAndSpillItems()
        {
            if (EnemiesAreAllDead && IsEnemyInRange(MinimumDistanceToPickUpItem, _chest.ChestRectangle))
            {
                _chest.OpenChest();
                AllItems.AddRange(_chest.ItemsToDrop);
                _chest.ItemsToDrop.Clear();
                
                if (!SpeechBubbles[9].AlreadyShown)
                {
                    SpeechBubbles[7].AlreadyShown = true;
                    CurrentSpeechBubble = SpeechBubbles[9];
                }
            }
        }
        
        public void  PickUpItemsAroundChest()
        {
            foreach (var item in AllItems.ToList())
            {
                if (IsEnemyInRange(MinimumDistanceToPickUpItem, item.ItemRectangle))
                {
                    if (!SpeechBubbles[10].AlreadyShown)
                    {
                        SpeechBubbles[9].AlreadyShown = true;
                        CurrentSpeechBubble = SpeechBubbles[10];
                    }
                    
                    AllItems.Remove(item);

                    if (item is Weapon weapon)
                    {
                        if (Globals.Inventory.CurrentWeapon.WeaponType != WeaponType.None)
                        {
                            Globals.Inventory.CurrentWeapon.ItemPosition = item.ItemPosition;
                            AllItems.Add(Globals.Inventory.CurrentWeapon);
                        }

                        Globals.Inventory.PickUpItem(weapon: weapon);
                    }

                    if (item is Cast cast)
                    {
                        if (Globals.Inventory.CurrentCast.CastType != CastType.None)
                        {
                            Globals.Inventory.CurrentCast.ItemPosition = cast.ItemPosition;
                            AllItems.Add(Globals.Inventory.CurrentCast);
                        }

                        Globals.Inventory.PickUpItem(cast: cast);
                    }

                    if (item is Potion potion)
                    {
                        if (Globals.Inventory.CurrentPotion.PotionType != PotionType.None)
                        {
                            Globals.Inventory.CurrentPotion.ItemPosition = potion.ItemPosition;
                            AllItems.Add(Globals.Inventory.CurrentPotion);
                        }

                        Globals.Inventory.PickUpItem(potion: potion);
                    }
                }
            }
        }

        // getter for countdown time. Used to trigger puzzle scene in the game class.
        public double GetCountDownTime()
        {
            return countdownTime;
        }

        public List<Enemy> GetEnemiesInRange(Vector2 playerPosition, float range)
        {
            List<Enemy> enemiesInRange = new List<Enemy>();

            foreach (var enemyList in Enemies)
            foreach (var enemy in enemyList)
            {
                float distance = MathUtils.GetDistance(enemy.position, playerPosition + Globals.World.position);
                if (distance <= range)
                {
                    enemiesInRange.Add(enemy);
                    //Console.WriteLine($"distance: {distance}, range: {range}");
                }
                else
                {
                    // Console.WriteLine("No enemies in Range");
                }
            }

            return enemiesInRange;
        }

        public void AdjustRoom(LevelScene levelScene, Door door)
        {
            Vector2 v = levelScene.GetDoorPosition(door);
            Globals.World.position = v + _door.position;
            Initialize(door);
            _chest = new Chest(Globals.Content, door.chestPosition, door.chestLoot, Globals.Inventory,
                Globals.StatisticsScene); // position and loot of chest as arguments
            // add more if rooms differ in more
        }

        public Vector2 GetRandomPosition()
        {
            int randomX = _random.Next(Left, Right);
            int randomY = _random.Next(Top, Bottom);
            return new Vector2(randomX, randomY);
        }

        public Vector2 GetRoomSize()
        {
            // Gibt die Größe des Raumes zurück.
            return new Vector2(Right, Bottom);
        }

        private static void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            Console.WriteLine("Zeit ist abgelaufen");
        }
        
        
        protected override void ChangeScene()
        {
            // Trude wird erstmal im anderenRaum ausgeschaltet, wenn man den Raum verlässt, während sie K.O. ist:
            if (Globals.Trude.CheckTrudeKO() && Globals.Trude.CheckIfTrudeIsInSameRoom())
            {
                Globals.Trude.ToggleIfTrudeIsWherePlayerIs();
            }

            /* check if player and door overlap for this we need to do:
             * 1: use realScene to access correct door and correct world.position
             * 2: transfer _doors Rectancle in same Coordinatespace as player
             * 3: for this copy of r is needed to be modified without changing the original
             */
            Rectangle r = _door.getBoundingBox();
            Rectangle pr = Globals.Player.getWorldBBox();
            bool isColliding = CollisonManager.CheckCollisionRectangle(r, pr);
            if (isColliding)
            {
                Globals.SoundManager._environmentSoundEffects["door"].Play();
                ChangeScene(_door);
                savedCountdownTime = countdownTime; // Speichert den aktuellen Timer-Stand
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _wallManager.DrawWalls(Left, Top, Right, Bottom);
            _wallManager.DrawFloor();
            _door.Draw(spriteBatch, Globals.World.position);
            
            // Draw Pillar
            foreach (var pillar in _pillars)
            {
                pillar.Draw(spriteBatch);
            }
            
            // Draw Statue
            _statue.Draw(Globals.SpriteBatch);
            
            _book.Draw(Globals.SpriteBatch);

            // draw Enemies
            foreach (var enemyList in Enemies)
            foreach (var enemy in enemyList)
            {
                enemy.Draw(spriteBatch, Globals.World.position);
            }

            // Draw Chest and all Items it dropped
            _chest.Draw(spriteBatch, Globals.World.position);
            

            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);

            // Draw Explosions
            foreach (var explosion in ActiveExplosions)
            {
                explosion.Draw(spriteBatch);
            }

            if (Globals.CountdownTime > 0)
            {
                Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                spriteBatch.Draw(BannerTexture, bannerPosition, Color.White);
                string timerText = ($"Timer: {Math.Ceiling(Globals.CountdownTime)} Sekunden");
                spriteBatch.DrawString(Font, timerText, new Vector2(360, 25), Color.Black);
                string bonusText = ($"Bonuszeit: {Math.Ceiling(BonusTime)} Sekunden");
                spriteBatch.DrawString(Font, bonusText, new Vector2(345, 43), Color.Black);
            }
            else
            {
                Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                spriteBatch.Draw(BannerTexture, bannerPosition, Color.White);
                string timerText = ($"Zeit ist abgelaufen!");
                spriteBatch.DrawString(Font, timerText, new Vector2(360, 25), Color.Black);
            }
        }
        
        

    }
}
