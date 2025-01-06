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
        public bool EnemysAreAllDead;
        private  List<List<Enemy>> _enemies; // list of lists of all enemy objects
        private Chest _chest;
        private Door _door;
        private Game1 _game;
        private List<Item> _allItems; // In dieser Liste sind alle Items, die im Raum liegen.
        private List<Explosion> _activeExplosions;  // In der Liste sind alle active Explosions, die im Raum passier (wichtig für Class Cast).

        private const int _scale = 5;
        // dimensions of floor
        private int _top = 0;
        private int _bot = 600;     // will be adjusted in draw
        private int _left = 0;
        private int _right = 1000;   // will be adjusted in draw

        ContentManager _content;
        private TileManager _tileManager;

        private Texture2D _background;
        private double savedCountdownTime = 60; // Speichert die verbleibende Zeit
        private static double countdownTime = 60;

        private Texture2D circleTexture;

        private Texture2D fireExplosionTexture;

        private bool attacking = false;

        private StatisticsScene _statistics;


        public RoomScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude, StatisticsScene statisticsScene)
            : base(content, graphics, mainMenuScene, inventory, player, trude, statisticsScene)
        {
            _game = game;
            _content = content;
            _inventory = inventory;
            _statistics = statisticsScene;
            
            EnemysAreAllDead = false;
            _allItems = new List<Item>();
            _door = new Door(content, new Vector2(375, -19 * _scale));
            _background  = content.Load<Texture2D>("backgroundTile");
            _soundManager = new SoundManager(content);
            _activeExplosions = [];

            circleTexture = CreateCircle((int)100, Color.Red, graphics.GraphicsDevice);
            fireExplosionTexture = content.Load<Texture2D>("FireCastExplosion_96x96");
        }

        private void Inizialize(Door door) {
            _tileManager = new TileManager(100);
            int type = 0;
            Rectangle r = new Rectangle(_left, _top, _right - _left, _bot - _top);
            _enemies = new List<List<Enemy>>(door.army.Count); // number of enemies
            foreach (int x in door.army)
            {
                _enemies.Add(new List<Enemy>());
                for (int i = 0; i < x; i++)
                {
                    Enemy enemy = new Enemy(_content, _graphics, r, type, door.level);
                    enemy.moveIfPossible(0, 0, _world, _tileManager);
                    _enemies[type].Add(enemy);
                }
                type++;
            }
            {
                int x, y = 0;
                for (x = _left; x < _right; x += _background.Width * _scale) { }
                for (y = _top; y < _bot; y += _background.Height * _scale) { }
                _bot = y;
                _right = x;
            }
            makeWall(_tileManager, _left - 1, _top, 1, _bot - _top);
            makeWall(_tileManager, _right,    _top, 1, _bot - _top);
            makeWall(_tileManager, _left, _top - 1, 375 - _left, 1);
            makeWall(_tileManager, 375 + _door.getBoundingBox().Width, _top - 1, _right - (375 + _door.getBoundingBox().Width), 1);
            makeWall(_tileManager, 375, -19  * _scale - 1, _door.getBoundingBox().Width, 1);
            makeWall(_tileManager, _left, _bot    , _right - _left, 1);
            _player.moveIfPossible(0, 0, _world, _tileManager);
        }

        private void makeWall(TileManager tileManager, int left, int top, int width, int height)
        {
            Wall w = new Wall();
            Rectangle wr = new Rectangle(left, top, width, height);
            w.currentBbox = wr;
            tileManager.Register(w);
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
            
            
            // Hier sind die Tastaturbelegungen:
            MouseState mouseState = Mouse.GetState();
            var keyboardState = Keyboard.GetState();
            Rectangle bBox = _player.getWorldBBox(_world);
            
            // Bewegung des Spielers basierend auf Eingabe
            if (keyboardState.IsKeyDown(Keys.W)) _player.moveIfPossible(0, -3, _world, _tileManager);
            if (keyboardState.IsKeyDown(Keys.S)) _player.moveIfPossible(0, 3, _world, _tileManager);
            if (keyboardState.IsKeyDown(Keys.A)) _player.moveIfPossible(-3, 0, _world, _tileManager);
            if (keyboardState.IsKeyDown(Keys.D)) _player.moveIfPossible(3, 0, _world, _tileManager);

            // Wenn Taste 'O' Gedrückt, können wir die Truhe öffnen
            HandleKeyInput(keyboardState, Keys.O, () => {
                _chest.OpenChest();
                _allItems.AddRange(_chest._itemsToDrop);
                _chest._itemsToDrop.Clear();
            });
            
            
            HandleKeyInput(keyboardState, Keys.F, () =>
            {
                foreach (var item in _allItems.ToList())
                {
                    if (MathUtils.GetDistance(_world.position + _player.position, item.ItemPosition) < 50)
                    {
                        _allItems.Remove(item);

                        if (item is Weapon weapon)
                        {
                            if (_inventory.CurrentWeapon.WeaponType != WeaponType.None)
                            {
                                _inventory.CurrentWeapon.ItemPosition = item.ItemPosition;
                                _allItems.Add(_inventory.CurrentWeapon);
                            }
                            _inventory.PickUpItem(weapon: weapon);
                        }

                        if (item is Cast cast)
                        {
                            if (_inventory.CurrentCast.CastType != CastType.None)
                            {
                                _inventory.CurrentCast.ItemPosition = cast.ItemPosition;
                                _allItems.Add(_inventory.CurrentCast);
                            }
                            _inventory.PickUpItem(cast: cast);
                        }

                        if (item is Potion potion)
                        {
                            if (_inventory.CurrentPotion.PotionType != PotionType.None)
                            {
                                _inventory.CurrentPotion.ItemPosition = potion.ItemPosition;
                                _allItems.Add(_inventory.CurrentPotion);
                            }
                            _inventory.PickUpItem(potion: potion);
                        }
                    }
                }
            });

            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            HandleMouseInputWithRepeat(mouseState, MouseButton.Left, Attacking, 0.3f, gameTime);
            if (mouseState.LeftButton == ButtonState.Released)
            {
                _player.attacking = false;
            }
            
            // Taste C drücken, um Zauber zu werfen
            HandleKeyInput(keyboardState, Keys.C, HandleSpellCasting);
            
            //Taste I drücken, für Ice Zauber Demo
            HandleKeyInput(keyboardState, Keys.I, DemoIceCast);
            
            // Taste H drücken, um Potion zu verwenden (zuerst nur Healing)
            HandleKeyInput(keyboardState, Keys.H, HandlePotionCasting);

            // Update Enemies:
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                enemy.Update(gameTime, _world, _tileManager);
                
                // Enemy erleidet Schaden, wenn Geist ihm zu nahe kommt:
                foreach (var ghost in ghostsInList)
                {
                    float distToGhost = MathUtils.GetDistance(enemy.position, ghost.GhostsPositon());
                    if (distToGhost <= 30)
                    {
                        enemy.lifePoints -= ghost.GetDamageValue();
                        // Statistik Schaden gemacht erhöhen:
                        _statistics.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                        if (enemy.lifePoints <= 0)
                        {
                            enemy.WillBeKilledNextUpdate = true;
                        }
                    }
                }
            }
            
            // Remove all Enemies that are marked as 'WillBeKilledNextUpdate':
            foreach (var enemyList in _enemies)
            foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemy.WillBeKilledNextUpdate)
                {
                    enemyList.Remove(enemy);
                    // Statistik Gegner getötet erhöhen:
                    _statistics.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                }
            }

            // Update Chest            
            // _chest.Update(_world.position);
            base.Update(gameTime, soundManager);
            
            
            // Update all Explosions in Room 
            for (int i = _activeExplosions.Count - 1; i >= 0; i--)
            {
                _activeExplosions[i].Update(gameTime);
                if (_activeExplosions[i].IsFinished)
                {
                    _activeExplosions.RemoveAt(i);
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
            
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                float distance = MathUtils.GetDistance(enemy.position, playerPosition + _world.position);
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
            _world.position = v + _door.position;
            Inizialize(door);
            _chest = new Chest(_content, door.chestPosition, door.chestLoot, _inventory, _statistics);   // position and loot of chest as arguments
            // add more if rooms differ in more
        }

        private static void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            Console.WriteLine("Zeit ist abgelaufen");
        }

        void Attacking()
        {
            _player.attacking = true;

            _inventory.CurrentWeapon.Attack(_player.attacking);

            // Logic for attacking Trude specifically:
            var distanceToTrude = MathUtils.GetDistance(_trude.GetPosition(), _world.position + _player.position);
            if (distanceToTrude <= _inventory.CurrentWeapon._range)
            {
                Console.WriteLine("Trude in Range of Weapon.");
                // play correct sound
                _soundManager.PlaySound(_soundManager._weaponSoundEffects[_inventory.CurrentWeapon.WeaponType]);
                if (_trude.lifePoints > 0)
                {
                    _trude.lifePoints -= _inventory.CurrentWeapon._damage;
                    // Statistik Schaden gemacht erhöhen:
                    _statistics.RaiseStatistic(_inventory.CurrentWeapon._damage, StatisticsScene.StatisticType.DmgDone);
                }
                else
                {
                    _trude.lifePoints = 0;  // Trude auf K.O. setzen
                }
            }
            
            foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                // Logic for attacking the enemy
                var distance = MathUtils.GetDistance(enemy.position, _world.position +_player.position);
                if (distance <= _inventory.CurrentWeapon._range)
                {
                    // play correct sound
                    _soundManager.PlaySound(_soundManager._weaponSoundEffects[_inventory.CurrentWeapon.WeaponType]);
                    if (enemy.lifePoints > 0)
                    {
                        enemy.lifePoints -= _inventory.CurrentWeapon._damage;
                        // Statistik Schaden gemacht erhöhen:
                        _statistics.RaiseStatistic(_inventory.CurrentWeapon._damage, StatisticsScene.StatisticType.DmgDone);
                    }
                    else
                    {
                        enemyList.Remove(enemy);
                        _tileManager.Unregister(enemy);
                        // Statistik Gegner getötet erhöhen:
                        _statistics.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                        // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
                        if (_enemies.Count <= 0)
                        {
                            EnemysAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
                            _chest.ChestOpened = true;
                        }
                    }
                }
            }
        }
        
        
        // Spell Casting Logic
        public void HandleSpellCasting()
        {
            var currentCast = _inventory.CurrentCast;
            var enemiesInRange = this.GetEnemiesInRange(_player.position, currentCast._range);
            
            if (currentCast.CastType == CastType.None)
            {
                return; // No spell equipped or invalid spell
            }

            // TODO: Implement CoolDown
            if (currentCast.canCast)    // Checks if the cooldown time is up and the Cast is ready for use. -- coolDown is not implemented yet.
            {   
                // --------- Logic Fire Cast --------------
                if (currentCast.CastType == CastType.Fire)
                {
                    _activeExplosions.Add(new Explosion(fireExplosionTexture, _player.position, 96, 96, 32, 150f, 1.5f));
                    foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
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
                                _tileManager.Unregister(enemy);
                                // Statistik Gegner getötet erhöhen:
                                _statistics.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                            }    
                        }
                    }
                    
                }
                
                // ------- Logic Ice Cast -------------------
                if (currentCast.CastType == CastType.Ice)
                {
                    foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
                    {
                        if (enemiesInRange.Contains(enemy))
                        { 
                            currentCast.AttackIce(enemy, 5);
                        }
                    }
                }
                
                // ------- Logic Ghost Cast -------------------
                if (currentCast.CastType == CastType.Ghost)
                {
                    CreateGhost();
                }
            }
            
        }
        
        // For Demo purpose only, remove after the switching between the Casts has been implemented.
        protected void DemoIceCast()
        {
            var enemiesInRange = this.GetEnemiesInRange(_player.position, 200); // range is the CastType.Ice --> _range
            foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemiesInRange.Contains(enemy))
                { 
                    enemy.Freeze(5);
                }
            }
        }

        public void HandlePotionCasting()
        {
            var currentPotion = _inventory.CurrentPotion;
            
            if (currentPotion == null || currentPotion.PotionType == PotionType.None)
            {
                return; // No spell equipped or invalid spell
            }
            
            if (currentPotion.PotionType == PotionType.Healing)
            {
                currentPotion.UseHealing(_player);
            }
        }

        protected override void ChangeScene()
        {
            // Trude wird erstmal im anderenRaum ausgeschaltet, wenn man den Raum verlässt, während sie K.O. ist:
            if (_trude.CheckTrudeKO() && _trude.CheckIfTrudeIsInSameRoom())
            {
                _trude.ToggleIfTrudeIsWherePlayerIs();
            }
            /* check if player and door overlap for this we need to do:
             * 1: use realScene to access correct door and correct world.position
             * 2: transfer _doors Rectancle in same Coordinatespace as player
             * 3: for this copy of r is needed to be modified without changing the original
             */
            Rectangle r = _door.getBoundingBox();
            Rectangle pr = _player.getWorldBBox(_world);
            bool isColliding = CollisonManager.CheckCollisionRectangle(r, pr);
            if (isColliding)
            {
                _soundManager.PlaySound(_soundManager._environmentSoundEffects["door"]);
                _game.ChangeScene(_door);
                savedCountdownTime = countdownTime; // Speichert den aktuellen Timer-Stand
            }
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            // Zeichne den Raum-Boden
            DrawFloor(spriteBatch);
            _door.Draw(spriteBatch, _world.position);
            
            // draw Enemies
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                enemy.Draw(spriteBatch, _world.position);
            }
            
            // Draw Chest and all Items it dropped
            _chest.Draw(spriteBatch, _world.position);
            
            // Zeichne alle Items, die im Raum liegen
            foreach (var item in _allItems)
            {
                spriteBatch.Draw(item.ItemTexture, item.ItemPosition - _world.position, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            }

            if (_player.attacking == true)
            {
                spriteBatch.Draw(circleTexture, new (_graphics.PreferredBackBufferWidth / 2f, _graphics.PreferredBackBufferHeight / 2f), null, new Color(255, 255, 255, 40), 0f, new Vector2(circleTexture.Width / 2f , circleTexture.Height / 2f), 1f, SpriteEffects.None, 0f);
            }
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(gameTime, spriteBatch);
            
            // Draw Explosions
            foreach (var explosion in _activeExplosions)
            {
                explosion.Draw(spriteBatch);
            }
            
        }

        // helper function for DrawFloor
        private void DrawPiece(SpriteBatch spriteBatch, Texture2D piece, int x, int y)
        {
            spriteBatch.Draw(piece,
                        new Vector2(x, y) - _world.position,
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
            DrawPiece(spriteBatch, _upLeft, x0, y0);    // draw upper left edge
            DrawPiece(spriteBatch, _upRight, x, y0);    // draw upper right edge
            for (y0 += _upLeft.Height * _scale; y0 < y - _midPiece.Height * _scale; y0 += _midPiece.Height * _scale)
            {
                DrawPiece(spriteBatch, _midPiece, x0, y0);
                DrawPiece(spriteBatch, _midPiece, x, y0);
            }
            DrawPiece(spriteBatch, _smallMidPiece, x0, y0);
            DrawPiece(spriteBatch, _smallMidPiece, x, y0);
            DrawPiece(spriteBatch, _downLeft, x0, y -_scale + wallWidth - _downLeft.Height * _scale);
            DrawPiece(spriteBatch, _downRight, x, y - _scale + wallWidth - _downLeft.Height * _scale);
            for (x0 += _upLeft.Width * _scale; x0 < x - _down.Width *_scale; x0 += _down.Width * _scale)
            {
                DrawPiece(spriteBatch, _down, x0, y);
                DrawPiece(spriteBatch, _up, x0, y01);
            }
            DrawPiece(spriteBatch, _smallDown, x - 2 * _smallDown.Width * _scale, y);
            DrawPiece(spriteBatch, _smallDown, x - _smallDown.Width * _scale, y);
            //DrawPiece(spriteBatch, _smallUp, x - 2 * _smallUp.Width * _scale, y01);
            DrawPiece(spriteBatch, _smallUp, x -  _smallUp.Width * _scale, y01);
        }
        
        
        // Methode zum Erstellen einer Kreistextur
        private Texture2D CreateCircle(int radius, Color color, GraphicsDevice graphics)
        {
            int diameter = radius * 2;
            Texture2D texture = new Texture2D(graphics, diameter, diameter);

            Color[] data = new Color[diameter * diameter];

            float center = radius;
            float radiusSquared = radius * radius;

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    // Überprüfen, ob der Punkt innerhalb des Kreises liegt
                    float distanceSquared = (x - center) * (x - center) + (y - center) * (y - center);
                    if (distanceSquared <= radiusSquared)
                    {
                        data[y * diameter + x] = color;
                    }
                    else
                    {
                        data[y * diameter + x] = Color.Transparent;
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }
    }
}
