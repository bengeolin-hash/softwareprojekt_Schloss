using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mime;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Content;

namespace Schloss
{
    public abstract class Globals
    {
        public static int Level = 1;
        public static World World;
        public static SpriteFont fontSmall;
        public static SpriteFont fontMedium;
        public static SpriteFont fontLarge;
        public static SpriteFont CurrentFont;

        public static bool IsCastAnimationActive = false;
        
        public static GameTime GameTime;
        public static Rectangle CurrentScreen;
        public static SavedOptionsData SavedOptionsData;
        public static SavedData SavedInGameData;

        public static Inventory Inventory;
        public static Player Player;
        
        public static InputHandler Input;
        public static Dictionary<string, Keys> KeyBindings;
        public static GraphicsDeviceManager Graphics;

        public static TileManager TileManager;
        
        public static ContentManager Content;
        
        public static SpriteBatch SpriteBatch;
        
        // Optionen
        public static SoundManager SoundManager;
        public static ScenesClass LastScene;
        public static Song SongCurrentlyPlaying;
        
        public static int MusicVolume;
        public static int InGameSoundVolume;
        public static bool IsFullScreen;
        public static float ScreenBrightness;
        
        // Menüs
        public static ScenesClass CurrentlyActiveScene;
        
        public static MainMenuScene MainMenuScene;
        public static AchievementsScene AchievementsScene;
        public static StatisticsScene StatisticsScene;
        public static PuzzleScene PuzzleScene;
        
        public static TechDemoScene TechDemoScene;
        
        // Variablen/Listen/Dictionaries, die sich um die Individualisierung der Räume kümmern:
        public static string Pathrooms = "savedDictionaryRoomID.json";
        public static RoomScene RoomScene;
        public static int RoomIdCounter = 0; // Raum 0 ist der Hauptraum.
        // Jede Tür wird mit individueller ID in einem Dictionary gespeichert.
        // Dieses Dictionary hält dann Informationen über den Inhalt hinter der Tür.
        public static Dictionary<int, List<int>> DictionaryOfRooms;
        public static int DofLastUsedDoor;
        
        public static double InitialCountdownTime = 60;
        public static double CountdownTime = InitialCountdownTime;
        public static double BonusTime = 0;
        
        public static LevelScene LevelScene;
        public static int LastLevel; // Das letzte Level - wird gebraucht, um zu testen, ob neue Türen erschaffen werden sollen.
        public static List<Door> DoorList;
        public static InGameScene InGameScene;   // pointer to either roomScene or levelScene
        
        public static Scenes LastActiveScene;
        
        // Trude
        public static Trude Trude;
        public static float TrudeKoTime;
        
        public static Texture2D Pixel;
        
        
        public static void DrawDebugBox(Rectangle boundingBox)
        {
            // boundingBox.Offset(-Globals.World.Position);
            // SpriteBatch.Draw(Pixel, boundingBox,new Color(255, 0, 0, 128));
        }

        /// <summary>
        /// Gibt WeaponGrade passend zum aktuellen Spiellevel zurück.
        /// </summary>
        /// <returns>WeaponGrade</returns>
        public static Weapon.WeaponGrade GetWeaponGrade()
        {
            // WeaponGrade bestimmen, nach dem aktuellen Spiellevel:
            int wgrade = (Globals.Level % 4 + 4) % 4; // Das aktuelle Level auf die Range (0,1,2,3) aufteilen, die dann den WaffenGrade der neuen Waffe bestimmen.
            return (Weapon.WeaponGrade)wgrade;
        }
        
        /// <summary>
        /// Erhöhe die Room ID und gib den neusten Höchstwert zurück.
        /// </summary>
        /// <returns>Neuste, höchste Room ID.</returns>
        public static int RaiseAndReturnRoomIdCounter()
        {
            RoomIdCounter += 1;
            return RoomIdCounter;
        }

