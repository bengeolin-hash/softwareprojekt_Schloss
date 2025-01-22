using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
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
    
    
    public abstract class InGameScene
    {
        
        public double secondsPerLevel = 0; // Zähler für die Zeit, die in einem Level verbracht wird
        
        protected Game1 _game;
        protected Texture2D _keysTexture;
        private SpriteFont font;
        public SoundManager _soundManager;
        private Texture2D _lifelineTexture;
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

        // base is the input handler
        public InGameScene(Game1 game) 
        {
            _game = game;
            _world = new World(Vector2.Zero);

            // Initialisierung von Globals.Content und Assets
            _keysTexture = Globals.Content.Load<Texture2D>("keys");
            font = Globals.Content.Load<SpriteFont>("font");
            
            
            // Wall-Sprites
            _down = Globals.Content.Load<Texture2D>("WallSprites/down");
            _smallDown = Globals.Content.Load<Texture2D>("WallSprites/smallDown");
            _downLeft = Globals.Content.Load<Texture2D>("WallSprites/downLeft");
            _downRight = Globals.Content.Load<Texture2D>("WallSprites/downRight");
            _midPiece = Globals.Content.Load<Texture2D>("WallSprites/midPiece");
            _smallMidPiece = Globals.Content.Load<Texture2D>("WallSprites/smallMidPiece");
            _up = Globals.Content.Load<Texture2D>("WallSprites/up");
            _smallUp = Globals.Content.Load<Texture2D>("WallSprites/smallUp");
            _upLeft = Globals.Content.Load<Texture2D>("WallSprites/upLeft");
            _upRight = Globals.Content.Load<Texture2D>("WallSprites/upRight");

            // Sound laden (used here: swordHit, gunShot, collision
            swordHit = Globals.Content.Load<Song>("footstep_normal");
            gunShot = Globals.Content.Load<Song>("footstep_normal");
            collision = Globals.Content.Load<Song>("footstep_normal");

            // Spieler und Welt initialisieren
            _allItems = [];       
            // Weißes Pixel erstellen
            whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
            whitePixel.SetData(new[] { Color.White });
            _lifelineTexture = Globals.Content.Load<Texture2D>("LifelineBackground");
            _itemBackgroundTexture = Globals.Content.Load<Texture2D>("PotionBackground");
            
            // Random-Objekt:
            _random = new Random();
            
            // Geisterliste initialisieren:
            ghostsInList = new List<Ghost>(1);
            
            // Console.WriteLine($"Player instance in InGameScene: {player.GetHashCode()}");
        
            _activeExplosions = [];
            circleTexture = CreateCircle((int)100, Color.Red, Globals.Graphics.GraphicsDevice);
            fireExplosionTexture = Globals.Content.Load<Texture2D>("FireCastExplosion_96x96");
            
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
                Globals.Player.moveIfPossible(_lmx * 10, _lmy * 10, _world, _tileManager);   // actual dash: dash distance = _dash * 20
                if (_dash == 0) { Globals.Player.vulnarable = true; _dash = -200; } // start cooldown for 200 frames
            }
            else
            {
                Globals.Player.Update(gameTime);
                if (keyboardState.IsKeyDown(Keys.W)) Globals.Player.moveIfPossible(_lmx=0, _lmy=-3, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.S)) Globals.Player.moveIfPossible(_lmx=0, _lmy=3, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.A)) Globals.Player.moveIfPossible(_lmx=-3, _lmy=0, _world, _tileManager);
                if (keyboardState.IsKeyDown(Keys.D)) Globals.Player.moveIfPossible(_lmx=3, _lmy=0, _world, _tileManager);
                if (_dash < 0) _dash++; // cooldown
            }
            
            // TRUDE
            Globals.Trude.Update(gameTime, _world);
            
            // EXPLOSIONS
            UpdateAllExplosions(gameTime);
            
            // GHOSTS
            HighlightGhosts(mouseState);
            UpdateAllGhosts(gameTime);
            // TODO: Hier noch mit HashMap abfragen!
            CheckForEnemysInGhostReach();
            
            // KEYBOARD
            //CheckAllKeyboardInputs(keyboardState); 
            Globals.Input.HandleKeyInput(keyboardState, Keys.O, Globals.Trude.ToggleIfTrudeIsWherePlayerIs);//Toggle?
            Globals.Input.HandleKeyInput(keyboardState, Keys.Z, Globals.Trude.Revive);
            Globals.Input.HandleKeyInput(keyboardState, Keys.T, () => { Globals.Trude.lifePoints -= 75; });
            Globals.Input.HandleKeyInput(keyboardState, Keys.L, () => { Globals.Player.lifePoints -= 30; Globals.AchievementsScene.SetUnantastbarDidGetDamage();});
            Globals.Input.HandleKeyInput(keyboardState, Keys.P, () => _game.Pause());                 // ins pause menü
            Globals.Input.HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene());            // zwischen Level und Room wechseln
            Globals.Input.HandleKeyInput(keyboardState, Keys.LeftControl, () => StartDashing());
            Globals.Input.HandleKeyInput(keyboardState, Keys.M, () => Globals.SaveInGameData());                       // Spiel speichern
            Globals.Input.HandleKeyInput(keyboardState, Keys.H, HandlePotionCasting); // Trank nutzen. (Funktioniert jetzt auch im Hauptraum.)
            //HandleKeyInput(keyboardState, Keys.R, () => { _activeScene = Scenes.PUZZLE });
            // check all Keyboeard Inputs, like "T" to decrease lifebpoints from trude
           // CheckAllKeyboardInputs(Keyboard.GetState());
           

            // MOUSE
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            Globals.Input.HandleMouseInputWithRepeat(mouseState, InputHandler.MouseButton.Left, Attacking, 5f, gameTime);
            if (mouseState.LeftButton == ButtonState.Released) Globals.Player.attacking = false;
            if (_kritCount > 0) _kritCount--;
            if (_kritCount == 0) Globals.Inventory.CurrentWeapon.krit = false;
            
            foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemy.attackingThePlayer(Globals.Player.position) == true)
                {
                    enemy.attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                    if (enemy.attackingThePlayer(Globals.Player.position) && enemy.attackTimer <= 0f)
                    {
                        Globals.Player.lifePoints -= enemy._damage; // Damage the player
                        enemy.attackTimer = enemy.attackCooldown; // Reset the cooldown timer
                        
                        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                        Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                    }
                }
            }
            
            if (MainMenuScene.Techdemo)
            {
                Globals.Input.HandleKeyInput(keyboardState, Keys.C, () => CreateGhost()); 
                Globals.Input.HandleKeyInput(keyboardState, Keys.D6, () => MarkAllGhosts());             // Alle Geister auswählen
                Globals.Input.HandleKeyInput(keyboardState, Keys.D7, () => CreateOneThousandGhosts());   // 1000 Geister erstellen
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
            Globals.Player.attacking = true;

            Globals.Inventory.CurrentWeapon.Attack(Globals.Player.attacking);

            // Logic for attacking Trude specifically:
            var distanceToTrude = MathUtils.GetDistance(Globals.Trude.GetPosition(), _world.position + Globals.Player.position);
            if (distanceToTrude <= Globals.Inventory.CurrentWeapon._range && !Globals.Trude.CheckTrudeKO() &&
                Globals.Trude.CheckIfTrudeIsInSameRoom())
            {
                Console.WriteLine("Trude in Range of Weapon.");
                // play correct sound
                _soundManager.PlaySound(_soundManager._weaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType]);
                if (Globals.Trude.lifePoints > 0)
                {
                    // krit?
                    int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                    if (i > 8)
                    {
                        Globals.Inventory.CurrentWeapon.krit = true;
                        _kritCount = 90;
                    }
                    else Globals.Inventory.CurrentWeapon.krit = false;

                    Globals.Trude.lifePoints -= Globals.Inventory.CurrentWeapon._damage;
                    // Statistik Schaden gemacht erhöhen:
                    // statistics.RaiseStatistic(Globals.Inventory.CurrentWeapon._damage, StatisticsScene.StatisticType.DmgDone);
                }
                else
                {
                    Globals.Trude.lifePoints = 0; // Trude auf K.O. setzen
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
                            Globals.StatisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                            if (enemy.lifePoints <= 0)
                            {
                                enemy.WillBeKilledNextUpdate = true;
                            }
                        }
                    }
                    
                    // Logic for attacking the enemy
                    var distanceToEnemy = MathUtils.GetDistance(enemy.position, _world.position + Globals.Player.position);
                    if (distanceToEnemy <= Globals.Inventory.CurrentWeapon._range)
                    {
                        // play correct sound
                        _soundManager.PlaySound(_soundManager._weaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType]);
                        if (enemy.lifePoints > 0)
                        {
                            // krit ???
                            int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                            if (i > 8)
                            {
                                Globals.Inventory.CurrentWeapon.krit = true;
                                _kritCount = 90;
                            }
                            else Globals.Inventory.CurrentWeapon.krit = false;

                            enemy.lifePoints -= Globals.Inventory.CurrentWeapon._damage;
                            // Statistik Schaden gemacht erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(Globals.Inventory.CurrentWeapon._damage,
                                StatisticsScene.StatisticType.DmgDone);
                        }
                        else
                        {
                            enemyList.Remove(enemy);
                            _tileManager.Unregister(enemy);
                            // Statistik Gegner getötet erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                        }
                    }
                }
            }
        }

        public void HandlePotionCasting()
        {
            var currentPotion = Globals.Inventory.CurrentPotion;

            if (currentPotion == null || currentPotion.PotionType == PotionType.None)
            {
                return; // No spell equipped or invalid spell
            }

            if (currentPotion.PotionType == PotionType.Healing)
            {
                currentPotion.UseHealing(Globals.Player);
                Globals.Inventory.RemovePotion(); // Potion nach einmaligem Nutzen entfernen.
            }
        }
        
        private void StartDashing()
        {
            if (_dash < 0) return;
            _dash = 10;
            Globals.Player.vulnarable = false;
        }

        public void CreateGhost()
        {
            if (Globals.Inventory.CurrentCast.CastType == CastType.Ghost)
            {
                ghostsInList.Add(new Ghost(Globals.Content, Globals.Graphics, Globals.Player, new Vector2(_world.position.X + Mouse.GetState().X, _world.position.Y + Mouse.GetState().Y)));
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
                ghostsInList.Add(new Ghost(Globals.Content, Globals.Graphics, Globals.Player, new Vector2(_random.Next(0, 800), _random.Next(0, 600))));
            }
        }

        public void HighlightGhosts(MouseState mouseState)
        {
            
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                Globals.Player.attacking = true;
                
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
                float distToGhost = MathUtils.GetDistance(Globals.Trude.GetPosition(), ghost.GhostsPositon());
                if (distToGhost <= 80)
                {
                    Globals.Trude.lifePoints -= ghost.GetDamageValue();
                    // Statistik Schaden gemacht erhöhen:
                    Globals.StatisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                }
            }
        }
        
        protected void PickUpItem()
        {
            if (_allItems != null)
            {
                foreach (var item in _allItems.ToList())
                {
                    var distance = MathUtils.GetDistance(_world.position, item.ItemPosition - Globals.Player.position);
                 
                    if (distance <= _minimumDistanceToPickUpItem)
                    {
                        Globals.Inventory.PickUpItem(item);
                        _allItems.Remove(item);
                    }
                }
            }

        }

        protected virtual void ChangeScene() {}

        public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            Globals.Player.Draw(spriteBatch, _world.position);
            Globals.Trude.Draw(gameTime, spriteBatch, _world.position);
            if (ghostsInList != null)
            {
                foreach (var ghost in ghostsInList)
                {
                    ghost.Draw(gameTime, spriteBatch, _world.position);
                }
            }
            
            // Der rote Kreis der die Richtung anpasst
            if (Globals.Player.attacking == true)
                if (Globals.Inventory.CurrentWeapon.WeaponType != WeaponType.Axe)
                {
                    spriteBatch.Draw(circleTexture,
                        ScreenManager.currentCenter, null,
                        new Color(255, 255, 255, 40), 0f, new Vector2(circleTexture.Width / 2f, circleTexture.Height / 2f),
                        1f, SpriteEffects.None, 0f);
                }
                else
                {
                    spriteBatch.Draw(circleTexture,
                        ScreenManager.currentCenter, null,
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
            if (Globals.Inventory.CurrentWeapon != null)
            {
                Vector2 currentWeaponPosition = Globals.Player.position;
                Globals.Player.attacking = Globals.Inventory.CurrentWeapon.Attack(Globals.Player.attacking);   // change weapon properties according to attack stage

                if (Globals.Player.goLeft)
                {
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 58, Globals.Inventory.CurrentWeapon.Position.Y + 25);
                }
                else // Wenn der Spieler nach rechts schaut
                {
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 110, Globals.Inventory.CurrentWeapon.Position.Y + 25);;
                }
                
                Globals.Inventory.CurrentWeapon.Draw(spriteBatch, position: currentWeaponPosition.ToNumerics(), scale: new Vector2(3.0f, 3.0f).ToNumerics(), rotation: Globals.Inventory.CurrentWeapon.angle, effects: Globals.Player.goLeft);
            }
        }
        
        
        private void DrawHud(SpriteBatch spriteBatch) 
        {
            Vector2 sliderPosition = new Vector2(35, 50); // Abstand von 20 Pixeln von links und oben
            
            // Hintergrund Schlüssel
            //Vector2 bannerPosition = new Vector2(580, 10); // Position des Banners
            //spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
            
            // Hintergrund Waffe
            Vector2 weaponSlotHudPosition = new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - _itemBackgroundTexture.Width, Globals.Graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5); // Position des Banners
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
            Vector2 potionSlotHudPosition = new Vector2((Globals.Graphics.GraphicsDevice.Viewport.Width - _itemBackgroundTexture.Width) / 2f, Globals.Graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5); // Position des Banners
            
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
            Vector2 castSlotHudPosition = new Vector2(0 , Globals.Graphics.GraphicsDevice.Viewport.Height - _itemBackgroundTexture.Height - 5 ); // Position des Banners
            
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
            int lifeBarWidth = (int)(200 * ((float)Globals.Player.lifePoints / Globals.Player.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, lifeBarWidth, 20);
            spriteBatch.Draw(whitePixel, lifeBarRect, Color.Green);
            
            // LevelTimer malen (eingefügt im Zuge des Sammeln der Statistiken):
            Rectangle backgroundLevelTimer = new Rectangle((int)Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0, 150, 20);
            spriteBatch.Draw(whitePixel, backgroundLevelTimer, Color.White);
            spriteBatch.DrawString(Globals.Content.Load<SpriteFont>("Font"), $" Level Zeit: {(float)Math.Round(secondsPerLevel, 2)}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0), Color.Black);

            // Lebensbalken Text Player
            spriteBatch.DrawString(Globals.Content.Load<SpriteFont>("Font"), $"{Globals.Player.lifePoints}/{Globals.Player.maxLifePoints}", new Vector2(sliderPosition.X, sliderPosition.Y - 20), Color.Black);

            // Zeichne HUD-Elemente (Items & Schlüssel):
            
            // Berechnung des Zentrums des Slots
            Vector2 slotCenter = new Vector2(
                potionSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                potionSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            // Zeichnen des Trankes zentriert im Slot
            Globals.Inventory.CurrentPotion.Draw(spriteBatch, position: slotCenter.ToNumerics());
            
            // Berechnung des Ursprungs des Textures (Mittelpunkt der Waffe für Zentrierung)
            var itemOrigin = new Vector2(
                Globals.Inventory.CurrentCast.ItemTexture.Width / 2f,
                Globals.Inventory.CurrentCast.ItemTexture.Height / 2f
            );
            
            // Berechnung des Zentrums des Slots
            slotCenter = new Vector2(
                castSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                castSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
            );
            
            // Zeichnen des Zaubers zentriert im Slot
            spriteBatch.Draw(
                Globals.Inventory.CurrentCast.ItemTexture,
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
            if (Globals.Inventory.CurrentWeapon != null)
            {
                // Berechnung des Ursprungs des Textures (Mittelpunkt der Waffe für Zentrierung)
                itemOrigin = new Vector2(
                    Globals.Inventory.CurrentWeapon.getWeaponRectangle().Width / 2f,
                    Globals.Inventory.CurrentWeapon.getWeaponRectangle().Height / 2f
                );
            
                // Berechnung des Zentrums des Slots
                slotCenter = new Vector2(
                    weaponSlotHudPosition.X + _itemBackgroundTexture.Width / 2f,
                    weaponSlotHudPosition.Y + _itemBackgroundTexture.Height / 2f
                );

                // Zeichnen der Waffe zentriert im Slot
                var hudWeapon = new Weapon(Globals.Inventory.CurrentWeapon.WeaponType, slotCenter.ToNumerics(), ItemType.Weapon);
                hudWeapon.Draw(spriteBatch, position: slotCenter.ToNumerics(), rotation: 0f, scale: new(2.5f, 2.5f));
            }
                
            
            
            // Keys (oben rechts)
            spriteBatch.Draw(_keysTexture,
                new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - _keysTexture.Width / 2f , 10), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.0f, 1.0f), SpriteEffects.None, 0f);
            Vector2 textSize = font.MeasureString(Globals.Inventory._currentWeaponSlot.ToString());
  
            // Anzahl der Schlüssel oben rechts hinmalen.
            spriteBatch.DrawString(font, Globals.Inventory.countOfCurrentKeys.ToString(), new Vector2(
                    Globals.Graphics.GraphicsDevice.Viewport.Width - textSize.X - 100, // 10px margin from the right
                    30 + textSize.Y // 10px margin from the bottom
                )
                , Color.Black);
            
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
