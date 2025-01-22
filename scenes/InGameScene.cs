using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;




namespace Schloss
{
    /*
     * InGameScene ist eine Oberklasse für die LevelScene und die RoomScene und beinhaltet Variablen und Methoden die bei
     * beiden Klassen gleichen sind.
     *
     * Also sind alle Variablen hier in der Klasse die Variablen die von beiden Szenen genutzt werden. In den Klassen
     * der jeweiligen Szenen findet man dann die Szenen-spezifischen Variablen und Methoden.
     * 
     * In der Draw und Update Funktion wird im Switch Statement zwischen LevelScene und RoomScene unterschieden. Nachdem
     * Switch Statement werden dann Sachen gedrawt / Geupdated die immer geupdated werden müssen. Unabhängig von der Szene
     * 
     */
    
    
    public abstract class InGameScene : InputHandler
    {
        
        public double secondsPerLevel = 0; // Zähler für die Zeit, die in einem Level verbracht wird
        
        protected Game1 _game;
        protected Inventory _inventory;
        protected GraphicsDeviceManager _graphics;
        protected MainMenuScene _mainMenuScene;
        protected Player _player;
        protected Trude _trude;
        protected Texture2D _playerSpriteSheet;
        protected Texture2D _keysTexture;
        private SpriteFont font;
        public SoundManager _soundManager;
        private Texture2D _bannerTexture;
        private Texture2D _lifelineTexture;
        private Texture2D _potionTexture;
        private Texture2D _castTexture;
        private Texture2D _itemBackgroundTexture;
        
        //
        public bool levelFinished = false;
        //
        public bool EnemysAreAllDead = false;
        protected  List<List<Enemy>> _enemies; // list of lists of all enemy objects
        protected List<Explosion> _activeExplosions;  // In der Liste sind alle active Explosions, die im Raum passier (wichtig für Class Cast).
        protected TileManager _tileManager;
        protected Texture2D circleTexture;
        protected Texture2D fireExplosionTexture;        
        protected bool attacking = false;
        private Random _kritRnd = new Random();
        private int _kritCount = 0;
        private int _dash = 0;
        private int _lmx, _lmy; // last move x/y
        protected StatisticsScene _statistics;
        public bool Techdemo;


        // Wall-Textures
        protected Texture2D _down;
        protected Texture2D _smallDown;
        protected Texture2D _downLeft;
        protected Texture2D _downRight;
        protected Texture2D _midPiece;
        protected Texture2D _smallMidPiece;
        protected Texture2D _up;
        protected Texture2D _smallUp;
        protected Texture2D _upLeft;
        protected Texture2D _upRight;

        private const string PATH = "savedData.json";
        protected SavedData _savedData;
        private StatisticsScene _statisticsScene;
        private AchievementsScene _achievementsScene;
        private MainMenuScene _mainmenuScene;

        public ContentManager Content;

        private Song swordHit;
        private Song gunShot;
        private Song collision;

        protected World _world;
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Item> _allItems;
        private int _minimumDistanceToPickUpItem = 50;
        
        CollisonManager _collisonManager;
        
        // Für Lebensanzeige
        Texture2D whitePixel;

        private Random _random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
        
        // Variablen für den Geist:
        public List<Ghost> ghostsInList;