        /// <summary>
        /// Manipuliert einen Eintrag im Value der Room ID.
        /// </summary>
        /// <param name="roomId"> ID des Raumes, dessen Zustand wir ändern wollen.</param>
        /// <param name="itemToChange">0 = chest opened, 1 = statue broken, 2 = book taken, 3 = Trudes Position X, 4 = Trudes Position Y</param>
        /// <param name="newValue">0 = FALSE; 1 = TRUE. (Hier sind theoretisch auch andere int-Werte möglich. Das nutzen wir vielleicht noch spter.)</param>
        /// <returns>Neuste, höchste Room ID.</returns>
        public static void ChangeValueOfRoomId(int roomId, int itemToChange, int newValue)
        {
            if (DictionaryOfRooms.ContainsKey(roomId))
            {
                DictionaryOfRooms[roomId][itemToChange] = newValue;
                Console.WriteLine($"Eintrag {itemToChange} für Room-ID {roomId} auf {newValue} geändert.");
            }
            else
            {
                DictionaryOfRooms.Add(roomId, [0, 0, 0, 0, 0]);
                ChangeValueOfRoomId(roomId, itemToChange, newValue);
                Console.WriteLine($"Key {roomId} war nicht vorhanden - neuer Eintrag erstellt und nach Wunsch geändert.");
            }
            
            // Dictionary nach dieser Änderung noch speichern:
            SaveDictionariesToJson();
        }

