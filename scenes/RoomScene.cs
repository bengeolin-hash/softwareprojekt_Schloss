using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Microsoft.Xna.Framework;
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

        public Chest Chest;
        private readonly Door _doorInRoom;
        public static  List<Pillar> _pillars; // Liste aller Säule im Raum.
        private static Random _random;
        private readonly int _numberOfPillars = 5;
        private readonly Statue _statue;

        
        private double _savedCountdownTime = 60; // Speichert die verbleibende Zeit
        private static readonly double CountdownTime = 60;
        private Book _book;
        
        // private TileManager _tileManager;
        private double savedCountdownTime = 60; // Speichert die verbleibende Zeit
        
        // dimensions of floor
        protected static int Left = 0;
        protected static int Top = 0;
        protected static int Bottom = 1200; // Raumhöhe
        protected static int Right = 1600;  // Raumweite
        
        WallManager _wallManager;
        
        public RoomScene()
        {
            Globals.World = new World(new(0,0));
            
            EnemiesAreAllDead = false;
            AllItems = new List<Item>();
            
            _doorInRoom = new Door(new Vector2(375, -19 * Scale), Globals.DofLastUsedDoor);
            RoomArea = new Rectangle(Left, Top, Right - Left,  Bottom - Top);

            
            _pillars = new List<Pillar>();
            _statue = new Statue(Globals.Content, Globals.World);
            _statue.RandomizePosition();
            _statue.LoadStatue();
            _book = new Book();
            _book.RandomizeBook();
            //countdownTime = Globals.CountdownTime;

            SpeechBubbles[4].AlreadyShown = true;
            CurrentSpeechBubble = SpeechBubbles[5];
        }

        private void Initialize(Door door)
        {
            CreatePillars();
            foreach (var pillar in _pillars)
            {
                Globals.TileManager.Register(pillar);
            }
            
            Globals.TileManager.Register(_statue);
            
            // Erschafft zufällig Gegner in dem Raum:
            for (int i = 0; i < Globals.Level; i++)
            {
                SpawnEnemy();
            }
            
            Globals.Player.MoveIfPossible(0, 0);
            
            CreateWalls();
            Globals.World.Position = new (_doorInRoom.position.X - Globals.Player.Position.X + _doorInRoom._doorRectangleOpen.Width / 2f * Scale  , _doorInRoom.position.Y - Globals.Player.Position.Y + _doorInRoom._doorRectangleOpen.Height / 2f * Scale);

        }

        // Gibt die ID dieses Raumes zurück, bzw. der Tür, die zu diesem Raum gehört:
        public int GetRoomId()
        {
            return _doorInRoom.GetRoomID();
        }
        
        void SpawnEnemy()
        {
            _random = new Random();
            var enemyType = _random.Next(3); // Gibt Wert kleiner als maxValue zurück (deswegen hier 3).
            enemyType = 0;
            
            Enemy enemy = enemyType switch
            {
                0 => new Waechter(RoomArea),
                1 => new Schuetze(RoomArea),
                2 => new Herold(RoomArea),
                3 => new Schurke(RoomArea)
            };

            foreach (var pillar in _pillars)
            {
                if (CollisonManager.CheckCollisionRectangle(pillar.CurrentBbox, enemy.CurrentBbox))
                {
                    SpawnEnemy();
                    Console.WriteLine("Enemy spawned in pillar, trying again...");
                    return;
                }
                else
                {
                    ListOfEnemies.Add(enemy);
                }
            }
        }

        public List<Pillar> ReturnListOfPillars()
        {
            return _pillars;
        }
        
        public override void Update()
        {
            Globals.CountdownTime -= Globals.GameTime.ElapsedGameTime.TotalSeconds;

            if (BonusTime > 0 && Globals.CountdownTime <= 0)
            {
                Globals.CountdownTime += BonusTime;
                BonusTime = 0;
            }
            
            HandleSpeechBubbleUpdates();
            UpdateEnemies();
            HandlePlayerActions();
            UpdateStatue();
            HandlePuzzle();
            base.Update();
            
            _book.Update();
        }

        private void CreateWalls()
        {
            _wallManager = new WallManager(Scale, Top, Bottom, Left, Right);
            
            _wallManager.MakeWall(Left - 1, Top, 1, Bottom - Top);
            _wallManager.MakeWall(Right,    Top, 1, Bottom - Top);
            _wallManager.MakeWall(Left, Top - 1, 375 - Left, 1);
            _wallManager.MakeWall(375 + _doorInRoom.getBoundingBox().Width, Top - 1, Right - (375 + _doorInRoom.getBoundingBox().Width), 1);
            _wallManager.MakeWall(375, -19  * Scale - 1, _doorInRoom.getBoundingBox().Width, 1);
            _wallManager.MakeWall(Left, Bottom    , Right - Left, 1);
        }
        
        private void CreatePillars()
        {
            for (int i = 0; i < _numberOfPillars; i++)
            {
                // make sure the new pillars are being created at unique locations.
                bool locationIsUnique;
                Pillar pillar = new Pillar(Globals.Content);
                do
                {
                    //_pillar.InitializeRange(_top, _bot, _left, _right);
                    pillar.RandomizePosition();

                    locationIsUnique = true;

                    foreach (var existingPillar in _pillars)
                    {
                        if (existingPillar.Position == pillar.Position)
                        {
                            locationIsUnique = false;
                            break;
                        }
                    }
                }
                while(!locationIsUnique);
                
                _pillars.Add(pillar);
            }
        }

        private void HandlePuzzle()
        {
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
                //Globals.LevelScene.AdjustLevel();
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                Globals.InGameScene = Globals.LevelScene;
                //BonusTime += Globals.CountdownTime;
                ResetTimer();
            }
        }

        private void UpdateEnemies()
        {
            foreach (var enemy in ListOfEnemies.ToList())
            {
                enemy.Update();

                if (enemy.IsDead)
                {
                    ListOfEnemies.Remove(enemy);
                    Globals.TileManager.Unregister(enemy);
                }
            }
        }

        private void HandlePlayerActions()
        {
            var mouseState = Mouse.GetState();
            var keyboardState = Keyboard.GetState();
            
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Truhe öffnen"], OpenChest);
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Item aufheben"], PickUpItems); // picking up& droppign Items of same Type
        }
        
        private void UpdateStatue()
        {
            _statue.Update();
        }

        private void HandleSpeechBubbleUpdates()
        {
            if (EnemiesAreAllDead && !SpeechBubbles[6].AlreadyShown)
            {
                SpeechBubbles[5].AlreadyShown = true;
                CurrentSpeechBubble = SpeechBubbles[6];
            }

            if (IsEnemyInRange(MinimumDistanceToPickUpItem, Chest.ChestRectangle) && EnemiesAreAllDead)
            {
                if (!SpeechBubbles[7].AlreadyShown)
                {
                    SpeechBubbles[6].AlreadyShown = true;
                    CurrentSpeechBubble = SpeechBubbles[7];
                }
            }

            if (IsEnemyInRange(MinimumDistanceToPickUpItem + 50, _statue.CurrentBbox))
            {
                if (!SpeechBubbles[16].AlreadyShown)
                {
                    CurrentSpeechBubble = SpeechBubbles[16];
                }
            }

            if (_statue.IsBroken)
            {
                SpeechBubbles[16].AlreadyShown = true;
            }
        }

        private void OpenChest()
        {
            if (EnemiesAreAllDead && IsEnemyInRange(MinimumDistanceToPickUpItem, Chest.ChestRectangle))
            {
                Chest.OpenChest();
                Globals.ChangeValueOfRoomId(Globals.DofLastUsedDoor, 0, 1);
                Console.WriteLine($"Neuer Eintrag für die Truhe für Room-ID {Globals.DofLastUsedDoor}.");
                AllItems.AddRange(Chest.ItemsToDrop);
                Chest.ItemsToDrop.Clear();
                
                if (!SpeechBubbles[9].AlreadyShown)
                {
                    SpeechBubbles[7].AlreadyShown = true;
                    CurrentSpeechBubble = SpeechBubbles[9];
                }
            }
        }

        private void  PickUpItems()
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
                    
                    if (item is Weapon weapon)
                    {
                        if (Globals.Inventory.CurrentWeapon.WeaponType != WeaponType.None)
                        {
                            Globals.Inventory.CurrentWeapon.ItemPosition = item.ItemPosition;
                            // AllItems.Add(Globals.Inventory.CurrentWeapon);
                            AllItems.Add(new Weapon(Globals.Inventory.CurrentWeapon.WeaponType, new System.Numerics.Vector2(Globals.Player.Position.X + Globals.World.Position.X, Globals.Player.Position.Y + Globals.World.Position.Y), Globals.Inventory.CurrentWeapon.ItemType, Globals.Inventory.CurrentWeapon.weaponGradeOfThisWeapon));
                            Console.WriteLine($"{Globals.Inventory.CurrentWeapon.WeaponType} wieder auf den Boden gelegt.");
                        }

                        Globals.Inventory.PickUpItem(weapon: weapon);
                    }

                    if (item is Cast cast)
                    {
                        if (Globals.Inventory.CurrentCast.CastType != CastType.None)
                        {
                            Globals.Inventory.CurrentCast.ItemPosition = cast.ItemPosition;
                            // AllItems.Add(Globals.Inventory.CurrentCast);
                            AllItems.Add(new Cast(Globals.Inventory.CurrentCast.CastType, new System.Numerics.Vector2(Globals.Player.Position.X + 20 + Globals.World.Position.X, Globals.Player.Position.Y + 20 + Globals.World.Position.Y), Globals.Inventory.CurrentPotion.ItemType));
                        }

                        Globals.Inventory.PickUpItem(cast: cast);
                    }

                    if (item is Potion potion)
                    {
                        if (Globals.Inventory.CurrentPotion.PotionType != PotionType.None)
                        {
                            Globals.Inventory.CurrentPotion.ItemPosition = potion.ItemPosition;
                            // AllItems.Add(Globals.Inventory.CurrentPotion);
                            AllItems.Add(new Potion(Globals.Inventory.CurrentPotion.PotionType, new System.Numerics.Vector2(Globals.Player.Position.X - 20 + Globals.World.Position.X, Globals.Player.Position.Y - 20 + Globals.World.Position.Y), Globals.Inventory.CurrentCast.ItemType));
                        }

                        Globals.Inventory.PickUpItem(potion: potion);
                    }
                    
                    // Das Item, was jetzt auf dem Boden lag, wird aus der Liste genommen:
                    AllItems.Remove(item);
                }
            }
        }
        
        public List<Enemy> GetEnemiesInRange(Vector2 playerPosition, float range)
        {
            return ListOfEnemies
                .Where(enemy => MathUtils.GetDistance(enemy.Position, playerPosition + Globals.World.Position) <= range)
                .ToList();
        }

        public void AdjustRoom(LevelScene levelScene, Door door)
        {
            Vector2 v = _doorInRoom.getBoundingBox().Center.ToVector2();
            Globals.World.Position = v - Globals.Player.GetBoundingBox().Center.ToVector2();
            Initialize(door);
            Chest = new Chest(Globals.Content, door.chestPosition, door.chestLoot, Globals.Inventory,
                Globals.StatisticsScene); // position and loot of chest as arguments
            // add more if rooms differ in more
        }

        public Vector2 GetRandomPosition()
        {
            _random = new Random();

            if (Left >= Right || Top >= Bottom)
            {
                throw new InvalidOperationException("Invalid room bounds: ensure Left < Right and Top < Bottom.");
            }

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
            base.ChangeScene();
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
            Rectangle r = _doorInRoom.getBoundingBox();
            Rectangle pr = Globals.Player.GetWorldBBox();
            bool isColliding = CollisonManager.CheckCollisionRectangle(r, pr);
            if (isColliding)
            {
                Globals.SoundManager.EnvironmentSoundEffects["door"].Play();
                ChangeScene(_doorInRoom);
                //_savedCountdownTime = CountdownTime; // Speichert den aktuellen Timer-Stand
                //BonusTime = Globals.CountdownTime;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _wallManager.DrawWalls(Left, Top, Right, Bottom);
            _wallManager.DrawFloor();
            _doorInRoom.Draw(spriteBatch, Globals.World.Position);
            
            // Draw Pillar
            foreach (var pillar in _pillars)
            {
                pillar.Draw(spriteBatch);
            }
            
            // Draw Statue
            _statue.Draw(Globals.SpriteBatch);
            
            _book.Draw(Globals.SpriteBatch);

            // draw Enemies
            foreach (var enemy in ListOfEnemies.ToList())
            {
                enemy.Draw();
            }

            // Draw Chest and all Items it dropped
            Chest.Draw(spriteBatch, Globals.World.Position);
            

            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);
            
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
