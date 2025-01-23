using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;




namespace Schloss
{
    /*
     * InGameScene ist eine Oberklasse für die LevelScene und die RoomScene und beinhaltet Variablen und Methoden die bei
     * beiden Klassen gleichen sind.
     *
     * Also sind alle Variablen hier in der Klasse, die Variablen, die von beiden Szenen genutzt werden. In den Klassen
     * der jeweiligen Szenen findet man dann die Szenen-spezifischen Variablen und Methoden.
     * 
     * In der Draw und Update Funktion wird im Switch Statement zwischen LevelScene und RoomScene unterschieden. Nachdem
     * Switch Statement werden dann Sachen gedrawed / Geupdated die immer geupdated werden müssen. Unabhängig von der Szene
     * 
     */
    
    
    public abstract class InGameScene
    {
        
        public double SecondsPerLevel = 0; // Zähler für die Zeit, die in einem Level verbracht wird
        
        private readonly Texture2D _keysTexture;
        protected readonly SpriteFont Font;
        private readonly Texture2D _lifelineTexture;
        private readonly Texture2D _itemBackgroundTexture;
        
        //
        public bool LevelFinished = false;
        //
        protected bool EnemiesAreAllDead = false;
        protected  List<List<Enemy>> Enemies; // list of lists of all enemy objects
        protected readonly List<Explosion> ActiveExplosions;  // In der Liste sind alle active Explosions, die im Raum passier (wichtig für Class Cast).
        private readonly Texture2D _circleTexture;
        protected readonly Texture2D FireExplosionTexture;
        private readonly Random _kritRnd = new Random();
        private int _kritCount = 0;
        private int _dash = 0;
        private int _lmx, _lmy; // last move x/y
        protected StatisticsScene Statistics;


        // Wall-Textures
        protected readonly Texture2D Down;
        protected readonly Texture2D SmallDown;
        protected readonly Texture2D DownLeft;
        protected readonly Texture2D DownRight;
        protected readonly Texture2D MidPiece;
        protected readonly Texture2D SmallMidPiece;
        protected readonly Texture2D Up;
        protected readonly Texture2D SmallUp;
        protected readonly Texture2D UpLeft;
        protected readonly Texture2D UpRight;
        
        private Song _swordHit;
        private Song _gunShot;
        private Song _collision;
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Item> AllItems;
        private readonly int _minimumDistanceToPickUpItem = 50;
        
        // Für Lebensanzeige
        private readonly Texture2D _whitePixel;

        protected readonly Random Random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
        
        // FPS
        private int _frameCount = 0;
        private double _elapsedTime = 0.0;
        private int _fps = 0;
        
        // Level Time und Bonuszeit Variablen
        protected double BonusTime;
        protected readonly Texture2D BannerTexture;




        // base is the input handler
        protected InGameScene() 
        {
            Globals.World = new World(Vector2.Zero);

            _keysTexture = Globals.Content.Load<Texture2D>("keys");
            BannerTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");

            Font = Globals.Content.Load<SpriteFont>("font");

            if (this is TechDemoScene)
            {
                Globals.Trude = null;
            }
            else
            {
                Globals.Trude = new Trude(4, 1);
            }
            
            // Wall-Sprites
            Down = Globals.Content.Load<Texture2D>("WallSprites/down");
            SmallDown = Globals.Content.Load<Texture2D>("WallSprites/smallDown");
            DownLeft = Globals.Content.Load<Texture2D>("WallSprites/downLeft");
            DownRight = Globals.Content.Load<Texture2D>("WallSprites/downRight");
            MidPiece = Globals.Content.Load<Texture2D>("WallSprites/midPiece");
            SmallMidPiece = Globals.Content.Load<Texture2D>("WallSprites/smallMidPiece");
            Up = Globals.Content.Load<Texture2D>("WallSprites/up");
            SmallUp = Globals.Content.Load<Texture2D>("WallSprites/smallUp");
            UpLeft = Globals.Content.Load<Texture2D>("WallSprites/upLeft");
            UpRight = Globals.Content.Load<Texture2D>("WallSprites/upRight");

            // Sound laden (used here: swordHit, gunShot, collision
            _swordHit = Globals.Content.Load<Song>("footstep_normal");
            _gunShot = Globals.Content.Load<Song>("footstep_normal");
            _collision = Globals.Content.Load<Song>("footstep_normal");

            // Spieler und Welt initialisieren
            AllItems = [];       
            // Weißes Pixel erstellen
            _whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
            _whitePixel.SetData([Color.White]);
            _lifelineTexture = Globals.Content.Load<Texture2D>("LifelineBackground");
            _itemBackgroundTexture = Globals.Content.Load<Texture2D>("PotionBackground");
            
            // Random-Objekt:
            Random = new Random();
            
            // Console.WriteLine($"Player instance in InGameScene: {player.GetHashCode()}");
        
            ActiveExplosions = [];
            _circleTexture = CreateCircle((int)100, Color.Red, Globals.Graphics.GraphicsDevice);
            FireExplosionTexture = Globals.Content.Load<Texture2D>("FireCastExplosion_96x96");
            
            Enemies = [];
        }

