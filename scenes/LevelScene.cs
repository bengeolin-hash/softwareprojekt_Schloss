using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Schloss
{
    public class LevelScene : InGameScene
    {
        private Floor _floor;
        private Texture2D _backgroundTexture;
        private Gate _gate;
        private int _enterLevel;
        Texture2D spriteSheet;
        
        WallManager _wallManager;
        private const int _scale = 5;
        int left = 0;
        int top = 0;
        int right = 800;  // Raumweite
        int bottom = 600; // Raumhöhe
        
        // Random Generator:
        private static Random _random;

        // just for demonstration purposes
        private Color[] _floorColors;

        private Rectangle wallRectangle;
        
        // Difficulty:
        private Button _diff1, _diff2, _diff3;
        private bool _difficultyChosen = false;
        Texture2D _difficultyButtonTexture;
        private Vector2 _difficultyButtonPosition_one, _difficultyButtonPosition_two, _difficultyButtonPosition_three;
        private MouseState _prevMouseState;
        
        public LevelScene(int doors)
            : base()
        {
            _backgroundTexture = Globals.Content.Load<Texture2D>("background");
            spriteSheet = Globals.Content.Load<Texture2D>("allSprites");
            _floor = new Floor(10, _backgroundTexture);
            _gate = new Gate(Globals.Content, new Vector2(350, 500), 4, 1);
            _floorColors = new Color[4];
            _floorColors[0] = Color.Aqua;
            _floorColors[1] = Color.White;
            _floorColors[2] = Color.BlanchedAlmond;
            _floorColors[3] = Color.Firebrick;

            // Wenn wir seit dem letzten Mal ein Level aufgestiegen sind, werden neue Türen erschaffen:
            if(Globals.Level > Globals.LastLevel)
            {
                CreateDoors();
                Globals.LastLevel = Globals.Level;
                Console.WriteLine($"Neue Türen erschaffen, weil neues Level erreicht.");
            }
            
            // Setup Difficulty:
            _difficultyButtonTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
            _difficultyButtonPosition_one = new Vector2(Globals.Player.Position.X - _difficultyButtonTexture.Width / 2f - Globals.World.Position.X, Globals.Player.Position.Y - _difficultyButtonTexture.Height * 2 - Globals.World.Position.Y);
            _difficultyButtonPosition_two = new Vector2(Globals.Player.Position.X - _difficultyButtonTexture.Width / 2f - Globals.World.Position.X, Globals.Player.Position.Y - _difficultyButtonTexture.Height / 2f - Globals.World.Position.Y);
            _difficultyButtonPosition_three = new Vector2(Globals.Player.Position.X - _difficultyButtonTexture.Width / 2f + Globals.World.Position.X, Globals.Player.Position.Y + _difficultyButtonTexture.Height - Globals.World.Position.Y);
            _prevMouseState = Mouse.GetState();

            // Wenn wir im 5. Level sind, haben wir einen größeren Raum:
            if (Globals.Level >= 5)
            {
                bottom = 1200; // Raumhöhe
                right = 1600;  // Raumweite
            }
            
            // ... andere Initialisierungen ...
            _wallManager = new WallManager(
                Scale, top, bottom, left, right
            );
            
            CreateRoom();
            CurrentSpeechBubble = SpeechBubbles[0];
            Globals.World.Position = new (right / 2f - Globals.Player.Position.X, bottom / 2f - Globals.Player.Position.Y);
        }
        
        public void CreateRoom()
        {
            // Wände erstellen
            _wallManager.MakeWall(left - 1, top, 1, bottom - top); // Linke Wand
            _wallManager.MakeWall(right, top, 1, bottom - top);    // Rechte Wand
            _wallManager.MakeWall(left, top - 1, right - left, 1); // Obere Wand
            _wallManager.MakeWall(left, bottom, right - left, 1);  // Untere Wand
            
            // _wallManager.DrawFloor();
        }

        /// <summary>
        /// Gibt zufällige XY-Koordinaten aus dem Hauptraum aus.
        /// </summary>
        /// <returns>Vector2(x, y)</returns>
        public Vector2 GetRandomPosition()
        {
            _random = new Random();

            if (left >= right || top >= bottom)
            {
                throw new InvalidOperationException("Invalid room bounds: ensure Left < Right and Top < Bottom.");
            }

            int randomX = _random.Next(left, right);
            int randomY = _random.Next(top, bottom);

            return new Vector2(randomX, randomY);
        }

        
        public override void Update()
        {
            var keyboardState = Keyboard.GetState();

            // LEVEL
            _gate.Update(Globals.GameTime, _enterLevel);
            if (_enterLevel > 0) _enterLevel--;
            
            RoomArea = new Rectangle(left, top, right - left,  bottom - top);

            
            // KEYBOARD
            Globals.Input.HandleKeyInput(keyboardState, InputHandler.KeyBindings["Zum nächsten Level"], () => LevelUp());
            
            if (Globals.Trude.CheckTrudeKO())
            {
                // Trude ist jetzt K.O, also sagt die Sprechblase: "Lauf zur Tür und drücke Leertaste"
                if (!SpeechBubbles[3].AlreadyShown)
                {
                    CurrentSpeechBubble = SpeechBubbles[3];
                    SpeechBubbles[2].AlreadyShown = true;
                }
            }

            if (Globals.Inventory.CountOfCurrentKeys > 0)
            {
                // Trude ist jetzt K.O, also sagt die Sprechblase: "Lauf zur Tür und drücke Leertaste"
                if (!SpeechBubbles[3].AlreadyShown)
                {
                    CurrentSpeechBubble = SpeechBubbles[11];
                    SpeechBubbles[3].AlreadyShown = true;
                }
            }
            
            // BASE-FUNCTION
            base.Update();

        }
        
        private void CreateDoors()
        {
            Globals.DoorList = new List<Door>();
            if (Globals.Level >= 5) return;
            // for now, later randomized
            List<int>[] armies = new List<int>[5];
            //                            + maske
            //                            |  + dieb
            //                            |  |  + dämon
            //                            |  |  |  + troll
            //                            |  |  |  |
            armies[0] = new List<int>() { 2, 0, 0, 0 };
            armies[1] = new List<int>() { 0, 2, 0, 0 };
            armies[2] = new List<int>() { 0, 0, 2, 0 };
            armies[3] = new List<int>() { 0, 0, 0, 2 };
            armies[4] = new List<int>() { 1, 1, 1, 1 };

            // probleme mit der loots > 0
            Vector4[] loots = new Vector4[5];
            loots[0] = new Vector4(1, 3, 1, 1);
            loots[1] = new Vector4(1, 3, 1, 0);
            loots[2] = new Vector4(1, 0, 1, 0);
            loots[3] = new Vector4(1, 0, 1, 1);

            Vector2[] chestPos = new Vector2[4];
            chestPos[0] = new Vector2(55, 90); // Diese 4 Positionen sind noch hard coded - lassen wir das so? Passst eigentlich.
            chestPos[1] = new Vector2(620, 500);
            chestPos[2] = new Vector2(620, 90);
            chestPos[3] = new Vector2(55, 500);

            int maxDoors = 4;
            if (Globals.Level == 4) maxDoors = 5;
            int div = maxDoors - 1;

            Vector2[] doorPos = new Vector2[5];
            doorPos[0] = new Vector2((right + (div - 1) * left) / div - 100, top);
            doorPos[1] = new Vector2(((div - 1) * right + left) / div - 100, top);
            doorPos[2] = new Vector2(right - 153, (top + bottom) / 2 );
            doorPos[3] = new Vector2(left, (top + bottom) / 2);
            doorPos[4] = new Vector2((right + left) / 2 - 100, top - 95);

            for (int i = 0; i < maxDoors; i++)
            {
                // Hier wird der neuen Tür gleichzeitig eine individuelle ID gegeben:
                Door door = new Door(doorPos[i], Globals.RaiseAndReturnRoomIdCounter());
                
                door.army = armies[i % 4];
                door.chestLoot = loots[0];
                door.chestPosition = chestPos[i % 4];
                Globals.DoorList.Add(door);
                Console.WriteLine($"Neue Door erschaffen: {door.GetRoomID()}");
            }
        }

    public Vector2 GetDoorPosition(Door door)
        {
            return Globals.World.Position - door.position;
        }

        protected override void ChangeScene()
        {
            base.ChangeScene();   
            // Console.WriteLine($"Trude wird auf KO getestet: {Globals.Trude.CheckTrudeKO()}");
            // Nur den Raum wecheln, wenn Trude auch K.O. ist:
            // Console.WriteLine($"koNotNecessaryAnymore: {Globals.Trude.koNotNecessaryAnymore}");
            if (Globals.Trude.CheckTrudeKO() || Globals.Trude.koNotNecessaryAnymore)
            {
                if (Globals.Trude.CheckTrudeKO()) // (Globals.Trude.CheckIfTrudeIsInSameRoom())
                {
                    // Trude erstmal ausblenden, wenn sie im anderen Raum bereits K.O. war:
                    if (Globals.Trude.CheckTrudeKO()) Globals.Trude.KickTrudeOutOfRoom();
                }
                
                foreach (Door door in Globals.DoorList)
                {
                    /* check if player and door overlap for this we need to do:
                    * 1: use realScene to access correct door and correct world.position
                    * 2: transfer _doors Rectancle in same Coordinatespace as player
                    * 3: for this copy of r is needed to be modified without changing the original
                    */
                    
                    /*
                    Rectangle r = door.getBoundingBox();
                    r = new Rectangle((int)(door.position.X - Globals.World.Position.X), (int)(door.position.Y - Globals.World.Position.Y), 160, 160);
                    Rectangle pr = Globals.Player.GetWorldBBox();
                    bool isColliding = CollisonManager.CheckCollisionRectangle(r, pr);
                    */
                    Vector2 doorOffset = new Vector2(35 * 5, 35 * 5);
                    Vector2 doorPos = door.position + doorOffset - Globals.World.Position;
                    Vector2 playerPos = Globals.Player.Position;
                    float dist = CollisonManager.CheckDistance(doorPos, playerPos);
                    Console.WriteLine($"Abstand zu Tür {door.GetRoomID()} = {dist}.");
                    if (CollisonManager.CheckCollisionRectangle(door.getBoundingBox(), Globals.Player.GetBoundingBox()))
                    {
                        Globals.SoundManager.EnvironmentSoundEffects["door"].Play();
                        ChangeScene(door);
                        break;
                    }
                }
            }
            else
            {
                Globals.Trude.SetToAttackMode();
                
                // Trude ist nicht KO also sagt die Sprechblase, Trude bekämpfen
                if (!SpeechBubbles[2].AlreadyShown)
                {
                    CurrentSpeechBubble = SpeechBubbles[2];
                    SpeechBubbles[1].AlreadyShown = true;
                }
            }
        }

        
        /// <summary>
        /// Gibt einen Vector2 mit der Raumgröße zurück (width, height).
        /// </summary>
        /// <returns>Vector2(width, height)</returns>
        public Vector2 GetRoomSize()
        {
            return new Vector2(right, bottom);
        }
        
        private void LevelUp()
        {
            Rectangle r = _gate.GetBoundingBox();
            Rectangle re = new Rectangle(r.X - (int)Globals.World.Position.X,
                           r.Y - (int)Globals.World.Position.Y, r.Width, r.Height);
            Rectangle pr = Globals.Player.GetBoundingBox();
            bool isColliding = re.Contains(pr.Center);
            if (isColliding && Globals.DoorList.Count <= Globals.Inventory.CountOfCurrentKeys)
            {
                Globals.SoundManager.EnvironmentSoundEffects["door"].Play();
                
                // Anzahl Schlüssel zurücksetzen:
                Globals.Inventory.CountOfCurrentKeys = 0;
                
                // Ein paar von Trudes Zählern zurücksetzen:
                // (Damit z.B. der Schlag wieder von vorne beginnt, nach dem Wechsel ins neue Level.)
                Globals.Trude.ResetValuesAndCounters();
                
                _enterLevel = 120;
                
                // Achievement-Variablen (bools und Zähler) fürs nächste Level resetten:
                Globals.AchievementsScene.StartInNewLevel();
                // Check 'Geschwindigkeit ist alles' Achievement:
                Globals.AchievementsScene.CheckGeschwindigkeitAfterLevelDone(base.SecondsPerLevel);
                // Statistik erhöhen Level durchgespielt:
                Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.LevelFinished);
                // Statistik erhöhen Level durchgespielt:
                Globals.StatisticsScene.RaiseStatistic((float)base.SecondsPerLevel, StatisticsScene.StatisticType.AvarageLevelTime);
                base.SecondsPerLevel = 0; // 'base.' hier für die Lesbarkeit - ist aber scheinbar redundant
                
                LevelFinished = true;
                Globals.SavedInGameData.FirstPlaythrough = false;
                Globals.SaveInGameData();
            }
            
        }

        public void AdjustLevel(Door door)
        {
            Vector2 v = door.getBoundingBox().Center.ToVector2();
            Globals.World.Position = v - Globals.Player.GetBoundingBox().Center.ToVector2();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Globals.Level >= 5 && !_difficultyChosen)
            {
                // Trude erstmal ausschalten:
                Globals.Trude.KickTrudeOutOfRoom();
                
                // Choose difficulty:
                _diff1 = new Button("Leicht", _difficultyButtonTexture, _difficultyButtonPosition_one,
                    new Vector2(_difficultyButtonTexture.Width, _difficultyButtonTexture.Height) * 1f * 1, () =>
                    {
                        Globals.Trude.SetEndFightDifficulty(1); // Schwierigkeit einstellen.
                        Console.WriteLine($"Schwierigkeit Endboss-Fight: {Globals.Trude.GetEndFightDifficulty()}");
                        _difficultyChosen = true;
                        Globals.Trude.ScaleTrudeWithDifficulty();
                        Globals.Trude.GetTrudeInRoom();
                        Globals.Trude.SetLifepoints(10000); // Trudes Lebenspunkte auffüllen (wird hier nicht auf 10.000 gestellt).
                        Globals.Trude.lifePoints = Globals.Trude.maxLifePoints;
                    });
                _diff2 = new Button("Schwer", _difficultyButtonTexture, _difficultyButtonPosition_two,
                    new Vector2(_difficultyButtonTexture.Width, _difficultyButtonTexture.Height) * 1f * 1, () =>
                    {
                        Globals.Trude.SetEndFightDifficulty(2); // Schwierigkeit einstellen.
                        Console.WriteLine($"Schwierigkeit Endboss-Fight: {Globals.Trude.GetEndFightDifficulty()}");
                        _difficultyChosen = true;
                        Globals.Trude.ScaleTrudeWithDifficulty();
                        Globals.Trude.GetTrudeInRoom();
                        Globals.Trude.SetLifepoints(10000); // Trudes Lebenspunkte auffüllen (wird hier nicht auf 10.000 gestellt).
                        Globals.Trude.lifePoints = Globals.Trude.maxLifePoints;
                    });
                _diff3 = new Button("Unschaffbar", _difficultyButtonTexture, _difficultyButtonPosition_three,
                    new Vector2(_difficultyButtonTexture.Width, _difficultyButtonTexture.Height) * 1f * 1, () =>
                    {
                        Globals.Trude.SetEndFightDifficulty(3); // Schwierigkeit einstellen.
                        Console.WriteLine($"Schwierigkeit Endboss-Fight: {Globals.Trude.GetEndFightDifficulty()}");
                        _difficultyChosen = true;
                        Globals.Trude.ScaleTrudeWithDifficulty();
                        Globals.Trude.GetTrudeInRoom();
                        Globals.Trude.SetLifepoints(10000); // Trudes Lebenspunkte auffüllen (wird hier nicht auf 10.000 gestellt).
                        Globals.Trude.lifePoints = Globals.Trude.maxLifePoints;
                    });
                var mouseState = Mouse.GetState();
                _diff1.SetEnabled(true);
                _diff2.SetEnabled(true);
                _diff3.SetEnabled(true);
                _diff1.Update(mouseState, _prevMouseState);
                _diff2.Update(mouseState, _prevMouseState);
                _diff3.Update(mouseState, _prevMouseState);
                // Nur aktualisieren, wenn sich der Zustand verändert hat
                if (mouseState != _prevMouseState)
                {
                    _prevMouseState = mouseState;
                }
            }
            
            _wallManager.DrawWalls(left, top, right, bottom);
            _wallManager.DrawFloor();
            
            // Zeichne den Boden
            // DrawFloor(spriteBatch);
            // Zeichne die Türen
            foreach (var door in Globals.DoorList)
            {
                door.Draw(spriteBatch, Globals.World.Position);
            }
            if (_enterLevel < 60) _gate.Draw(spriteBatch, Globals.World.Position);
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);
            if (_enterLevel >= 60) _gate.Draw(spriteBatch, Globals.World.Position);
            
            // Button zur Auswahl der Schwierigkeit des Bossfights malen, wenn Level >5:
            if (Globals.Level >= 5 && !_difficultyChosen)
            {
                _diff1.Draw(spriteBatch);
                _diff2.Draw(spriteBatch);
                _diff3.Draw(spriteBatch);
            }
        }
        
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            // Berechne sichtbare Tiles
            int startX = (int)(Globals.World.Position.X / _floor.tileSize) - _floor.viewDistance;
            int endX = (int)(Globals.World.Position.X / _floor.tileSize) + _floor.viewDistance;
            int startY = (int)(Globals.World.Position.Y / _floor.tileSize) - _floor.viewDistance;
            int endY = (int)(Globals.World.Position.Y / _floor.tileSize) + _floor.viewDistance;

            Color tileColor = Color.Green;

            // Zeichne sichtbare Tiles
            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Vector2 tilePosition = new Vector2(x * _floor.tileSize - Globals.World.Position.X,
                        y * _floor.tileSize - Globals.World.Position.Y);
                    spriteBatch.Draw(_floor.tile, tilePosition, tileColor);
                }
            }

            // Zeichne grauen Boden
            for (int x = 0; x < Globals.Graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
            {
                for (int y = 0; y < Globals.Graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
                {
                    spriteBatch.Draw(_backgroundTexture, new Vector2(x - Globals.World.Position.X, y - Globals.World.Position.Y),
                        _floorColors[Globals.Level % 4]);
                }
            }
        }
        
    }
}
