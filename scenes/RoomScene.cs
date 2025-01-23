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
        private Pillar _pillar;
        private static Random _random = new Random();
        private int _numberOfPillars = 4;
        

        private const int _scale = 5;

        // dimensions of floor
        public static int _top = 0;
        public static int _bot = 600; // will be adjusted in draw
        public static int _left = 0;
        public static int _right = 1000; // will be adjusted in draw

        // private TileManager _tileManager;


        private Texture2D _background;
        private double savedCountdownTime = 60; // Speichert die verbleibende Zeit
        private static double countdownTime = 60;
        
        public RoomScene()
            : base()
        {
            EnemiesAreAllDead = false;
            AllItems = new List<Item>();
            _door = new Door(new Vector2(375, -19 * _scale));
            _background = Globals.Content.Load<Texture2D>("backgroundTile");
            _pillars = new List<Pillar>();

            for (int i = 0; i < _numberOfPillars; i++)
            {
                // make sure the new pillars are being created at unique locations.
                bool locationIsUnique;
                do
                {
                    _pillar = new Pillar(Globals.Content, new Vector2(0, 0), Globals.World);
                    //_pillar.InitializeRange(_top, _bot, _left, _right);
                    _pillar.RandomizePosition();

                    locationIsUnique = true;

                    foreach (var existingPillar in _pillars)
                    {
                        if (existingPillar._position == _pillar._position)
                        {
                            locationIsUnique = false;
                            break;
                        }
                    }
                }
                while(!locationIsUnique);
                
                _pillars.Add(_pillar);
            }
            

        }

        private void Inizialize(Door door)
        {
            TileManager = new TileManager(100);
            TileManager.Register(_pillar);
            int type = 0;
            Rectangle r = new Rectangle(_left, _top, _right - _left, _bot - _top);
            Enemies = new List<List<Enemy>>(door.army.Count); // number of enemies
            foreach (int x in door.army)
            {
                Enemies.Add(new List<Enemy>());
                for (int i = 0; i < x; i++)
                {
                    Enemy enemy = new Enemy( r, type, door.level, TileManager);
                    enemy.moveIfPossible(0, 0, Globals.World, TileManager);
                    Enemies[type].Add(enemy);
                }
                type++;
            }
            _allEnemyListsAreEnmty = false; // Die Liste der Enemies ist wieder gefüllt.
            {
                int x, y = 0;
                for (x = _left; x < _right; x += _background.Width * _scale) { }
                for (y = _top; y < _bot; y += _background.Height * _scale) { }
                _bot = y;
                _right = x;
            }
            makeWall(TileManager, _left - 1, _top, 1, _bot - _top);
            makeWall(TileManager, _right,    _top, 1, _bot - _top);
            makeWall(TileManager, _left, _top - 1, 375 - _left, 1);
            makeWall(TileManager, 375 + _door.getBoundingBox().Width, _top - 1, _right - (375 + _door.getBoundingBox().Width), 1);
            makeWall(TileManager, 375, -19  * _scale - 1, _door.getBoundingBox().Width, 1);
            makeWall(TileManager, _left, _bot    , _right - _left, 1);
            Globals.Player.moveIfPossible(0, 0, Globals.World, TileManager);

            foreach (var pillar in _pillars)
            {
                TileManager.Register(pillar);                
            }

        }

        private void makeWall(TileManager tileManager, int left, int top, int width, int height)
        {
            Wall w = new Wall();
            Rectangle wr = new Rectangle(left, top, width, height);
            w.currentBbox = wr;
            tileManager.Register(w);
        }

        public override void Update()
        {
            var mouseState = Mouse.GetState();
            var keyboardState = Keyboard.GetState();
            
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
                _bonusTime += Globals.CountdownTime;
                ResetTimer();
            }
            
            
            Rectangle bBox = Globals.Player.getWorldBBox();
            

            foreach (var enemyList in Enemies) foreach (var enemy in enemyList)
            {
                Rectangle r = new Rectangle(_left, _top, _right - _left, _bot - _top);
                enemy.Update();
            }
            
            // If all enemies are dead, open Chest (only do this until chest open - therefore first if tests):
            if (EnemiesAreAllDead){
                OpenChestAndSpillItems(); // Chest öffnen, weil alle enemy Listen leer sind.
            }

            // KEYBOARD
            Globals.Input.HandleKeyInput(keyboardState, Keys.C, HandleSpellCasting);
            Globals.Input.HandleKeyInput(keyboardState, Keys.O, OpenChestAndSpillItems);
            Globals.Input.HandleKeyInput(keyboardState, Keys.F, PickUpItemsAroundChest); // picking up& droppign Items of same Type
            
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            Globals.Input.HandleMouseInputWithRepeat(mouseState, InputHandler.MouseButton.Left, Attacking, 5f);
            if (mouseState.LeftButton == ButtonState.Released) Globals.Player.attacking = false;
                        
            // CHEST            
            // _chest.Update(Globals.World.position);
            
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
            _chest.OpenChest();
            AllItems.AddRange(_chest._itemsToDrop);
            _chest._itemsToDrop.Clear();
        }
        public void  PickUpItemsAroundChest()
        {
            foreach (var item in AllItems.ToList())
            {
                if (MathUtils.GetDistance(Globals.World.position + Globals.Player.position, item.ItemPosition) < 50)
                {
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
                    Console.WriteLine("No enemies in Range");
                }
            }

            return enemiesInRange;
        }

        public void AdjustRoom(LevelScene levelScene, Door door)
        {
            Vector2 v = levelScene.GetDoorPosition(door);
            Globals.World.position = v + _door.position;
            Inizialize(door);
            _chest = new Chest(Globals.Content, door.chestPosition, door.chestLoot, Globals.Inventory,
                Globals.StatisticsScene); // position and loot of chest as arguments
            // add more if rooms differ in more
        }

        public static Vector2 GetRandomPosition()
        {
            int randomX = _random.Next(_left, _right);
            int randomY = _random.Next(_top, _bot);
            return new Vector2(randomX, randomY);
        }

        private static void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            Console.WriteLine("Zeit ist abgelaufen");
        }
        
        // Spell Casting Logic
        public void HandleSpellCasting()
        {
            var currentCast = Globals.Inventory.CurrentCast;
            var enemiesInRange = this.GetEnemiesInRange(Globals.Player.position, currentCast._range);

            if (currentCast.CastType == CastType.None)
            {
                return; // No spell equipped or invalid spell
            }
            
            if (currentCast
                .canCast) // Checks if the cooldown time is up and the Cast is ready for use. -- coolDown is not implemented yet.
            {
                // --------- Logic Fire Cast --------------
                if (currentCast.CastType == CastType.Fire)
                {
                    ActiveExplosions.Add(new Explosion(FireExplosionTexture, Globals.Player.position, 96, 96, 32, 150f,
                        1.5f));
                    foreach (var enemyList in Enemies)
                    foreach (var enemy in new List<Enemy>(enemyList))
                    {
                        // if the enemies are in range, 
                        if (enemiesInRange.Contains(enemy))
                        {
                            currentCast.AttackFire(enemy);

                            // Enemies dying
                            if (currentCast.AttackFire(enemy) <= 0)
                            {
                                Console.WriteLine($"Enemy at {enemy.position} is dead");
                                enemyList.Remove(enemy);
                                TileManager.Unregister(enemy);
                                // Statistik Gegner getötet erhöhen:
                                Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                            }
                        }
                    }

                }

                // ------- Logic Ice Cast -------------------
                if (currentCast.CastType == CastType.Ice)
                {
                    foreach (var enemyList in Enemies)
                    foreach (var enemy in new List<Enemy>(enemyList))
                    {
                        if (enemiesInRange.Contains(enemy))
                        {
                            currentCast.AttackIce(enemy, 5);
                        }
                    }
                }
            }

        }

        // For Demo purpose only, remove after the switching between the Casts has been implemented.
        protected void DemoIceCast()
        {
            var enemiesInRange = this.GetEnemiesInRange(Globals.Player.position, 200); // range is the CastType.Ice --> _range
            foreach (var enemyList in Enemies)
            foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemiesInRange.Contains(enemy))
                {
                    enemy.Freeze(5);
                }
            }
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
            // Zeichne den Raum-Boden
            DrawFloor(spriteBatch);
            _door.Draw(spriteBatch, Globals.World.position);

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
            
            // Draw Pillar
            foreach (var pillar in _pillars)
            {
                pillar.Draw(spriteBatch);
            }

            if (Globals.CountdownTime > 0)
            {
                Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
                string timerText = ($"Timer: {Math.Ceiling(Globals.CountdownTime)} Sekunden");
                spriteBatch.DrawString(_font, timerText, new Vector2(360, 25), Color.Black);
                string bonusText = ($"Bonuszeit: {Math.Ceiling(_bonusTime)} Sekunden");
                spriteBatch.DrawString(_font, bonusText, new Vector2(345, 43), Color.Black);
            }
            else
            {
                Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
                string timerText = ($"Zeit ist abgelaufen!");
                spriteBatch.DrawString(_font, timerText, new Vector2(360, 25), Color.Black);
            }
        }

        // helper function for DrawFloor
        private void DrawPiece(SpriteBatch spriteBatch, Texture2D piece, int x, int y)
        {
            spriteBatch.Draw(piece,
                new Vector2(x, y) - Globals.World.position,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f);
        }

        // draws Floor and Walls
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            int x, y = 0;
            // draw floor
            for (x = _left; x < _right; x += _background.Width * _scale)
            {
                for (y = _top; y < _bot; y += _background.Height * _scale)
                {
                    DrawPiece(spriteBatch, _background, x, y);
                }
            }
            System.Diagnostics.Debug.Assert(_bot == y);
            System.Diagnostics.Debug.Assert(_right == x);
            // draw walls arround (_left,_top) ---- (x,_top)
            //                         |             |
            //                    (_left,y)    ---- (x,y)

            int wallWidth = 5 * _scale;
            int x0 = _left - wallWidth;
            int y0 = _top - wallWidth + _scale;
            int y01 = y0;
            DrawPiece(spriteBatch, UpLeft, x0, y0); // draw upper left edge
            DrawPiece(spriteBatch, UpRight, x, y0); // draw upper right edge
            for (y0 += UpLeft.Height * _scale; y0 < y - MidPiece.Height * _scale; y0 += MidPiece.Height * _scale)
            {
                DrawPiece(spriteBatch, MidPiece, x0, y0);
                DrawPiece(spriteBatch, MidPiece, x, y0);
            }

            DrawPiece(spriteBatch, SmallMidPiece, x0, y0);
            DrawPiece(spriteBatch, SmallMidPiece, x, y0);
            DrawPiece(spriteBatch, DownLeft, x0, y - _scale + wallWidth - DownLeft.Height * _scale);
            DrawPiece(spriteBatch, DownRight, x, y - _scale + wallWidth - DownLeft.Height * _scale);
            for (x0 += UpLeft.Width * _scale; x0 < x - Down.Width * _scale; x0 += Down.Width * _scale)
            {
                DrawPiece(spriteBatch, Down, x0, y);
                DrawPiece(spriteBatch, Up, x0, y01);
            }

            DrawPiece(spriteBatch, SmallDown, x - 2 * SmallDown.Width * _scale, y);
            DrawPiece(spriteBatch, SmallDown, x - SmallDown.Width * _scale, y);
            //DrawPiece(spriteBatch, _smallUp, x - 2 * _smallUp.Width * _scale, y01);
            DrawPiece(spriteBatch, SmallUp, x - SmallUp.Width * _scale, y01);
        }


    }
}