        public static bool TestIfRoomIdChestWasOpened(int roomIDtoCheck)
        {
            // Gibt zurück, ob der Raum unter der ID bereits durchgespielt wurde:
            if (DictionaryOfRooms.TryGetValue(roomIDtoCheck, out var value))
            {
                // Den Eintrag für Truhe überprüfen:
                if (value[0] == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            // Console.WriteLine($"Room ID {roomIDtoCheck} nicht in Dictionary gefunden!");
            return false;
        }
        
        // Dictionary in .json-Datei speichern:
        public static void SaveDictionariesToJson()
        {
            // Serialisiere die Instanz in JSON und speichere sie in der Datei:
            // (Wenn die Datei noch nicht vorhanden ist, sollte die Datei automatisch erstellt werden.)
            string jsonStringRooms = JsonSerializer.Serialize(DictionaryOfRooms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Pathrooms, jsonStringRooms);
            Console.WriteLine("DictionaryOfRooms in .json-Datei gespeichert.");
        }
        
        // Dictionary wieder laden:
        public static void LoadDictionariesFromJson()
        {
            // Wenn die Datei nicht existiert wird eine neue Datei erstellt:
            if (!File.Exists(Pathrooms))
            {
                SaveDictionariesToJson();
            }
            
            // Überprüfen, ob die Datei existiert:
            if (File.Exists(Pathrooms))
            {
                // Lesen des JSON-Strings und zurückgeben in Dictionary:
                string jsonStringRooms = File.ReadAllText(Pathrooms);
                DictionaryOfRooms = JsonSerializer.Deserialize<Dictionary<int, List<int>>>(jsonStringRooms);
            }
        }
        
        // Dictionary zurücksetzen:
        public static void ResetDictionaries()
        {
            // Alle keys durchlaufen und löschen:
            RoomIdCounter = 0;
            foreach (var roomIdRooms in DictionaryOfRooms.Keys)
            {
                DictionaryOfRooms.Remove(roomIdRooms);
            }
            SaveDictionariesToJson();
            
            // Last Level auch wieder auf 0 schalten:
            Globals.LastLevel = 0;
        }
        
        // Die Daten die für die Leveldaten (z. B. Lebenspunkte vom Spieler, Inventar, etc.) zuständig sind
        public static void SaveInGameData()
        {
            SavedInGameData ??= new SavedData();
            
            SavedInGameData.PlayerHealth = Player.LifePoints;
            SavedInGameData.KeyCount = Inventory.CountOfCurrentKeys;
            SavedInGameData.Level = Level;
            
            // Trude Keys sollen gespeichert werden
            SavedInGameData.TrudeKeyCount = Inventory.CountOfTrudesKeys;
            
            // Inventar Zeug soll gespeichert werden
            SavedInGameData.CurrentWeapon = Inventory.CurrentWeapon.WeaponType;
            SavedInGameData.CurrentPotion = Inventory.CurrentPotion.PotionType;
            SavedInGameData.CurrentCast = Inventory.CurrentCast.CastType;
            
            var serializedData = JsonSerializer.Serialize(SavedInGameData);
            File.WriteAllText("savedData.json", serializedData);
        }
        
        public static void LoadInGameData()
        {
            if (File.Exists("savedData.json"))
            {
                var fileContents = File.ReadAllText("savedData.json");
                SavedInGameData = JsonSerializer.Deserialize<SavedData>(fileContents);
                
                
                Player.LifePoints = SavedInGameData.PlayerHealth;
                Level = SavedInGameData.Level;
                
                // Trude Key count soll geladen werden
                Inventory.CountOfTrudesKeys = SavedInGameData.TrudeKeyCount;
                
                // Inventar wird geladen
                Inventory.CountOfCurrentKeys = SavedInGameData.KeyCount;
                Inventory.CurrentWeapon = new Weapon(SavedInGameData.CurrentWeapon, new(0,0), ItemType.Weapon, Globals.GetWeaponGrade());
                Inventory.CurrentCast = new Cast(SavedInGameData.CurrentCast, new(0,0), ItemType.Cast);
                Inventory.CurrentPotion = new Potion(SavedInGameData.CurrentPotion, new(0,0), ItemType.Potion);
                
            }
            else
            {
                SavedInGameData = new SavedData();
                var serializedData = JsonSerializer.Serialize(SavedOptionsData);
                File.WriteAllText("savedOptionsData.json", serializedData);
            }
        }

        public static void ResetInGameData()
        {
            SavedInGameData = new SavedData();
            ResetDictionaries();
            var serializedData = JsonSerializer.Serialize(SavedInGameData);
            File.WriteAllText("savedData.json", serializedData);
            
            LoadInGameData();
        }

        // Die Daten die für die Spieleinstellungen (z. B. Lautstäre, Fullscreen) zuständig sind
        public static void SaveOptionData()
        {
            SavedOptionsData ??= new SavedOptionsData();

            // All Sound
            SavedOptionsData.InGamevolume = InGameSoundVolume;
            
            // Music
            SavedOptionsData.MusicVolume = MusicVolume;
            
            // Graphics
            SavedOptionsData.FullScreen = IsFullScreen;
            SavedOptionsData.ScreenBrightness = 1;
            
            // Controlls
            SavedOptionsData.KeyBindings = InputHandler.KeyBindings;
            
            var serializedData = JsonSerializer.Serialize(SavedOptionsData);
            File.WriteAllText("savedOptionsData.json", serializedData);
        }
        
        public static void LoadOptionsData()
        {
            if (File.Exists("savedOptionsData.json"))
            {
                var fileContents = File.ReadAllText("savedOptionsData.json");
                SavedOptionsData = JsonSerializer.Deserialize<SavedOptionsData>(fileContents); 
                
                InGameSoundVolume = SavedOptionsData.InGamevolume;
                MusicVolume = SavedOptionsData.MusicVolume;
                IsFullScreen = SavedOptionsData.FullScreen;
                ScreenBrightness = SavedOptionsData.ScreenBrightness;
                InputHandler.KeyBindings = SavedOptionsData.KeyBindings;
            }
            else
            {
                SavedOptionsData = new SavedOptionsData();
                var serializedData = JsonSerializer.Serialize(SavedOptionsData);
                File.WriteAllText("savedOptionsData.json", serializedData);
            }
        }

        public static void ResetOptionsData()
        {
            SavedOptionsData = new SavedOptionsData();
            var serializedData = JsonSerializer.Serialize(SavedOptionsData);
            File.WriteAllText("savedOptionsData.json", serializedData);
        }

        // Die Daten die für die Achievements zuständig sind
        public static void SaveAchievements()
        {
            
        }
        public static void LoadAchievements()
        {
            
        }
        
        /// <summary>
        /// Spielt die Musik entsprechend der aktuellen Scene.
        /// </summary>
        /// <returns>Void.</returns>
        public static void PlayMusicFittingTheScene()
        {
            // Wenn die Scene sich von der vorherigen unterscheidet, wird die Musik abgespielt:
            if (Globals.CurrentlyActiveScene.activeScene != Globals.LastScene.activeScene || Globals.Level >= 5)
            {
                Globals.LastScene.activeScene = Globals.CurrentlyActiveScene.activeScene; // LastScene sichern.
                
                // Music entsprechend der Scene abspielen:
                // (Nur wenn der Song gerade noch nicht spielt.)
                if (Globals.Level >= 5)
                {
                    if (Globals.SongCurrentlyPlaying != Globals.SoundManager.SongsDictionary["endboss"]) MediaPlayer.Play(Globals.SoundManager.SongsDictionary["endboss"]);
                    Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["endboss"];
                }
                else if (Globals.CurrentlyActiveScene.activeScene == Scenes.PUZZLE)
                {
                    if (Globals.SongCurrentlyPlaying != Globals.SoundManager.SongsDictionary["puzzle"]) MediaPlayer.Play(Globals.SoundManager.SongsDictionary["puzzle"]);
                    Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["puzzle"];
                }
                else if (Globals.CurrentlyActiveScene.activeScene == Scenes.LEVEL)
                {
                    if (Globals.SongCurrentlyPlaying != Globals.SoundManager.SongsDictionary["heiterbauern"]) MediaPlayer.Play(Globals.SoundManager.SongsDictionary["heiterbauern"]);
                    Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["heiterbauern"];
                }
                else if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM)
                {
                    if (Globals.SongCurrentlyPlaying != Globals.SoundManager.SongsDictionary["heiterburgfest"]) MediaPlayer.Play(Globals.SoundManager.SongsDictionary["heiterburgfest"]);
                    Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["heiterburgfest"];
                }
                else
                {
                    if (Globals.SongCurrentlyPlaying != Globals.SoundManager.SongsDictionary["ambient"]) MediaPlayer.Play(Globals.SoundManager.SongsDictionary["ambient"]);
                    Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["ambient"];
                }
            }
        }
        public static void AdjustFont()
        {
            CurrentFont = ScreenManager.scaleFactor < 1.5f ? fontSmall :
                ScreenManager.scaleFactor < 2.5f ? fontMedium :
                fontLarge; 
        }
    }
    