        // 
        
        
        // base is the input handler
        public InGameScene(Game1 game, ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude, StatisticsScene statisticsScene, AchievementsScene achievementsScene) 
            : base(content, graphics, mainMenuScene, inventory, player, trude, statisticsScene, achievementsScene)
        {
            Content = content;
            _game = game;
            _graphics = graphics;
            _mainMenuScene = mainMenuScene;
            _world = new World(Vector2.Zero);
            _savedData = Load();
            _statisticsScene = statisticsScene;
            _achievementsScene = achievementsScene;

            // Initialisierung von Content und Assets
            _keysTexture = Content.Load<Texture2D>("keys");
            font = Content.Load<SpriteFont>("font");
            
            
            // Wall-Sprites
            _down = content.Load<Texture2D>("WallSprites/down");
            _smallDown = content.Load<Texture2D>("WallSprites/smallDown");
            _downLeft = content.Load<Texture2D>("WallSprites/downLeft");
            _downRight = content.Load<Texture2D>("WallSprites/downRight");
            _midPiece = content.Load<Texture2D>("WallSprites/midPiece");
            _smallMidPiece = content.Load<Texture2D>("WallSprites/smallMidPiece");
            _up = content.Load<Texture2D>("WallSprites/up");
            _smallUp = content.Load<Texture2D>("WallSprites/smallUp");
            _upLeft = content.Load<Texture2D>("WallSprites/upLeft");
            _upRight = content.Load<Texture2D>("WallSprites/upRight");

            // Sound laden (used here: swordHit, gunShot, collision
            swordHit = Content.Load<Song>("footstep_normal");
            gunShot = Content.Load<Song>("footstep_normal");
            collision = Content.Load<Song>("footstep_normal");

            // Spieler und Welt initialisieren
            _player = player;
            _trude = trude;
            _inventory = inventory;
            _allItems = [];       
            // Weißes Pixel erstellen
            whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
            whitePixel.SetData(new[] { Color.White });
            _bannerTexture = Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
            _lifelineTexture = Content.Load<Texture2D>("LifelineBackground");
            _potionTexture = Content.Load<Texture2D>("PotionBackground");
            _castTexture = Content.Load<Texture2D>("castBackground");
            _itemBackgroundTexture = Content.Load<Texture2D>("PotionBackground");
            
            // Random-Objekt:
            _random = new Random();
            
            // Geisterliste initialisieren:
            ghostsInList = new List<Ghost>(1);
            
            // Loading Game Data
            _savedData = Load();
            _statisticsScene = statisticsScene;
            
            if (_savedData != null)
            {
                player.lifePoints = _savedData.PlayerHealth;
                Globals.level = _savedData.Level;
            }

            // Console.WriteLine($"Player instance in InGameScene: {player.GetHashCode()}");
        
            _activeExplosions = [];
            circleTexture = CreateCircle((int)100, Color.Red, graphics.GraphicsDevice);
            fireExplosionTexture = content.Load<Texture2D>("FireCastExplosion_96x96");
            
            _tileManager = new TileManager(100);
            _enemies = [];
        }

