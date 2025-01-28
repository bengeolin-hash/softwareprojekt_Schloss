using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ExceptionServices;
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
        
        // In dieser Liste sammeln wir, wie viele Gegner die Spielfigur und Trude in diesem Raum erledigt haben.
        // KillCounterPlayerAndTrude[0] = Anzahl erledigte Gegner Player.
        // KillCounterPlayerAndTrude[1] = Anzahl erledigte Gegner Trude.
        public static List<int> KillCounterPlayerAndTrude = new List<int>{0, 0};
        
        //
        public bool LevelFinished = false;
        //
        protected bool EnemiesAreAllDead = false;
        public List<List<Enemy>> Enemies; // list of lists of all enemy objects
        protected readonly List<Explosion> ActiveExplosions;  // In der Liste sind alle active Explosions, die im Raum passier (wichtig für Class Cast).
        protected readonly Texture2D FireExplosionTexture;
        private readonly Random _kritRnd = new Random();
        private int _kritCount = 0;
        private int _dash = 0;
        public static int _lmx; // last move x/y
        public static int _lmy; // last move x/y
        protected StatisticsScene Statistics;
        
        
        // dimensions of floor
        protected static int Left = 0;
        protected static int Top = 0;
        protected static int Bottom = 600; // Raumhöhe
        protected static int Right = 800;  // Raumweite
        
        protected int Scale = 5;
        
        private Song _swordHit;
        private Song _gunShot;
        private Song _collision;
        
        //
        StatusBar castCooldownBar;
        private int castCooldownValue;
        private int castMaxCooldown;
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Item> AllItems;
        protected readonly int MinimumDistanceToPickUpItem = 50;
        
        private readonly Texture2D _whitePixel;

        protected readonly Random Random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
        
        // FPS
        private int _frameCount = 0;
        private double _elapsedTime = 0.0;
        private int _fps = 0;
        
        // Level Time und Bonuszeit Variablen
        protected double BonusTime;
        protected readonly Texture2D BannerTexture;
        
        // Sprechblasen
        protected bool ToolTipActive;
        protected SpeechBubble[] SpeechBubbles;
        protected SpeechBubble CurrentSpeechBubble;
        public bool FirstPlaytrough = true;
        

        // base is the input handler
        protected InGameScene() 
        {
            Globals.World = new World(Vector2.Zero);

            _keysTexture = Globals.Content.Load<Texture2D>("keys");
            BannerTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
            Font = Globals.Content.Load<SpriteFont>("Font");

            if (this is TechDemoScene && Globals.Trude != null)
            {
                Globals.Trude.KickTrudeOutOfRoom();
                
                // Trude wird jetzt wieder in Game1 initialisiert.
                // Hier kann man sie einfach ausschalten.
                
                // Globals.Trude = null;
            }
            else
            {
                // Hier machen wir nichts, da es sich nicht um die Techdemo handelt.
                // Globals.Trude = new Trude(4, 1);
            }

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
            FireExplosionTexture = Globals.Content.Load<Texture2D>("FireCastExplosion_96x96");
            
            Enemies = [];
            castCooldownBar = new StatusBar(80, 7);

            ToolTipActive = true;
            Vector2 speechBubblePosition = new(Globals.Player.position.ToNumerics().X + 140,
                Globals.Player.position.ToNumerics().Y - 40);
            SpeechBubbles = [
                new SpeechBubble("W / A / S / D drücken\nzum bewegen", speechBubblePosition.ToNumerics()), // 0
                new SpeechBubble("Lauf zur Tür\nund\ndrück leerzeichen", speechBubblePosition.ToNumerics()), // 1
                new SpeechBubble("Trude bekämpfen", speechBubblePosition.ToNumerics()), // 2
                new SpeechBubble("Lauf zur Tür\nund\ndrück leerzeichen", speechBubblePosition.ToNumerics()), // 3

                new SpeechBubble("Mit der rechten Maustaste schlagen", speechBubblePosition.ToNumerics()), // 4
                
                new SpeechBubble("Erledige alle Gegner", speechBubblePosition.ToNumerics()), // 5
                new SpeechBubble("Zur Truhe laufen", speechBubblePosition.ToNumerics()), // 6
                new SpeechBubble("Truhe mit E öffnen", speechBubblePosition.ToNumerics()), // 7
                new SpeechBubble("Schlüssel wurde zum Inventar hinzugefügt", speechBubblePosition.ToNumerics()), // 8
                new SpeechBubble("Mit F\nrestliche Items\naufheben", speechBubblePosition.ToNumerics()), // 9
                new SpeechBubble("Kehre in\nden Hauptraum\nzurück", speechBubblePosition.ToNumerics()), // 10
                
                new SpeechBubble("Lauf zur\nGrößen Tür\nund\ndrücke E", speechBubblePosition.ToNumerics()), // 11
                new SpeechBubble("F drücken, um eine Eben höher zu laufen", speechBubblePosition.ToNumerics()), // 12
                new SpeechBubble("Das ganze Wiederholen bis man zum höchsten Level kommt", speechBubblePosition.ToNumerics()), // 13

                new SpeechBubble("H drücken, um den Heiltrank zu nutzen", speechBubblePosition.ToNumerics()), // 14
                new SpeechBubble("C drücken, um Zauber zu nutzen", speechBubblePosition.ToNumerics()), // 15
                
                new SpeechBubble("Zerstöre die\nStatue Vielleicht lässt\nsie was fallen", speechBubblePosition.ToNumerics()), // 16
            ];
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
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach oben"]) || keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach unten"]) ||
                    keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach links"]) || keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach rechts"]))
                {
                    if (!SpeechBubbles[1].AlreadyShown && this is LevelScene)
                    {
                        CurrentSpeechBubble = SpeechBubbles[1];
                        SpeechBubbles[0].AlreadyShown = true;
                    }
                }
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach oben"])) Globals.Player.moveIfPossible(_lmx=0, _lmy=-3, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach unten"])) Globals.Player.moveIfPossible(_lmx=0, _lmy=3, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach links"])) Globals.Player.moveIfPossible(_lmx=-3, _lmy=0, Globals.World, Globals.TileManager);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach rechts"])) Globals.Player.moveIfPossible(_lmx=3, _lmy=0, Globals.World, Globals.TileManager);
                if (_dash < 0) _dash++; // cooldown
            }
            
            // TRUDE
            if (this is not TechDemoScene)
               Globals.Trude.Update();
            
            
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
            Globals.Input.HandleKeyInput(keyboardState, Keys.P, () => Pause());                 // ins pause menü
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Raum wechseln"], ChangeScene);            // zwischen Level und Room wechseln
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Dash"], StartDashing);
            Globals.Input.HandleKeyInput(keyboardState, Keys.M, Globals.SaveInGameData);                       // Spiel speichern
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Heiltrank"], HandlePotionCasting); // Trank nutzen. (Funktioniert jetzt auch im Hauptraum.)
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Zauber"], HandleCasts);
            Globals.Inventory.CurrentCast.Update();
            //HandleKeyInput(keyboardState, Keys.R, () => { _activeScene = Scenes.PUZZLE });
            // check all Keyboeard Inputs, like "T" to decrease lifebpoints from trude
           // CheckAllKeyboardInputs(Keyboard.GetState());
           

            // MOUSE
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            Globals.Input.HandleMouseInputWithRepeat(mouseState, InputHandler.MouseButton.Left, Attacking, 5f);
            if (mouseState.LeftButton == ButtonState.Released) Globals.Player.attacking = false;
            if (_kritCount > 0) _kritCount--;
            if (_kritCount == 0) Globals.Inventory.CurrentWeapon.Krit = false;
            
            foreach (var enemyList in Enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                if (enemy.IsDead)
                {
                    enemyList.Remove(enemy);
                    Globals.TileManager.Unregister(enemy);
                    // Statistik Gegner getötet erhöhen:
                    Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                }
                
                enemy.attackTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

                if (enemy.AttackingThePlayer(Globals.Player.position) && enemy.attackTimer <= 0f)
                {
                    Globals.Player.lifePoints -= enemy._damage; // Damage the player
                    enemy.attackTimer = enemy.attackCooldown; // Reset the cooldown timer
                        
                    // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                    Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                }
            }
            
            // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
            bool allEmpty = Enemies.All(innerList => !innerList.Any());
            if (allEmpty)
            {
                EnemiesAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
            }
 
            CalculateFPS();
        }

        private void Pause()
        {
            Game1.Pause();
        }
        
        // Check if an enemy is within range
        public static bool IsEnemyInRange(float range, Rectangle enemyBounds)
        {
            // Calculate the center of the range (player position adjusted for world position)
            Vector2 rangeCenter = Globals.Player.position + Globals.World.position;

            // Check each corner of the rectangle to see if it lies within the circle
            Vector2[] corners = new Vector2[]
            {
                new Vector2(enemyBounds.Left, enemyBounds.Top),    // Top-left
                new Vector2(enemyBounds.Right, enemyBounds.Top),   // Top-right
                new Vector2(enemyBounds.Left, enemyBounds.Bottom), // Bottom-left
                new Vector2(enemyBounds.Right, enemyBounds.Bottom) // Bottom-right
            };

            // Check if any corner is within the range
            foreach (Vector2 corner in corners)
            {
                if (MathUtils.GetDistance(corner, rangeCenter) <= range)
                {
                    return true;
                }
            }

            // Check if the circle overlaps the rectangle's edges or is completely inside the rectangle
            if (rangeCenter.X >= enemyBounds.Left && rangeCenter.X <= enemyBounds.Right &&
                rangeCenter.Y >= enemyBounds.Top && rangeCenter.Y <= enemyBounds.Bottom)
            {
                return true;
            }

            return false; // No overlap
        }

        private void HandleCasts()
        {
            var currentCast = Globals.Inventory.CurrentCast;

            // Activate the ability if possible and enemies are in range
            currentCast.ActivateAbility();

            // Update the current cast (for timers)
            currentCast.Update();
        }

        public List<int> ReturnKillCounterPlayerTrude()
        {
            // Gibt die Liste mit der Anzahl der getöteten Gegner für Spielfigur und Trude zurück: 
            return KillCounterPlayerAndTrude;
        }
        
        /// <summary>
        /// Kill Counter für Spielfigur oder Trude erhöhen.
        /// </summary>
        /// <param name="index">0 = Zähler Spielfigur; 1 = Zähler Trude.</param>
        /// <param name="count">Wie viele Kills sollen angerechnet werden?</param>
        /// <returns>Void.</returns>
        public void SetKillCounterPlayerTrude(int index, int count)
        {
            KillCounterPlayerAndTrude[index] += count;
        }
        
        /// <summary>
        /// Zurücksetzen: Kill Counter für Spielfigur und Trude.
        /// </summary>
        /// <returns>Void.</returns>
        public void ResetKillCounterPlayerTrude()
        {
            KillCounterPlayerAndTrude[0] = 0;
            KillCounterPlayerAndTrude[1] = 0;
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
                    // Console.WriteLine("Trude in Range of Weapon.");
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
                        // StatisticsScene.RaiseStatistic(Globals.Inventory.CurrentWeapon.Damage, StatisticsScene.StatisticType.DmgDone);
                    }
                    else
                    {
                        Globals.Trude.lifePoints = 0; // Trude auf K.O. setzen
                    }
                }
            }

            foreach (var enemyList in Enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                // Logic for attacking the enemy
                    if (IsEnemyInRange(Globals.Inventory.CurrentWeapon.Range, enemy.currentBbox))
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
                            
                            // Wenn Enemy erledigt, dann zähle diesen Kill für die Spielfigur:
                            // (Wer am Ende eines Raumes mehr Kills hat, bekommt den Schlüssel.)
                            if (enemy.lifePoints <= 0)
                            {
                                Globals.InGameScene.SetKillCounterPlayerTrude(0, 1);
                                List<int> kills = Globals.InGameScene.ReturnKillCounterPlayerTrude();
                                Console.WriteLine($"Aktueller Killcounter -> Player {kills[0]} | {kills[1]} Trude");
                            }
                            // Statistik Schaden gemacht erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(Globals.Inventory.CurrentWeapon.Damage,
                                StatisticsScene.StatisticType.DmgDone);
                        }
                        else
                        {
                        }
                    }
            }
        }

        public void HandlePotionCasting()
        {

            if (Globals.Inventory.CurrentPotion.PotionType == PotionType.Healing)
            {
                Globals.Inventory.CurrentPotion.UseHealing();
                Globals.Inventory.CurrentPotion =
                    new Potion(PotionType.None, new(0, 0), ItemType.Potion); // Potion nach einmaligem Nutzen entfernen.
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
            Globals.Player.Draw(spriteBatch);
            if (Globals.Trude != null) Globals.Trude.Draw(Globals.GameTime, spriteBatch, Globals.World.position);
            Globals.SpriteBatch.DrawString(Font, $"FPS: {_fps}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 70, Globals.Graphics.GraphicsDevice.Viewport.Height - 20), Color.White);

            // DrawRangeIndicator(Globals.Player.position, Globals.Inventory.CurrentCast._range);

            // Der rote Kreis der die Richtung anpasst
            if (Globals.Player.attacking == true)
                DrawRangeIndicator(Globals.Player.position, Globals.Inventory.CurrentWeapon.Range);
 
            
            
            DrawItems(spriteBatch);
            DrawSpeechBubble();
            DrawHud(spriteBatch);
            DrawInventory(spriteBatch);
        }

        private void DrawSpeechBubble()
        {
            if (CurrentSpeechBubble is { AlreadyShown: false } && Globals.SavedInGameData.FirstPlaythrough)
                CurrentSpeechBubble.Draw();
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
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 10, Globals.Inventory.CurrentWeapon.Position.Y - 10);
                }
                else // Wenn der Spieler nach rechts schaut
                {
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 85, Globals.Inventory.CurrentWeapon.Position.Y - 10);;
                }
                
                Globals.Inventory.CurrentWeapon.Draw(spriteBatch, position: currentWeaponPosition.ToNumerics(), rotation: Globals.Inventory.CurrentWeapon.Angle, effects: Globals.Player.goLeft);
            }
        }
        
        
        private void DrawHud(SpriteBatch spriteBatch) 
        {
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
            
            Color castStatusBarColor = Globals.Inventory.CurrentCast.CastType == CastType.Fire ? Color.DarkRed : Color.Aqua; 
            
            // Hintergrund Cast
            if (Globals.Inventory.CurrentCast.CastType != CastType.None)
                castCooldownBar.Draw((float)Globals.Inventory.CurrentCast.cooldownTimer, Globals.Inventory.CurrentCast._cooldown, castStatusBarColor, new (10, Globals.Graphics.GraphicsDevice.Viewport.Height - 107));

            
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
            spriteBatch.Draw(_lifelineTexture, lifelinePosition, null, Color.White, 0, Vector2.Zero, 1, 0, 0.1f);

            
            
            
            // LevelTimer malen (eingefügt im Zuge des Sammeln der Statistiken):
            if (Globals.CurrentlyActiveScene.activeScene != Scenes.TECHDEMO)
            {
                Rectangle backgroundLevelTimer = new Rectangle((int)Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0, 150, 20);
                spriteBatch.Draw(_whitePixel, backgroundLevelTimer, Color.White);
                spriteBatch.DrawString(Globals.Content.Load<SpriteFont>("Font"), $" Level Zeit: {(float)Math.Round(SecondsPerLevel, 2)}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0), Color.Black);
            }
            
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
                
            // Anzahl der Schlüssel von Spielfigur oben rechts malen:
            // Hintergrund:
            spriteBatch.Draw(_keysTexture,
                new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - _keysTexture.Width / 2f , 10), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.0f, 1.0f), SpriteEffects.None, 0f);
            Vector2 textSize = Font.MeasureString(Globals.Inventory._currentWeaponSlot.ToString());
            // Anzahl der Schlüssel oben rechts hinschreiben:
            spriteBatch.DrawString(Font, Globals.Inventory.countOfCurrentKeys.ToString(), new Vector2(
                    Globals.Graphics.GraphicsDevice.Viewport.Width - textSize.X - 100, // 10px margin from the right
                    30 + textSize.Y // 10px margin from the bottom
                )
                , Color.Black);
            
            // Wenn Trude Schlüssel hat, malen wir die Anzahl direkt auf Trude:
            if (Globals.Inventory.countOfTrudesKeys > 0)
            {
                spriteBatch.Draw(_keysTexture,
                    Globals.Trude.GetPosition() - Globals.World.position, null, Color.White, 0f, Vector2.Zero,
                    new Vector2(0.6f, 0.6f), SpriteEffects.None, 0f);
                Vector2 textSizeTrude = Font.MeasureString(Globals.Inventory._currentWeaponSlot.ToString());
                // Anzahl der Schlüssel hinschreiben:
                spriteBatch.DrawString(Font, Globals.Inventory.countOfTrudesKeys.ToString(), new Vector2(
                    (Globals.Trude.GetPositionX() - Globals.World.position.X - textSizeTrude.X + 30),
                    (Globals.Trude.GetPositionY() - Globals.World.position.Y + 5 + textSizeTrude.Y)), Color.Black);
            }
            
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
        
        // Kreis für Radius anzeigen

        
        // Draws a non-filled circle
        public void DrawCircle(Vector2 center, float radius, int segments, Color color, Texture2D pixelTexture)
        {
            float angleStep = MathHelper.TwoPi / segments; // Angle between each point
            Vector2 previousPoint = center + new Vector2(radius, 0); // Start point on the circle

            for (int i = 1; i <= segments; i++)
            {
                // Calculate the next point
                float angle = angleStep * i;
                Vector2 currentPoint = center + new Vector2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius);

                // Draw line between the previous and current points
                DrawLine(previousPoint, currentPoint, color, pixelTexture);

                // Update the previous point
                previousPoint = currentPoint;
            }
        }

// Draws a line between two points
        private void DrawLine(Vector2 start, Vector2 end, Color color, Texture2D pixelTexture)
        {
            Vector2 edge = end - start;
            float angle = MathF.Atan2(edge.Y, edge.X);
            Globals.SpriteBatch.Draw(
                pixelTexture, 
                start, 
                null, 
                color, 
                angle, 
                Vector2.Zero, 
                new Vector2(edge.Length(), 1), 
                SpriteEffects.None, 
                0
            );
        }

// Usage Example
        public void DrawRangeIndicator(Vector2 itemPosition, float range)
        {
            int segments = 100; // Number of segments for the circle (higher = smoother)
            Color borderColor = Color.Aqua; // Color of the circle border

            // Ensure you have a single-pixel texture to use for drawing
            Texture2D pixel = CreatePixelTexture();

            // Draw the circle border
            DrawCircle(itemPosition, range, segments, borderColor, pixel);
        }

// Creates a 1x1 white texture (needed to draw lines)
        private Texture2D CreatePixelTexture()
        {
            Texture2D texture = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
            texture.SetData(new[] { Color.White });
            return texture;
        }
    }
    
}