        public virtual void Update()
        {
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            
            // PLAYER
            if (Globals.Player.lifePoints <= 0)
            {
                Globals.Player.lifePoints = 0;
                Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;
                return;
            }
            
            if (_dash > 0)
            {
                _dash--;
                Globals.Player.moveIfPossible(_lmx * 10, _lmy * 10, Globals.World, Globals.TileManager);   // actual dash: dash distance = _dash * 20
                if (_dash == 0) { Globals.Player.vulnarable = true; _dash = -200; } // start cooldown for 200 frames
            }
            else
            {
                Globals.Player.Update();
                if (keyboardState.IsKeyDown(Keys.W)) Globals.Player.moveIfPossible(_lmx=0, _lmy=-3, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(Keys.S)) Globals.Player.moveIfPossible(_lmx=0, _lmy=3, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(Keys.A)) Globals.Player.moveIfPossible(_lmx=-3, _lmy=0, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(Keys.D)) Globals.Player.moveIfPossible(_lmx=3, _lmy=0, Globals.World, Globals.TileManager);
                if (_dash < 0) _dash++; // cooldown
            }
            
            // TRUDE
            if (Globals.Trude != null)
            {
                Globals.Trude.Update();
            }
            
            
            // EXPLOSIONS
            UpdateAllExplosions();
            
            // KEYBOARD
            //CheckAllKeyboardInputs(keyboardState);

            if (Globals.Trude != null)
            {
                Globals.Input.HandleKeyInput(keyboardState, Keys.O, Globals.Trude.ToggleIfTrudeIsWherePlayerIs); //Toggle?
                Globals.Input.HandleKeyInput(keyboardState, Keys.Z, Globals.Trude.Revive);
                Globals.Input.HandleKeyInput(keyboardState, Keys.T, () => { Globals.Trude.lifePoints -= 75; });
            }

            Globals.Input.HandleKeyInput(keyboardState, Keys.L, () => { Globals.Player.lifePoints -= 30; Globals.AchievementsScene.SetUnantastbarDidGetDamage();});
            // Globals.Input.HandleKeyInput(keyboardState, Keys.P, () => _game.Pause());                 // ins pause menü
            Globals.Input.HandleKeyInput(keyboardState, Keys.Space, ChangeScene);            // zwischen Level und Room wechseln
            Globals.Input.HandleKeyInput(keyboardState, Keys.LeftControl, StartDashing);
            Globals.Input.HandleKeyInput(keyboardState, Keys.M, Globals.SaveInGameData);                       // Spiel speichern
            Globals.Input.HandleKeyInput(keyboardState, Keys.H, HandlePotionCasting); // Trank nutzen. (Funktioniert jetzt auch im Hauptraum.)
            Globals.Input.HandleKeyInput(keyboardState, Keys.C, HandleSpellCasting);
            //HandleKeyInput(keyboardState, Keys.R, () => { _activeScene = Scenes.PUZZLE });
            // check all Keyboeard Inputs, like "T" to decrease lifebpoints from trude
           // CheckAllKeyboardInputs(Keyboard.GetState());
           

            // MOUSE
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            Globals.Input.HandleMouseInputWithRepeat(mouseState, InputHandler.MouseButton.Left, Attacking, 5f);
            if (mouseState.LeftButton == ButtonState.Released) Globals.Player.attacking = false;
            if (_kritCount > 0) _kritCount--;
            if (_kritCount == 0) Globals.Inventory.CurrentWeapon.Krit = false;
            
            foreach (var enemy in from enemyList in Enemies from enemy in new List<Enemy>(enemyList) where enemy.attackingThePlayer(Globals.Player.position) == true select enemy)
            {
                enemy.attackTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

                if (enemy.attackingThePlayer(Globals.Player.position) && enemy.attackTimer <= 0f)
                {
                    Globals.Player.lifePoints -= enemy._damage; // Damage the player
                    enemy.attackTimer = enemy.attackCooldown; // Reset the cooldown timer
                        
                    // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                    Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                }
            }
 
            CalculateFPS();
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
                                Globals.TileManager.Unregister(enemy);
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
        private void UpdateAllExplosions()
        {
            for (int i = ActiveExplosions.Count - 1; i >= 0; i--)
            {
                ActiveExplosions[i].Update();
                if (ActiveExplosions[i].IsFinished)
                {
                    ActiveExplosions.RemoveAt(i);
                }
            }
        }

        private void Attacking()
        {
            Globals.Player.attacking = true;
            
            // Logic for attacking Trude specifically:
            if (Globals.Trude != null)
            {
                var distanceToTrude = MathUtils.GetDistance(Globals.Trude.GetPosition(), Globals.World.position + Globals.Player.position);
                if (distanceToTrude <= Globals.Inventory.CurrentWeapon.Range && !Globals.Trude.CheckTrudeKO() &&
                    Globals.Trude.CheckIfTrudeIsInSameRoom())
                {
                    Console.WriteLine("Trude in Range of Weapon.");
                    // play correct sound
                    Globals.SoundManager._weaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType].Play();
                    if (Globals.Trude.lifePoints > 0)
                    {
                        // krit?
                        int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                        if (i > 8)
                        {
                            Globals.Inventory.CurrentWeapon.Krit = true;
                            _kritCount = 90;
                        }
                        else Globals.Inventory.CurrentWeapon.Krit = false;

                        Globals.Trude.lifePoints -= Globals.Inventory.CurrentWeapon.Damage;
                        // Statistik Schaden gemacht erhöhen:
                        // statistics.RaiseStatistic(Globals.Inventory.CurrentWeapon._damage, StatisticsScene.StatisticType.DmgDone);
                    }
                    else
                    {
                        Globals.Trude.lifePoints = 0; // Trude auf K.O. setzen
                    }
                }
            }

            // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
            bool allEmpty = Enemies.All(innerList => !innerList.Any());
            if (allEmpty)
            {
                EnemiesAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
            }

            foreach (var enemyList in Enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                // Logic for attacking the enemy
                    var distanceToEnemy = MathUtils.GetDistance(enemy.position, Globals.World.position + Globals.Player.position);
                    if (distanceToEnemy <= Globals.Inventory.CurrentWeapon.Range)
                    {
                        // play correct sound
                        Globals.SoundManager._weaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType].Play();
                        if (enemy.lifePoints > 0)
                        {
                            // krit ???
                            int i = _kritRnd.Next(1, 10); // creates a number between 1 and 10
                            if (i > 8)
                            {
                                Globals.Inventory.CurrentWeapon.Krit = true;
                                _kritCount = 90;
                            }
                            else Globals.Inventory.CurrentWeapon.Krit = false;

                            enemy.lifePoints -= Globals.Inventory.CurrentWeapon.Damage;
                            // Statistik Schaden gemacht erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(Globals.Inventory.CurrentWeapon.Damage,
                                StatisticsScene.StatisticType.DmgDone);
                        }
                        else
                        {
                            enemyList.Remove(enemy);
                            Globals.TileManager.Unregister(enemy);
                            // Statistik Gegner getötet erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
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

        protected virtual void ChangeScene() {}

        public virtual void Draw(SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            Globals.Player.Draw(spriteBatch, Globals.World.position);
            if (Globals.Trude != null) Globals.Trude.Draw(Globals.GameTime, spriteBatch, Globals.World.position);
            Globals.SpriteBatch.DrawString(Font, $"FPS: {_fps}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 70, Globals.Graphics.GraphicsDevice.Viewport.Height - 20), Color.White);

            
            // Der rote Kreis der die Richtung anpasst
            if (Globals.Player.attacking == true)
                if (Globals.Inventory.CurrentWeapon.WeaponType != WeaponType.Axe)
                {
                    spriteBatch.Draw(_circleTexture,
                        ScreenManager.currentCenter, null,
                        new Color(255, 255, 255, 40), 0f, new Vector2(_circleTexture.Width / 2f, _circleTexture.Height / 2f),
                        1f, SpriteEffects.None, 0f);
                }
                else
                {
                    spriteBatch.Draw(_circleTexture,
                        ScreenManager.currentCenter, null,
                        new Color(255, 255, 255, 40), 0f, new Vector2(_circleTexture.Width / 2f, _circleTexture.Height / 2f),
                        1f, SpriteEffects.None, 0f);
                }
            
            
            DrawInventory(spriteBatch);
            DrawHud(spriteBatch);
            DrawItems(spriteBatch);
        }

        private void DrawItems(SpriteBatch spriteBatch)
        {
            // Zeichne alle Items
            if (AllItems != null)
            {
                // Zeichne alle Items, die im Raum liegen
                foreach (var item in AllItems)
                {
                    if (item is Weapon weapon)
                    {
                        weapon.Draw(spriteBatch, position: (item.ItemPosition - Globals.World.position).ToNumerics());
                    }
                    else
                    {
                        spriteBatch.Draw(item.ItemTexture, item.ItemPosition - Globals.World.position, null, Color.White, 0f,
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
                
                Globals.Inventory.CurrentWeapon.Draw(spriteBatch, position: currentWeaponPosition.ToNumerics(), rotation: Globals.Inventory.CurrentWeapon.angle, effects: Globals.Player.goLeft);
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
            spriteBatch.Draw(_whitePixel, backgroundRect, Color.Gray);
            
            // Lebensbalken (grün)
            int lifeBarWidth = (int)(200 * ((float)Globals.Player.lifePoints / Globals.Player.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, lifeBarWidth, 20);
            spriteBatch.Draw(_whitePixel, lifeBarRect, Color.Green);
            
            
            // LevelTimer malen (eingefügt im Zuge des Sammeln der Statistiken):
            if (Globals.CurrentlyActiveScene.activeScene != Scenes.TECHDEMO)
            {
                Rectangle backgroundLevelTimer = new Rectangle((int)Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0, 150, 20);
                spriteBatch.Draw(_whitePixel, backgroundLevelTimer, Color.White);
                spriteBatch.DrawString(Globals.Content.Load<SpriteFont>("Font"), $" Level Zeit: {(float)Math.Round(SecondsPerLevel, 2)}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0), Color.Black);
            }
            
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
                    Globals.Inventory.CurrentWeapon.GetWeaponRectangle().Width / 2f,
                    Globals.Inventory.CurrentWeapon.GetWeaponRectangle().Height / 2f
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
            Vector2 textSize = Font.MeasureString(Globals.Inventory._currentWeaponSlot.ToString());
  
            // Anzahl der Schlüssel oben rechts hinmalen.
            spriteBatch.DrawString(Font, Globals.Inventory.countOfCurrentKeys.ToString(), new Vector2(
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
        
        public void CalculateFPS()
        {
        
            // Update elapsed time
            _elapsedTime += Globals.GameTime.ElapsedGameTime.TotalSeconds;
            _frameCount++;

            // Update FPS every second
            if (_elapsedTime >= 1.0)
            {
                _fps = _frameCount;
                _frameCount = 0;
                _elapsedTime -= 1.0;
            }
        }
        
        protected void ChangeScene(Door door)
        {
            
            if (this is RoomScene room)
            {
                if (room._chest.ChestOpened)
                {
                    BonusTime += Globals.CountdownTime; // Bonuszeit hinzufügen
                    Globals.CountdownTime = 0; // Timer stoppen
                    Console.WriteLine($"Bonuszeit hinzugefügt: {BonusTime}");
                }
            }
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.LEVEL)
            {
                Globals.RoomScene = new RoomScene();
                Globals.RoomScene.AdjustRoom(Globals.LevelScene, door);
                Globals.CurrentlyActiveScene.activeScene = Scenes.ROOM;
                Globals.InGameScene = Globals.RoomScene;
                Globals.CountdownTime += BonusTime;
                ResetTimer();
            }
            else if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM)
            {
                Globals.LevelScene.AdjustLevel();
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                Globals.InGameScene = Globals.LevelScene;
                BonusTime += Globals.CountdownTime;
                ResetTimer();
            }

            Globals.SaveInGameData();
        }

        protected void ResetTimer()
        {
            Globals.CountdownTime = Globals.InitialCountdownTime;
        }
    }
    
    
}