    public class Game1 : Game
    {

        private SpriteBatch _spriteBatch;
        
        private OptionsScene _optionsScene;
        private GameOverScene _gameOverScene;
        private GameOverScene _gameWonScene;
        private Controls _controlsScene;
        private PauseScene _pauseScene;
        private ExplanationScene _explanationScene;

        private Texture2D _blackTexture;
        private IntroScene _introScene;
       

        // Main game class responsible for initializing and managing the game loop and scenes
        public Game1()
        {
            Globals.Graphics = new GraphicsDeviceManager(this);
            Globals.Content = Content;
            Globals.Content.RootDirectory = "Content";
            Globals.LoadOptionsData();
            Globals.ScreenBrightness = Globals.SavedOptionsData.ScreenBrightness;
            IsMouseVisible = true;
            
            Globals.SoundManager = new SoundManager();
            Globals.Graphics.IsFullScreen = Globals.IsFullScreen;
            

        }

        protected override void Initialize()
        {
            // Font laden:
            Globals.fontSmall = Globals.Content.Load<SpriteFont>("FontSmall");
            Globals.fontMedium = Globals.Content.Load<SpriteFont>("FontMedium");
            Globals.fontLarge = Globals.Content.Load<SpriteFont>("FontLarge");
            
            // set font
            Globals.AdjustFont();
            // PLAYER
            Globals.Player = new Player();
            
            // SCREEN
            this.Window.AllowUserResizing = true;
            ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            this.Window.ClientSizeChanged += (s, e) => ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

            Globals.Pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
            Globals.Pixel.SetData([Color.White]);
            
            // Inventory anlegen
            Globals.Inventory = new Inventory();
            Globals.Input = new InputHandler();
            
            // Dictionary der Räume/Doors:
            Globals.DictionaryOfRooms = new Dictionary<int, List<int>>();
            Globals.RoomIdCounter = 0;
            
            // Szenen initialisieren
            Globals.CurrentlyActiveScene = new ScenesClass(Scenes.MAINMENU);
            Globals.MainMenuScene = new MainMenuScene();
            Globals.AchievementsScene = new AchievementsScene();
            Globals.StatisticsScene = new StatisticsScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _controlsScene = new Controls(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _pauseScene = new PauseScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _gameOverScene = new GameOverScene();
            _gameWonScene = new GameOverScene(true);

            _explanationScene = new ExplanationScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _optionsScene = new OptionsScene();
            
            // Hier die Startszene auswählen, in der wir das Spiel starten. Sollte "MAINMENU" sein.
            Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
            Globals.LastScene = new ScenesClass(Scenes.MAINMENU);
            Globals.LastScene.activeScene = Scenes.MAINMENU;
            Globals.SongCurrentlyPlaying = Globals.SoundManager.SongsDictionary["ambient"];
            Globals.InGameScene = Globals.LevelScene;
            
            _blackTexture = new Texture2D(GraphicsDevice, 1, 1);
            _blackTexture.SetData([Color.Black]);

            // Play Music:
            Globals.PlayMusicFittingTheScene();
            
            
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            Globals.LoadInGameData();
            Globals.LoadAchievements();
            Globals.SpriteBatch = _spriteBatch;
        } 
        protected override void UnloadContent()
        {
            // Stellt sicher, dass Musik gestoppt wird, wenn Spiel beendet wird
            MediaPlayer.Stop();
            base.UnloadContent();
        }

        protected override void Update(GameTime gameTime)
        {
            // check if game is running
            if (!IsActive) return;
            
            // Zähler, der die Zeit pro Level zählt (brauchen wir für Statistiken):
            if (Globals.InGameScene != null)Globals.InGameScene.SecondsPerLevel += gameTime.ElapsedGameTime.TotalSeconds;
            Globals.GameTime = gameTime;
            
            // Taste ESC: Verlässt das Spiel, wenn im Hauptmenü.
            // Sonst kehren wir ins Hauptmenü zurück.
            Globals.Input.HandleKeyInput(Keyboard.GetState(), Keys.Escape, () =>
            {
                if (Globals.LastActiveScene == Scenes.MAINMENU &&
                    Globals.CurrentlyActiveScene.activeScene != Scenes.LEVEL && Globals.CurrentlyActiveScene.activeScene != Scenes.PAUSE && Globals.CurrentlyActiveScene.activeScene != Scenes.ROOM)
                {
                    Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
                }
                else
                {
                    switch (Globals.CurrentlyActiveScene.activeScene)
                    {
                        case Scenes.PAUSE:
                            Globals.LastActiveScene = Globals.CurrentlyActiveScene.activeScene;
                            _pauseScene.SelectedPauseSceneOption = PauseSceneOptions.Continue;
                            break;
                        default:
                            Pause();
                            break;
                    }
                }
                
                
            });

            if (Globals.MainMenuScene.MainMenuChoice == MainMenuChoice.NEWGAME)
            {
                Globals.CurrentlyActiveScene.activeScene = Scenes.INTRO;
                Globals.ResetInGameData();
                Globals.SaveInGameData();
                _introScene = new IntroScene();
            }
            
            if (Globals.World != null) Globals.World.Update();

            if (Globals.MainMenuScene.MainMenuChoice == MainMenuChoice.LOADGAME)
            {
                CreatingGame();
                Globals.LoadDictionariesFromJson();
                Globals.LoadInGameData();
                
            }

            if (Globals.MainMenuScene.MainMenuChoice == MainMenuChoice.TECHDEMO)
            {
                Globals.TechDemoScene = new TechDemoScene();
                Globals.Player = new Player();
                Globals.Player.PlayerInitialize();
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                Globals.CurrentlyActiveScene.activeScene = Scenes.TECHDEMO;
                Globals.InGameScene = Globals.TechDemoScene;
            }

            // Game Over, wenn Trude 4 Schlüssel hat:
            if (Globals.Inventory.CountOfTrudesKeys >= 4)
            {
                Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;
            }

            // Gewonnen
            if (Globals.Level == 5 && Globals.Trude.CheckTrudeKO() && Globals.CurrentlyActiveScene.activeScene is Scenes.LEVEL or Scenes.ROOM)
            {
                _introScene = new IntroScene();
                Globals.CurrentlyActiveScene.activeScene = Scenes.OUTRO;
            }
            
            // SOUND
            Globals.SoundManager.Update();
            // Szenen updaten
            switch (Globals.CurrentlyActiveScene.activeScene)
            {
                case Scenes.MAINMENU:
                    Globals.MainMenuScene.Update();
                    break;
                case Scenes.ACHIEVEMENTS:
                    Globals.AchievementsScene.Update();
                    break;
                case Scenes.STATISTICS:
                    Globals.StatisticsScene.Update();
                    break;
                case Scenes.EXPLANATION:
                    _explanationScene.Update();
                    break;
                case Scenes.OPTIONS:
                    _optionsScene.Update();
                    break;
                case Scenes.PAUSE:
                    _pauseScene.Update();
                    break;
                case Scenes.INTRO:
                case Scenes.OUTRO:
                    _introScene.Update();
                    break;
                case Scenes.LEVEL:
                    if (Globals.InGameScene != null && Globals.InGameScene.LevelFinished)
                    {
                        Globals.Level++;
                        World oldWorld = Globals.World;
                        Globals.LevelScene = new LevelScene(4); // Neuer Hauptraum nach Level durchgespielt.
                        Globals.World = oldWorld;
                        Globals.InGameScene = Globals.LevelScene;
                    }

                    if (Globals.InGameScene != null) Globals.InGameScene.Update();
                    break;
                case Scenes.ROOM:
                    if (Globals.InGameScene != null) Globals.InGameScene.Update();
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Update();
                    break;
                case Scenes.GAMEWON:
                    _gameWonScene.Update();
                    break;
                case Scenes.PUZZLE:
                    Globals.PuzzleScene.Update(gameTime);
                    break;
                case Scenes.CONTROLS:
                    _controlsScene.Update();
                    break;
                case Scenes.TECHDEMO:
                    if (Globals.InGameScene != null) Globals.InGameScene.Update();
                    break;
                case Scenes.EXIT:
                    Exit(); // Scene.EXIT beendet das Spiel
                    break;
            }
            
            // Taste R wählen, um Rätsel auszulösen. Wird vorerst nur als Demo verwendet.
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                Globals.CurrentlyActiveScene.activeScene = Scenes.PUZZLE;
            }
            // Console.WriteLine($"active: {Globals.CurrentlyActiveScene.activeScene}");
            // Console.WriteLine($"mainmenu: {Globals.MainMenuScene.MainMenuChoice}");
            
            Globals.PlayMusicFittingTheScene(); // Musik bei jedem Update auf neue Scene testen und dementsprechend abspielen.
            
            base.Update(gameTime);
        }
        