        public virtual void Update(GameTime gameTime, SoundManager soundManager)
        {
            _soundManager = soundManager;
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            
            // PLAYER
            
            if (_dash > 0)
            {
                _dash--;
                _player.moveIfPossible(_lmx * 10, _lmy * 10, _world, _tileManager);   // actual dash: dash distance = _dash * 20
                if (_dash == 0) { _player.vulnarable = true; _dash = -200; } // start cooldown for 200 frames
            }
            else
            {
                _player.Update(gameTime);
                if (keyboardState.IsKeyDown(Keys.W)) _player.moveIfPossible(_lmx=0, _lmy=-3, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.S)) _player.moveIfPossible(_lmx=0, _lmy=3, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.A)) _player.moveIfPossible(_lmx=-3, _lmy=0, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.D)) _player.moveIfPossible(_lmx=3, _lmy=0, _world, _tileManager);
                if (_dash < 0) _dash++; // cooldown
            }
            
            // TRUDE
            _trude.Update(gameTime, _world);
            
            // EXPLOSIONS
            UpdateAllExplosions(gameTime);
            
            // GHOSTS
            HighlightGhosts(mouseState);
            UpdateAllGhosts(gameTime);
            // TODO: Hier noch mit HashMap abfragen!
            CheckForEnemysInGhostReach();
            
            // KEYBOARD
            //CheckAllKeyboardInputs(keyboardState); 
            HandleKeyInput(keyboardState, Keys.O, _trude.ToggleIfTrudeIsWherePlayerIs);//Toggle?
            HandleKeyInput(keyboardState, Keys.Z, _trude.Revive);
            HandleKeyInput(keyboardState, Keys.T, () => { _trude.lifePoints -= 75; });
            HandleKeyInput(keyboardState, Keys.L, () => { _player.lifePoints -= 30; _achievementsScene.SetUnantastbarDidGetDamage();});
            HandleKeyInput(keyboardState, Keys.P, () => _game.Pause());                 // ins pause menü
            HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene());            // zwischen Level und Room wechseln
            HandleKeyInput(keyboardState, Keys.LeftControl, () => StartDashing());
            HandleKeyInput(keyboardState, Keys.M, () => Save());                       // Spiel speichern
            HandleKeyInput(keyboardState, Keys.H, HandlePotionCasting); // Trank nutzen. (Funktioniert jetzt auch im Hauptraum.)
            //HandleKeyInput(keyboardState, Keys.R, () => { _activeScene = Scenes.PUZZLE });
            // check all Keyboeard Inputs, like "T" to decrease lifebpoints from trude
           // CheckAllKeyboardInputs(Keyboard.GetState());
           

            // MOUSE
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            HandleMouseInputWithRepeat(mouseState, MouseButton.Left, Attacking, 5f, gameTime);
            if (mouseState.LeftButton == ButtonState.Released) _player.attacking = false;
            if (_kritCount > 0) _kritCount--;
            if (_kritCount == 0) _inventory.CurrentWeapon.krit = false;
            
            foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemy.attackingThePlayer(_player.position) == true)
                {
                    enemy.attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                    if (enemy.attackingThePlayer(_player.position) && enemy.attackTimer <= 0f)
                    {
                        _player.lifePoints -= enemy._damage; // Damage the player
                        enemy.attackTimer = enemy.attackCooldown; // Reset the cooldown timer
                        
                        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                        _achievementsScene.SetUnantastbarDidGetDamage();
                    }
                }
            }
            
            if (MainMenuScene.Techdemo)
            {
                HandleKeyInput(keyboardState, Keys.C, () => CreateGhost()); 
                HandleKeyInput(keyboardState, Keys.D6, () => MarkAllGhosts());             // Alle Geister auswählen
                HandleKeyInput(keyboardState, Keys.D7, () => CreateOneThousandGhosts());   // 1000 Geister erstellen
            }
            
 
        }

        public void UpdateAllExplosions(GameTime gameTime)
        {
            for (int i = _activeExplosions.Count - 1; i >= 0; i--)
            {
                _activeExplosions[i].Update(gameTime);
                if (_activeExplosions[i].IsFinished)
                {
                    _activeExplosions.RemoveAt(i);
                }
            }
        }

        public void Attacking()
        {
            _player.attacking = true;

            _inventory.CurrentWeapon.Attack(_player.attacking);

            // Logic for attacking Trude specifically:
            var distanceToTrude = MathUtils.GetDistance(_trude.GetPosition(), _world.position + _player.position);
            if (distanceToTrude <= _inventory.CurrentWeapon._range && !_trude.CheckTrudeKO() &&
                _trude.CheckIfTrudeIsInSameRoom())
            {
                Console.WriteLine("Trude in Range of Weapon.");
                // play correct sound
                _soundManager.PlaySound(_soundManager._weaponSoundEffects[_inventory.CurrentWeapon.WeaponType]);
                if (_trude.lifePoints > 0)
                {
                    // krit?
                    int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                    if (i > 8)
                    {
                        _inventory.CurrentWeapon.krit = true;
                        _kritCount = 90;
                    }
                    else _inventory.CurrentWeapon.krit = false;

                    _trude.lifePoints -= _inventory.CurrentWeapon._damage;
                    // Statistik Schaden gemacht erhöhen:
                    // statistics.RaiseStatistic(_inventory.CurrentWeapon._damage, StatisticsScene.StatisticType.DmgDone);
                }
                else
                {
                    _trude.lifePoints = 0; // Trude auf K.O. setzen
                }
            }

            // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
            bool allEmpty = _enemies.All(innerList => !innerList.Any());
            if (allEmpty)
            {
                EnemysAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
            }

            foreach (var enemyList in _enemies)
            {
                
                
                foreach (var enemy in new List<Enemy>(enemyList))
                {
                    // Enemy erleidet Schaden, wenn Geist ihm zu nahe kommt:
                    foreach (var ghost in ghostsInList)
                    {
                        float distToGhost = MathUtils.GetDistance(enemy.position, ghost.GhostsPositon());
                        if (distToGhost <= 30)
                        {
                            enemy.lifePoints -= ghost.GetDamageValue();
                            // Statistik Schaden gemacht erhöhen:
                            _statisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                            if (enemy.lifePoints <= 0)
                            {
                                enemy.WillBeKilledNextUpdate = true;
                            }
                        }
                    }
                    
                    // Logic for attacking the enemy
                    var distanceToEnemy = MathUtils.GetDistance(enemy.position, _world.position + _player.position);
                    if (distanceToEnemy <= _inventory.CurrentWeapon._range)
                    {
                        // play correct sound
                        _soundManager.PlaySound(_soundManager._weaponSoundEffects[_inventory.CurrentWeapon.WeaponType]);
                        if (enemy.lifePoints > 0)
                        {
                            // krit ???
                            int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                            if (i > 8)
                            {
                                _inventory.CurrentWeapon.krit = true;
                                _kritCount = 90;
                            }
                            else _inventory.CurrentWeapon.krit = false;

                            enemy.lifePoints -= _inventory.CurrentWeapon._damage;
                            // Statistik Schaden gemacht erhöhen:
                            _statisticsScene.RaiseStatistic(_inventory.CurrentWeapon._damage,
                                StatisticsScene.StatisticType.DmgDone);
                        }
                        else
                        {
                            enemyList.Remove(enemy);
                            _tileManager.Unregister(enemy);
                            // Statistik Gegner getötet erhöhen:
                            _statisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                        }
                    }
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
                _inventory.RemovePotion(); // Potion nach einmaligem Nutzen entfernen.
            }
        }
        
        private void StartDashing()
        {
            if (_dash < 0) return;
            _dash = 10;
            _player.vulnarable = false;
        }

        public void CreateGhost()
        {
            if (_inventory.CurrentCast.CastType == CastType.Ghost)
            {
                ghostsInList.Add(new Ghost(Content, _graphics, _player, new Vector2(_world.position.X + Mouse.GetState().X, _world.position.Y + Mouse.GetState().Y)));
            }
        }

        private void MarkAllGhosts()
        {
            foreach (var ghost in ghostsInList)
            {
                ghost.Mark();
            }
        }

        public void CreateOneThousandGhosts()
        {
            int numberOfGhosts = 50; // Hier noch auf 10000 stellen, wenn das nicht mehr laggt.
            // Erstelle 1000 zufällige positionierte Geister:
            for (int i = 0; i < numberOfGhosts; i++)
            {
                ghostsInList.Add(new Ghost(Content, _graphics, _player, new Vector2(_random.Next(0, 800), _random.Next(0, 600))));
            }
        }

        public void HighlightGhosts(MouseState mouseState)
        {
            
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                _player.attacking = true;
                
                // Prüfe alle Geister, ob sie angeklickt wurden...
                foreach (var ghost in ghostsInList)
                {
                    ghost.CheckMouseAndHighlight(_world);
                }
            }
        }

        public void UpdateAllGhosts(GameTime gameTime)
        {
            foreach (var ghost in ghostsInList)
            {
                ghost.Update(gameTime, _world);
            }
        }
        // TODO: Hier noch mit HashMap abfragen!
        public void CheckForEnemysInGhostReach()
        {
            // Prüfe, ob Trude einen Geist berührt und macht dann dementsprechend Schaden:
            // Enemy erleidet Schaden, wenn Geist ihm zu nahe kommt:
            // TODO: Hier noch mit HashMap abfragen!
            foreach (var ghost in ghostsInList)
            {
                float distToGhost = MathUtils.GetDistance(_trude.GetPosition(), ghost.GhostsPositon());
                if (distToGhost <= 80)
                {
                    _trude.lifePoints -= ghost.GetDamageValue();
                    // Statistik Schaden gemacht erhöhen:
                    _statisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                }
            }
        }
        
        protected void PickUpItem()
        {
            if (_allItems != null)
            {
                foreach (var item in _allItems.ToList())
                {
                    var distance = MathUtils.GetDistance(_world.position, item.ItemPosition - _player.position);
                 
                    if (distance <= _minimumDistanceToPickUpItem)
                    {
                        _inventory.PickUpItem(item);
                        _allItems.Remove(item);
                    }
                }
            }

        }

        protected virtual void ChangeScene() {}

        public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            _player.Draw(spriteBatch, _world.position);
            _trude.Draw(gameTime, spriteBatch, _world.position);
            if (ghostsInList != null)
            {
                foreach (var ghost in ghostsInList)
                {
                    ghost.Draw(gameTime, spriteBatch, _world.position);
                }
            }
            
            // Der rote Kreis der die Richtung anpasst
            if (_player.attacking == true)
                if (_inventory.CurrentWeapon.WeaponType != WeaponType.Axe)
                {
                    spriteBatch.Draw(circleTexture,
                        new(_graphics.GraphicsDevice.Viewport.Width / 2f, _graphics.GraphicsDevice.Viewport.Height / 2f), null,
                        new Color(255, 255, 255, 40), 0f, new Vector2(circleTexture.Width / 2f, circleTexture.Height / 2f),
                        1f, SpriteEffects.None, 0f);
                }
                else
                {
                    spriteBatch.Draw(circleTexture,
                        new(_graphics.GraphicsDevice.Viewport.Width / 2f, _graphics.GraphicsDevice.Viewport.Height / 2f), null,
                        new Color(255, 255, 255, 40), 0f, new Vector2(circleTexture.Width / 2f, circleTexture.Height / 2f),
                        1f, SpriteEffects.None, 0f);
                }
            
            
            DrawInventory(spriteBatch);
            DrawHud(spriteBatch);
            DrawItems(spriteBatch);
        }

        private void DrawItems(SpriteBatch spriteBatch)
        {
            // Zeichne alle Items
            if (_allItems != null)
            {
                // Zeichne alle Items, die im Raum liegen
                foreach (var item in _allItems)
                {
                    if (item is Weapon weapon)
                    {
                        weapon.Draw(spriteBatch, position: (item.ItemPosition - _world.position).ToNumerics());
                    }
                    else
                    {
                        spriteBatch.Draw(item.ItemTexture, item.ItemPosition - _world.position, null, Color.White, 0f,
                            Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                    }
                }
            }
        }
        
        private void DrawInventory(SpriteBatch spriteBatch)
        {
            // Die aktuell im "Inventory" ausgerüstete Waffe auf der Spielfigur malen
            if (_inventory.CurrentWeapon != null)
            {
                Vector2 currentWeaponPosition = _player.position;
                _player.attacking = _inventory.CurrentWeapon.Attack(_player.attacking);   // change weapon properties according to attack stage

                if (_player.goLeft)
                {
                    currentWeaponPosition += new Vector2(-_inventory.CurrentWeapon.Position.X + 58, _inventory.CurrentWeapon.Position.Y + 25);
                }
                else // Wenn der Spieler nach rechts schaut
                {
                    currentWeaponPosition += new Vector2(-_inventory.CurrentWeapon.Position.X + 110, _inventory.CurrentWeapon.Position.Y + 25);;
                }
                
                _inventory.CurrentWeapon.Draw(spriteBatch, position: currentWeaponPosition.ToNumerics(), scale: new Vector2(3.0f, 3.0f).ToNumerics(), rotation: _inventory.CurrentWeapon.angle, effects: _player.goLeft);
            }
        }
        
        
        private void DrawHud(SpriteBatch spriteBatch) 
        {
            Vector2 sliderPosition = new Vector2(35, 50); // Abstand von 20 Pixeln von links und oben
            
            // Hintergrund Schlüssel
            //Vector2 bannerPosition = new Vector2(580, 10); // Position des Banners
            //spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
            
            // Hintergrund Waffe
            Vector2 weaponSlotHudPosition = new Vector2(_graphics.GraphicsDevice.Viewport.Width - _itemBackgroundTexture.Width, _graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5); // Position des Banners
            // Ursprung in der Mitte der Textur
            Vector2 backgroundOrigin = new Vector2(
                _itemBackgroundTexture.Width / 2f,
                _itemBackgroundTexture.Height / 2f
            );

            // Position für das Zeichnen der Textur
            Vector2 slotCenterPosition = new Vector2(
                weaponSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                weaponSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );

            // Zeichnen der Textur mit Ursprung in der Mitte
            spriteBatch.Draw(
                _itemBackgroundTexture,
                slotCenterPosition,   // Position der Textur
                null,                 // Vollständige Textur verwenden
                Color.White,          // Standardfarbe
                0f,                   // Keine Rotation
                backgroundOrigin,     // Ursprung in der Mitte
                1f,                   // Keine Skalierung
                SpriteEffects.None,   // Keine Effekte
                0f                    // Standard-Depth
            );         
            
            
            // Hintergrund Potion
            Vector2 potionSlotHudPosition = new Vector2((_graphics.GraphicsDevice.Viewport.Width - _itemBackgroundTexture.Width) / 2f, _graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5); // Position des Banners
            
            slotCenterPosition = new Vector2(
                potionSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                potionSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            spriteBatch.Draw(
                _itemBackgroundTexture,
                slotCenterPosition,   // Position der Textur
                null,                 // Vollständige Textur verwenden
                Color.White,          // Standardfarbe
                0f,                   // Keine Rotation
                backgroundOrigin,     // Ursprung in der Mitte
                1f,                   // Keine Skalierung
                SpriteEffects.None,   // Keine Effekte
                0f                    // Standard-Depth
            );
            
            // Hintergrund Cast
            Vector2 castSlotHudPosition = new Vector2(0 , _graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5 ); // Position des Banners
            
            slotCenterPosition = new Vector2(
                castSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                castSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            spriteBatch.Draw(
                _itemBackgroundTexture,
                slotCenterPosition,   // Position der Textur
                null,                 // Vollständige Textur verwenden
                Color.White,          // Standardfarbe
                0f,                   // Keine Rotation
                backgroundOrigin,     // Ursprung in der Mitte
                1f,                   // Keine Skalierung
                SpriteEffects.None,   // Keine Effekte
                0f                    // Standard-Depth
            );            
            
            // Hintergrund Leben
            Vector2 lifelinePosition = new Vector2(10, 10); // Position des Banners
            spriteBatch.Draw(_lifelineTexture, lifelinePosition, Color.White);

            // Hintergrundbalken (grau)
            Rectangle backgroundRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, 200, 20);
            spriteBatch.Draw(whitePixel, backgroundRect, Color.Gray);
            
            // Lebensbalken (grün)
            int lifeBarWidth = (int)(200 * ((float)_player.lifePoints / _player.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, lifeBarWidth, 20);
            spriteBatch.Draw(whitePixel, lifeBarRect, Color.Green);
            
            // LevelTimer malen (eingefügt im Zuge des Sammeln der Statistiken):
            Rectangle backgroundLevelTimer = new Rectangle((int)_graphics.GraphicsDevice.Viewport.Width - 150, 0, 150, 20);
            spriteBatch.Draw(whitePixel, backgroundLevelTimer, Color.White);
            spriteBatch.DrawString(Content.Load<SpriteFont>("Font"), $" Level Zeit: {(float)Math.Round(secondsPerLevel, 2)}", new Vector2(_graphics.GraphicsDevice.Viewport.Width - 150, 0), Color.Black);

            // Lebensbalken Text Player
            spriteBatch.DrawString(Content.Load<SpriteFont>("Font"), $"{_player.lifePoints}/{_player.maxLifePoints}", new Vector2(sliderPosition.X, sliderPosition.Y - 20), Color.Black);

            // Zeichne HUD-Elemente (Items & Schlüssel):
            
            // Berechnung des Zentrums des Slots
            Vector2 slotCenter = new Vector2(
                potionSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                potionSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            // Zeichnen des Trankes zentriert im Slot
            _inventory.CurrentPotion.Draw(spriteBatch, position: slotCenter.ToNumerics());
            
            // Berechnung des Ursprungs des Textures (Mittelpunkt der Waffe für Zentrierung)
            var itemOrigin = new Vector2(
                _inventory.CurrentCast.ItemTexture.Width / 2f,
                _inventory.CurrentCast.ItemTexture.Height / 2f
            );
            
            // Berechnung des Zentrums des Slots
            slotCenter = new Vector2(
                castSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                castSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            // Zeichnen des Zaubers zentriert im Slot
            spriteBatch.Draw(
                _inventory.CurrentCast.ItemTexture,
                slotCenter,              
                null,             
                Color.White,  
                0f,    
                itemOrigin,
                new Vector2(1.5f, 1.5f),
                SpriteEffects.None,
                0f  
            );
            
            // Current Weapon
            if (_inventory.CurrentWeapon != null)
            {
                // Berechnung des Ursprungs des Textures (Mittelpunkt der Waffe für Zentrierung)
                itemOrigin = new Vector2(
                    _inventory.CurrentWeapon.getWeaponRectangle().Width / 2f,
                    _inventory.CurrentWeapon.getWeaponRectangle().Height / 2f
                );
            
                // Berechnung des Zentrums des Slots
                slotCenter = new Vector2(
                    weaponSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                    weaponSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
                );

                // Zeichnen der Waffe zentriert im Slot
                var hudWeapon = new Weapon(_inventory.CurrentWeapon.WeaponType, Content, slotCenter.ToNumerics(), ItemType.Weapon);
                hudWeapon.Draw(spriteBatch, position: slotCenter.ToNumerics(), rotation: 0f, scale: new(2.5f, 2.5f));
            }
                
            
            
            // Keys (oben rechts)
            spriteBatch.Draw(_keysTexture,
                new Vector2(_graphics.GraphicsDevice.Viewport.Width - _keysTexture.Width / 2f , 10), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.0f, 1.0f), SpriteEffects.None, 0f);
            Vector2 textSize = font.MeasureString(_inventory._currentWeaponSlot.ToString());
  
            // Anzahl der Schlüssel oben rechts hinmalen.
            spriteBatch.DrawString(font, _inventory.countOfCurrentKeys.ToString(), new Vector2(
                    _graphics.GraphicsDevice.Viewport.Width - textSize.X - 100, // 10px margin from the right
                    30 + textSize.Y // 10px margin from the bottom
                )
                , Color.Black);
            
        }


        public void Save()
        {
            Console.WriteLine($"Saved The Game at Level: {Globals.level}");
            _savedData ??= new SavedData();
            
            _savedData.PlayerHealth = _player.lifePoints;
            _savedData.KeyCount = _inventory.countOfCurrentKeys;
            _savedData.Level = Globals.level;
            
            // Inventar Zeug soll gespeichert werden
            _savedData.CurrentWeapon = _inventory.CurrentWeapon.WeaponType;
            _savedData.CurrentPotion = _inventory.CurrentPotion.PotionType;
            _savedData.CurrentCast = _inventory.CurrentCast.CastType;
            
            var serializedData = JsonSerializer.Serialize(_savedData);
            File.WriteAllText(PATH, serializedData);
        }
        
        // Die Funktion Reset() setzt die Spieldaten auf den Stand eines neuen Spiels
        // TODO: Diese Funktion noch auf das Zurücksetzen aller Daten erweitern
        public void Reset()
        {
            _savedData = new SavedData();
            
            var serializedData = JsonSerializer.Serialize(_savedData);
            File.WriteAllText(PATH, serializedData);
        }

        protected SavedData Load()
        {
            if (File.Exists(PATH))
            {
                var fileContents = File.ReadAllText(PATH);
                return JsonSerializer.Deserialize<SavedData>(fileContents);
            }
            else
            {
                Console.WriteLine($"No Save File: {PATH}");
                Reset();
                return Load();
            }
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
