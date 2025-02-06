using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        private Door _enterDoor;

        protected bool EnemiesAreAllDead = false;
        private readonly Random _kritRnd = new Random();
        private int _kritCount = 0;
        private int _dash = 0;
        public static int _lmx; // last move x/y
        public static int _lmy; // last move x/y
        protected StatisticsScene Statistics;
        
        public List<Enemy> ListOfEnemies;
        
        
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
        SimpleFps fps;

        
        // Level Time und Bonuszeit Variablen
        public static double BonusTime;
        protected readonly Texture2D BannerTexture;
        
        // Sprechblasen
        protected bool ToolTipActive;
        protected SpeechBubble[] SpeechBubbles;
        protected SpeechBubble CurrentSpeechBubble;
        public bool FirstPlaytrough = true;
        
        // Geist
        private Ghost _helperGhost;
        private bool _ghostCalled = false;
        private StarPointer _starPointer = new StarPointer();

        
        protected Rectangle RoomArea;

        

        // base is the input handler
        protected InGameScene() 
        {
            Globals.World = new World(Vector2.Zero);

            _keysTexture = Globals.Content.Load<Texture2D>("keys");
            BannerTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
            Font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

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
            
            castCooldownBar = new StatusBar(80, 7);

            ListOfEnemies = [];
            // Globals.Trude = new Trude(4, 1);
            ToolTipActive = true;
            
            UpdateSpeechBubble();
            Globals.TileManager = new TileManager(100);
            SimpleFps fps = new SimpleFps();

        }

        public void UpdateSpeechBubble()
        {
            
            Vector2 speechBubblePosition = new(Globals.Player.Position.ToNumerics().X + 140,
                Globals.Player.Position.ToNumerics().Y - 40);
            
            SpeechBubbles = [
                new SpeechBubble($"{InputHandler.KeyBindings["Nach oben"]} / {InputHandler.KeyBindings["Nach unten"]} / {InputHandler.KeyBindings["Nach links"]} / {InputHandler.KeyBindings["Nach rechts"]} drücken\nzum bewegen", speechBubblePosition.ToNumerics()), // 0
                new SpeechBubble($"Lauf zur Tür\nund\ndrück {InputHandler.KeyBindings["Raum wechseln"]}", speechBubblePosition.ToNumerics()), // 1
                new SpeechBubble("Trude bekämpfen", speechBubblePosition.ToNumerics()), // 2
                new SpeechBubble("Lauf zur Tür\nund\ndrück leerzeichen", speechBubblePosition.ToNumerics()), // 3

                new SpeechBubble("Mit der rechten Maustaste schlagen", speechBubblePosition.ToNumerics()), // 4
                
                new SpeechBubble("Erledige alle Gegner", speechBubblePosition.ToNumerics()), // 5
                new SpeechBubble("Zur Truhe laufen", speechBubblePosition.ToNumerics()), // 6
                new SpeechBubble($"Truhe mit {InputHandler.KeyBindings["Truhe öffnen"]} öffnen", speechBubblePosition.ToNumerics()), // 7
                new SpeechBubble("Schlüssel wurde zum Inventar hinzugefügt", speechBubblePosition.ToNumerics()), // 8
                new SpeechBubble($"Mit {InputHandler.KeyBindings["Item aufheben"]}\nrestliche Items\naufheben", speechBubblePosition.ToNumerics()), // 9
                new SpeechBubble("Kehre in\nden Hauptraum\nzurück", speechBubblePosition.ToNumerics()), // 10
                
                new SpeechBubble($"Lauf zur\nGrößen Tür\nund\ndrücke {InputHandler.KeyBindings["Zum nächsten Level"]}", speechBubblePosition.ToNumerics()), // 11
                new SpeechBubble($"{InputHandler.KeyBindings["Zum nächsten Level"]} drücken, um eine Eben höher zu laufen", speechBubblePosition.ToNumerics()), // 12
                new SpeechBubble("Das ganze Wiederholen bis man zum höchsten Level kommt", speechBubblePosition.ToNumerics()), // 13

                new SpeechBubble($"{InputHandler.KeyBindings["Heiltrank"]} drücken, um den Heiltrank zu nutzen", speechBubblePosition.ToNumerics()), // 14
                new SpeechBubble($"{InputHandler.KeyBindings["Zauber"]} drücken, um Zauber zu nutzen", speechBubblePosition.ToNumerics()), // 15
                
                new SpeechBubble("Zerstöre die\nStatue Vielleicht lässt\nsie was fallen", speechBubblePosition.ToNumerics()), // 16
            ];

            fps = new SimpleFps();
        } 

        public virtual void Update()
        {
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            
            fps.Update();
            
            // PLAYER
            if (Globals.Player.LifePoints <= 0)
            {
                Globals.Player.LifePoints = 0;
                Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;
                return;
            }
            
            if (_dash > 0)
            {
                _dash--;
                Globals.Player.MoveIfPossible(_lmx * 10, _lmy * 10);   // actual dash: dash distance = _dash * 20
                if (_dash == 0) { Globals.Player.Vulnarable = true; _dash = -200; } // start cooldown for 200 frames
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
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach oben"])) Globals.Player.MoveIfPossible(_lmx=0, _lmy=-Globals.Player.Speed);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach unten"])) Globals.Player.MoveIfPossible(_lmx=0, _lmy=Globals.Player.Speed);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach links"])) Globals.Player.MoveIfPossible(_lmx=-Globals.Player.Speed, _lmy=0);
                if (keyboardState.IsKeyDown(InputHandler.KeyBindings["Nach rechts"])) Globals.Player.MoveIfPossible(_lmx=Globals.Player.Speed, _lmy=0);
                if (_dash < 0) _dash++; // cooldown
            }
            
            // TRUDE
            if (this is not TechDemoScene)
               Globals.Trude.Update();
            
            
            // KEYBOARD
            //CheckAllKeyboardInputs(keyboardState);

            if (Globals.Trude != null)
            {
                Globals.Input.HandleKeyInput(keyboardState, Keys.O, Globals.Trude.ToggleIfTrudeIsWherePlayerIs); //Toggle?
                Globals.Input.HandleKeyInput(keyboardState, Keys.Z, Globals.Trude.Revive);
                Globals.Input.HandleKeyInput(keyboardState, Keys.T, () => { Globals.Trude.lifePoints -= 75; });
            }

            // Globals.Input.HandleKeyInput(keyboardState, Keys.L, () => { Globals.Player.LifePoints -= 30; Globals.AchievementsScene.SetUnantastbarDidGetDamage();});
            Globals.Input.HandleKeyInput(keyboardState, Keys.L, ActionL);
            Globals.Input.HandleKeyInput(keyboardState, Keys.P, Pause);                 // ins pause menü
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Raum wechseln"], ChangeScene);            // zwischen Level und Room wechseln
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Dash"], StartDashing);
            Globals.Input.HandleKeyInput(keyboardState, Keys.M, Globals.SaveInGameData);                       // Spiel speichern
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Heiltrank"], HandlePotionCasting); // Trank nutzen. (Funktioniert jetzt auch im Hauptraum.)
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Zauber"], HandleCasts);
            //Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Geist rufen"], CallGhost);            // zwischen Level und Room wechseln

            Globals.Inventory.CurrentCast.Update();

            // Update the timer
            _timeSinceLastGhostFight += Globals.GameTime.ElapsedGameTime.TotalSeconds;
            
            if (_ghostCalled)
            {
                _helperGhost.Update(RoomArea, _starPointer);
                
                // Call GhostFight only if the cooldown has passed
                if (_timeSinceLastGhostFight >= _ghostFightCooldown)
                {
                    GhostFight();
                    _timeSinceLastGhostFight = 0.0; // Reset the timer
                }

                // Prüfe alle Geister, ob sie angeklickt wurden...
                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    _helperGhost.CheckMouseAndHighlight(_starPointer);
                }
            }

            
            //HandleKeyInput(keyboardState, Keys.R, () => { _activeScene = Scenes.PUZZLE });
            // check all Keyboeard Inputs, like "T" to decrease lifebpoints from trude
           // CheckAllKeyboardInputs(Keyboard.GetState());

            // MOUSE
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown

            Globals.Inventory.CurrentWeapon._timeSinceLastAttack +=
                (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            
            switch (mouseState)
            {
                case { LeftButton: ButtonState.Pressed } when Globals.Inventory.CurrentWeapon._timeSinceLastAttack >= Globals.Inventory.CurrentWeapon._attackCooldown:
                    Attacking();
                    Globals.Inventory.CurrentWeapon._timeSinceLastAttack = 0;
                    break;
                case { LeftButton: ButtonState.Released }:
                    Globals.Player.attacking = false;
                    break;
            }


            // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
            if (ListOfEnemies.Count == 0)
            {
                EnemiesAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
            }
            
        }

        // Timer für den Geist-Ruf
        private double _ghostCallCooldown = 10.0; // 10 Sekunden Cooldown
        private double _ghostActiveTime = 13.0; // 13 Sekunden aktiv
        private double _lastGhostCallTime = -10.0; // Initialwert, damit der Geist sofort gerufen werden kann

        // Timer for GhostFight cooldown
        private double _ghostFightCooldown = .1; // 1 second cooldown
        private double _timeSinceLastGhostFight = 0.0; // Time since last GhostFight call
        
        private void CallGhost()
        {
            double currentTime = Globals.GameTime.TotalGameTime.TotalSeconds;

            // Überprüfen, ob der Cooldown abgelaufen ist
            if (currentTime - _lastGhostCallTime >= _ghostCallCooldown)
            {
                _ghostCalled = true;
                _helperGhost = new Ghost(Globals.Player.Position + Globals.World.Position + new Vector2(100, 100));
                _lastGhostCallTime = currentTime;

                // Starte einen Timer, um den Geist nach 13 Sekunden zu deaktivieren
                Task.Delay(TimeSpan.FromSeconds(_ghostActiveTime)).ContinueWith(_ =>
                {
                    _ghostCalled = false;
                });
            }
        }

        private void GhostFight()
        {
            foreach (var enemy in ListOfEnemies.Where(enemy => CollisonManager.CheckCollisionRectangle(_helperGhost.CurrentBbox, enemy.CurrentBbox)))
            {
                enemy.LifePoints -= _helperGhost.GetDamageValue();
                enemy.ShowDamage(_helperGhost.GetDamageValue());
            }

            if (CollisonManager.CheckCollisionRectangle(_helperGhost.CurrentBbox, Globals.Trude.GetBoundingBox()) && !Globals.Trude.CheckTrudeKO())
            {
                Globals.Trude.lifePoints -= _helperGhost.GetDamageValue();
                Globals.Trude.ShowDamage(_helperGhost.GetDamageValue());
            }
        }

        private void Pause()
        {
            Game1.Pause();
        }
        
        // Check if an enemy is within range
        public static bool IsEnemyInRange(float range, Rectangle object2, Vector2? object1 = null)
        {
            Vector2 rangeCenter;
            
            // Calculate the center of the range (player position adjusted for world position)
            if (object1 == null)
                rangeCenter = Globals.Player.Position + Globals.World.Position;
            else
                rangeCenter = (Vector2)object1;
            

            // Check each corner of the rectangle to see if it lies within the circle
            Vector2[] corners = new Vector2[]
            {
                new Vector2(object2.Left, object2.Top),    // Top-left
                new Vector2(object2.Right, object2.Top),   // Top-right
                new Vector2(object2.Left, object2.Bottom), // Bottom-left
                new Vector2(object2.Right, object2.Bottom) // Bottom-right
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
            if (rangeCenter.X >= object2.Left && rangeCenter.X <= object2.Right &&
                rangeCenter.Y >= object2.Top && rangeCenter.Y <= object2.Bottom)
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
        

        private HashSet<Enemy> attackedEnemies = new HashSet<Enemy>();

        private void Attacking()
        {
            Globals.Player.attacking = true;
            attackedEnemies.Clear(); // Leeren zu Beginn des Angriffs

            
            // Logic for attacking Trude specifically:
            if (IsEnemyInRange(Globals.Inventory.CurrentWeapon.Range, Globals.Trude.GetBoundingBox()) && !Globals.Trude.CheckTrudeKO() &&
                Globals.Trude.CheckIfTrudeIsInSameRoom())
            {
                // play correct sound
                Globals.SoundManager.WeaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType].Play();

                var damage = Globals.Inventory.CurrentWeapon.GetDamageOfThisWeapon();
                
                // Kritische Treffer
                if (Globals.Inventory.CurrentWeapon.DoCriticalDamage())
                {
                    damage *= Globals.Inventory.CurrentWeapon.CriticalDamageMultiplier;
                }
                
                Globals.Trude.lifePoints -= (int)damage;
                Globals.Trude.ShowDamage((int)damage);

                
                // Statistik Schaden gemacht erhöhen:
                Globals.StatisticsScene.RaiseStatistic((int)Globals.Inventory.CurrentWeapon.Damage, StatisticsScene.StatisticType.DmgDone);
            }

            foreach (var enemy in ListOfEnemies.ToList())
            {
                // Logic for attacking the enemy
                if (!IsEnemyInRange(Globals.Inventory.CurrentWeapon.Range, enemy.GetBoundingBox())) continue;
                
                if (!attackedEnemies.Contains(enemy))
                {
                    var damage = Globals.Inventory.CurrentWeapon.GetDamageOfThisWeapon();
                    
                    // Kritische Treffer
                    if (Globals.Inventory.CurrentWeapon.DoCriticalDamage())
                    {
                        damage *= Globals.Inventory.CurrentWeapon.CriticalDamageMultiplier;
                    }
                    
                    enemy.LifePoints -= (int)damage;
                    enemy.ShowDamage((int)damage);

                    attackedEnemies.Add(enemy); // Speichert den Gegner, damit er nicht erneut getroffen wird
                                    
                    // play correct sound
                    Globals.SoundManager.WeaponSoundEffects[Globals.Inventory.CurrentWeapon.WeaponType].Play();
                    
                    // Statistik Schaden gemacht erhöhen:
                    Globals.StatisticsScene.RaiseStatistic((int)damage,
                        StatisticsScene.StatisticType.DmgDone);
                }
                
                    
                // Wenn Enemy erledigt, dann zähle diesen Kill für die Spielfigur:
                // (Wer am Ende eines Raumes mehr Kills hat, bekommt den Schlüssel.)
                if (enemy.IsDead)
                {
                    Globals.InGameScene.SetKillCounterPlayerTrude(0, 1);
                    List<int> kills = Globals.InGameScene.ReturnKillCounterPlayerTrude();
                    Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.EnemysKilled);
                    // Console.WriteLine($"Aktueller Killcounter -> Player {kills[0]} | {kills[1]} Trude");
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
            Globals.Player.Vulnarable = false;
        }

        // Key für Testzwecke:
        private void ActionL()
        {
            Globals.Inventory.CountOfCurrentKeys += 1;
            Globals.Level += 1;
        }

        protected virtual void ChangeScene()
        {
            Globals.Player.Speed = Globals.Player.OriginalSpeed;
        }
        

        public virtual void Draw(SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            Globals.Player.Draw(spriteBatch);
            if (this is not TechDemoScene) Globals.Trude.Draw(Globals.GameTime, spriteBatch, Globals.World.Position);
            
            fps.DrawFps(new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 100, Globals.Graphics.GraphicsDevice.Viewport.Height - 30));
            
            // Der rote Kreis der die Richtung anpasst
            if (Globals.Player.attacking)
                DrawRangeIndicator(Globals.Player.Position, Globals.Inventory.CurrentWeapon.Range);

            if (_ghostCalled)
            {
                _helperGhost.Draw();
            }
            Globals.Inventory.CurrentCast.DrawAnimation();
            
            DrawItems(spriteBatch);
            // DrawSpeechBubble();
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
                        weapon.Draw(spriteBatch, position: (item.ItemPosition - Globals.World.Position).ToNumerics());
                    }
                    else
                    {
                        if (item is Cast cast && cast.CastType == CastType.Bloodthirst)
                        {
                            spriteBatch.Draw(item.ItemTexture, item.ItemPosition - Globals.World.Position, null, Color.White, 0f,
                                Vector2.Zero, 5f, SpriteEffects.None, 0f);
                        }
                        else
                        {
                            spriteBatch.Draw(item.ItemTexture, item.ItemPosition - Globals.World.Position, null, Color.White, 0f,
                                Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                        }
                        
                    }
                }
            }
        }
        
        private void DrawInventory(SpriteBatch spriteBatch)
        {
            // Die aktuell im "Inventory" ausgerüstete Waffe auf der Spielfigur malen
            if (Globals.Inventory.CurrentWeapon != null)
            {
                Vector2 currentWeaponPosition = Globals.Player.Position;
                Globals.Player.attacking = Globals.Inventory.CurrentWeapon.Attack(Globals.Player.attacking);   // change weapon properties according to attack stage

                if (Globals.Player.IsFacingLeft)
                {
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 10, Globals.Inventory.CurrentWeapon.Position.Y - 10);
                }
                else // Wenn der Spieler nach rechts schaut
                {
                    currentWeaponPosition += new Vector2(-Globals.Inventory.CurrentWeapon.Position.X + 85, Globals.Inventory.CurrentWeapon.Position.Y - 10);;
                }
                
                Globals.Inventory.CurrentWeapon.Draw(spriteBatch, position: currentWeaponPosition.ToNumerics(), rotation: Globals.Inventory.CurrentWeapon.Angle, effects: Globals.Player.IsFacingLeft);
            }
        }
        
        
        private void DrawHud(SpriteBatch spriteBatch) 
        {
            //Console.WriteLine($"[DEBUG] BonusTime: {BonusTime}, CountdownTime: {Globals.CountdownTime}");
            // Timer im Hauptraum - BonusZeit wird gezeigt
            Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
            spriteBatch.Draw(BannerTexture, bannerPosition, Color.White);
            string timerText = ($"Timer: {Math.Ceiling(Globals.CountdownTime)} Sekunden");
            spriteBatch.DrawString(Font, timerText, new Vector2(360, 25), Color.Black);
            string bonusText = ($"Bonuszeit: {Math.Ceiling(BonusTime)} Sekunden");
            spriteBatch.DrawString(Font, bonusText, new Vector2(345, 43), Color.Black);
            
            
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
            {
                if (Globals.Inventory.CurrentCast.IsCastActive)
                {
                    castCooldownBar.Draw((float)Globals.Inventory.CurrentCast.AbilityTimer, (int)Globals.Inventory.CurrentCast.CastDuration, castStatusBarColor, new (10, Globals.Graphics.GraphicsDevice.Viewport.Height - 107));
                }
                else
                {
                    castCooldownBar.Draw((float)Globals.Inventory.CurrentCast.CooldownTimer, Globals.Inventory.CurrentCast.CooldownDuration, Color.Brown, new (10, Globals.Graphics.GraphicsDevice.Viewport.Height - 107));
                }
            }

            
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
            
            // LevelTimer + aktuelles Level malen (eingefügt im Zuge des Sammeln der Statistiken):
            if (Globals.CurrentlyActiveScene.activeScene != Scenes.TECHDEMO)
            {
                SpriteFont font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
                Rectangle backgroundLevelTimer = new Rectangle((int)Globals.Graphics.GraphicsDevice.Viewport.Width - 250, 0, 250, 20);
                spriteBatch.Draw(_whitePixel, backgroundLevelTimer, Color.White);
                spriteBatch.DrawString(font, $" Level Zeit: {(float)Math.Round(SecondsPerLevel, 2)}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 150, 0), Color.Black);
                spriteBatch.DrawString(font, $" Level: {Globals.Level}", new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - 250, 0), Globals.Inventory.CurrentWeapon.GetColorOfWeaponFromGrade());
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
                Globals.Inventory.CurrentCast.CastType == CastType.Bloodthirst ? new Vector2(slotCenter.X + 4, slotCenter.Y + 15) : slotCenter,              
                null,             
                Color.White,  
                0f,    
                itemOrigin,
                Globals.Inventory.CurrentCast.CastType == CastType.Bloodthirst ? new Vector2(6, 6) : new Vector2(1.5f, 1.5f),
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
                var hudWeapon = new Weapon(Globals.Inventory.CurrentWeapon.WeaponType, slotCenter.ToNumerics(), ItemType.Weapon, Globals.Inventory.CurrentWeapon.weaponGradeOfThisWeapon);
                hudWeapon.Draw(spriteBatch, position: slotCenter.ToNumerics(), rotation: 0f, scale: new(2.5f, 2.5f));
            }
                
            // Anzahl der Schlüssel von Spielfigur oben rechts malen:
            // Hintergrund:
            spriteBatch.Draw(_keysTexture,
                new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width - _keysTexture.Width / 2f , 10), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.0f, 1.0f), SpriteEffects.None, 0f);
            Vector2 textSize = Font.MeasureString(Globals.Inventory.CurrentWeaponSlot.ToString());
            // Anzahl der Schlüssel oben rechts hinschreiben:
            spriteBatch.DrawString(Font, Globals.Inventory.CountOfCurrentKeys.ToString(), new Vector2(
                    Globals.Graphics.GraphicsDevice.Viewport.Width - textSize.X - 100, // 10px margin from the right
                    30 + textSize.Y // 10px margin from the bottom
                )
                , Color.Black);
            
            // Wenn Trude Schlüssel hat, malen wir die Anzahl direkt auf Trude:
            if (Globals.Inventory.CountOfTrudesKeys > 0 && Globals.Trude.CheckIfTrudeIsInSameRoom())
            {
                spriteBatch.Draw(_keysTexture,
                    Globals.Trude.GetPosition() - Globals.World.Position, null, Color.White, 0f, Vector2.Zero,
                    new Vector2(0.6f, 0.6f), SpriteEffects.None, 0f);
                Vector2 textSizeTrude = Font.MeasureString(Globals.Inventory.CurrentWeaponSlot.ToString());
                // Anzahl der Schlüssel hinschreiben:
                spriteBatch.DrawString(Font, Globals.Inventory.CountOfTrudesKeys.ToString(), new Vector2(
                    (Globals.Trude.GetPositionX() - Globals.World.Position.X - textSizeTrude.X + 30),
                    (Globals.Trude.GetPositionY() - Globals.World.Position.Y + 5 + textSizeTrude.Y)), Color.Black);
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
            Console.WriteLine($"[Before] BonusTime: {BonusTime}, CountdownTime: {Globals.CountdownTime}");

            if (this is RoomScene room)
            {
                if (room.Chest.ChestOpened)
                {
                    if (room.Chest.PlayerWon)    // Bonus Zeit wird erst hinzugefügt wenn der Spieler in dem Raum gewinnt.
                    {
                        BonusTime += Globals.CountdownTime; // Bonuszeit hinzufügen
                    }
                    Globals.CountdownTime = 0; // Timer stoppen
                    // Console.WriteLine($"Bonuszeit hinzugefügt: {BonusTime}");
                    
                    ResetTimer();
                }
                
                Globals.LevelScene.AdjustLevel(Globals.LevelScene._enterDoor);
                Globals.LevelScene = new LevelScene(4);
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                Globals.InGameScene = Globals.LevelScene;
                //BonusTime += Globals.CountdownTime;
            }
            else if (this is LevelScene)
            {
                _enterDoor = door;
                Globals.DofLastUsedDoor = door.GetRoomID(); // Wir setzen den als letztes betretenen Raum auf diesen Raum.
                // Console.WriteLine($"Die letzte betretene Tür ist jetzt: {Globals.DofLastUsedDoor}");
                // Wenn die Truhe in dem Raum schon offen ist, passiert nichts:
                if (Globals.TestIfRoomIdChestWasOpened(Globals.DofLastUsedDoor)) return;
                
                Globals.RoomScene = new RoomScene();
                Globals.RoomScene.AdjustRoom(Globals.LevelScene, door);
                Globals.CurrentlyActiveScene.activeScene = Scenes.ROOM;
                Globals.InGameScene = Globals.RoomScene;
                //Globals.CountdownTime += BonusTime;
                ResetTimer();
            }
            Globals.SaveInGameData();
            // Debugging log after update
            Console.WriteLine($"[After] BonusTime: {BonusTime}, CountdownTime: {Globals.CountdownTime}");
            
            // Musik abspielen entsprechend der neuen Scene:
            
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