        // Draws the current Scene
        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap);
            Globals.Graphics.GraphicsDevice.Clear(Color.Black);
            
            switch (Globals.CurrentlyActiveScene.activeScene)
            {
                case Scenes.MAINMENU:
                    // Console.WriteLine("MAINMENU");
                    Globals.MainMenuScene.Draw(_spriteBatch);
                    break;
                case Scenes.ACHIEVEMENTS:
                    Globals.AchievementsScene.Draw(_spriteBatch);
                    break;
                case Scenes.STATISTICS:
                    Globals.StatisticsScene.Draw(_spriteBatch);
                    break;
                case Scenes.OPTIONS:
                    _optionsScene.Draw(_spriteBatch);
                    break;
                case Scenes.EXPLANATION:
                    _explanationScene.Draw(_spriteBatch);
                    break;
                case Scenes.PAUSE:
                    _pauseScene.Draw(_spriteBatch);
                    break;
                case Scenes.INTRO:
                case Scenes.OUTRO:
                    _introScene.Draw();
                    break;
                case Scenes.LEVEL:
                case Scenes.ROOM:
                    if (Globals.InGameScene != null) Globals.InGameScene.Draw(_spriteBatch);
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Draw(_spriteBatch);
                    break;
                case Scenes.GAMEWON:
                    _gameWonScene.Draw(_spriteBatch);
                    break;
                case Scenes.PUZZLE:
                    Globals.PuzzleScene.Draw(_spriteBatch);
                    break;
                case Scenes.TECHDEMO:
                    Globals.InGameScene.Draw(_spriteBatch);
                    break;
                case Scenes.CONTROLS:
                    _controlsScene.Draw(_spriteBatch);
                    break;
            }
            
            Globals.SpriteBatch.Draw(
                _blackTexture, 
                new Rectangle(0, 0, Globals.Graphics.GraphicsDevice.Viewport.Width, Globals.Graphics.GraphicsDevice.Viewport.Height), 
                Color.Black * (1 - Globals.ScreenBrightness) // (1 - brightness) reguliert die Helligkeit
            );

            // Achievements, die erreicht wurden malen:
            Globals.AchievementsScene.DrawAchievementsReachedOnScreen(_spriteBatch);
            
            _spriteBatch.End();
            base.Draw(gameTime);
            
        }
        
        public static void CreatingGame()
        {
            Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;

            Globals.PuzzleScene = new PuzzleScene();
            
            Globals.LevelScene = new LevelScene(4); // Hauptraum ursprünglich initialisieren.
            Globals.InGameScene = Globals.LevelScene;
            Globals.LastLevel = 0; // Das letzte Level - wird gebraucht, um zu testen, ob neue Türen erschaffen werden sollen.
            if (Globals.DoorList == null) Globals.DoorList = new List<Door>(); // Door List wird eigentlich in LevelScene zuerst initialisiert - hier nur für den Notfall.

            Globals.Trude = new Trude(4, 1);
            Globals.TrudeKoTime = Globals.Trude.TrudeKoTime;
            
            Globals.Player = new Player();
            Globals.Player.PlayerInitialize();

            Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
            InGameScene.BonusTime = 0;
            
            Globals.PlayMusicFittingTheScene(); // Musik abspielen.
        }

        //Switch between the smaller Room and the Level (with multiple rooms) when entering/exiting rooms. 
        public static void GameOver()
        {
            Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;
            Globals.ResetInGameData();
        }

        public static void Pause()
        {
            Globals.CurrentlyActiveScene.activeScene = Scenes.PAUSE;
        }

    }
}