using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using System.Collections.Generic;
using System.Timers;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;


namespace Schloss
{
    public static class Globals
    {
        public static int Level = 1;
        public static World World;
        
        public static GameTime GameTime;
        public static Rectangle CurrentScreen;
        public static SavedOptionsData SavedOptionsData;
        public static SavedData SavedInGameData;

        public static Inventory Inventory;
        public static Player Player;
        
        public static InputHandler Input;
        public static GraphicsDeviceManager Graphics;

        
        public static ContentManager Content;
        
        public static SpriteBatch SpriteBatch;
        
        // Optionen
        public static SoundManager SoundManager;
        
        public static int MusicVolume;
        public static int InGameSoundVolume;
        public static bool IsFullScreen;
        
        // Menüs
        public static ScenesClass CurrentlyActiveScene;
        
        public static MainMenuScene MainMenuScene;
        public static AchievementsScene AchievementsScene;
        public static StatisticsScene StatisticsScene;
        public static TechDemoScene TechDemoScene;
        
        public static Scenes LastActiveScene;
        
        // Trude
        public static Trude Trude;

        // Die Daten die für die Leveldaten (z. B. Lebenspunkte vom Spieler, Inventar, etc.) zuständig sind
        public static void SaveInGameData()
        {
            SavedInGameData ??= new SavedData();
            
            SavedInGameData.PlayerHealth = Player.lifePoints;
            SavedInGameData.KeyCount = Inventory.countOfCurrentKeys;
            SavedInGameData.Level = Level;
            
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
                
                
                Player.lifePoints = SavedInGameData.PlayerHealth;
                Level = SavedInGameData.Level;
                
                // Inventar wird geladen
                Inventory.countOfCurrentKeys = SavedInGameData.KeyCount;
                Inventory.CurrentWeapon = new Weapon(SavedInGameData.CurrentWeapon, new(0,0), ItemType.Weapon);
                Inventory.CurrentCast = new Cast(SavedInGameData.CurrentCast, new(0,0), ItemType.Cast);
                Inventory.CurrentPotion = new Potion(SavedInGameData.CurrentPotion, new(0,0), ItemType.Potion);
                
            }
            else
            {
                SavedInGameData = new SavedData();
            }
        }

        public static void ResetInGameData()
        {
            SavedInGameData = new SavedData();
            var serializedData = JsonSerializer.Serialize(SavedInGameData);
            File.WriteAllText("savedData.json", serializedData);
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
            }
            else
            {
                SavedOptionsData = new SavedOptionsData();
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
    }
    
    public class Game1 : Game
    {

        private SpriteBatch _spriteBatch;
        
        public List<Chest> chest;
        
        private LevelScene _levelScene;
        private RoomScene _roomScene;
        private OptionsScene _optionsScene;
        private GameOverScene _gameOverScene;
        private InGameScene _inGameScene;   // pointer to either roomScene or levelScene
        private PuzzleScene _puzzleScene;
        private Controls _controlsScene;
        private PauseScene _pauseScene;
        private ExplanationScene _explanationScene; 
        private static Timer _aTimer;
        private static double _countdownTime = 60;
        private double _bonusTime;
        private bool _isTimerRunning = true;
        private SpriteFont _font;
        private Texture2D _bannerTexture;
        
        SavedOptionsData _optionsData;
        private const string PATH = "savedOptionsData.json";

        private bool _allSoundMuted;
        private bool _musicMuted;
        

        // Main game class responsible for initializing and managing the game loop and scenes
        public Game1()
        {
            
            //chest = chest;
            Globals.Graphics = new GraphicsDeviceManager(this);
            Globals.Content = Content;
            Globals.Content.RootDirectory = "Content";
            Globals.LoadOptionsData();
            IsMouseVisible = true;
            
            Globals.SoundManager = new SoundManager();
            Globals.Graphics.IsFullScreen = Globals.IsFullScreen;
        }

        protected override void Initialize()
        {
          
            // PLAYER
            Globals.Player = new Player();
            
            // SCREEN
            this.Window.AllowUserResizing = true;
            ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            this.Window.ClientSizeChanged += (s, e) => ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

            // Inventory anlegen
            Globals.Inventory = new Inventory();
            Globals.Input = new InputHandler();

            // Szenen initialisieren
            Globals.CurrentlyActiveScene = new ScenesClass(Scenes.MAINMENU);
            Globals.MainMenuScene = new MainMenuScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            Globals.AchievementsScene = new AchievementsScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene, _countdownTime, _spriteBatch, new GameTime());
            Globals.StatisticsScene = new StatisticsScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            Globals.TechDemoScene = new TechDemoScene(this);
            _puzzleScene = new PuzzleScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene, Globals.StatisticsScene, Globals.AchievementsScene, this);
            _controlsScene = new Controls(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _pauseScene = new PauseScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            _gameOverScene = new GameOverScene();

            _explanationScene = new ExplanationScene(Content, Globals.Graphics, Globals.CurrentlyActiveScene);
            // Trude anlegen. Muss hier nach dem Initialisieren von Globals.StatisticsScene geschehen, damit Globals.StatisticsScene reingegeben werden kann:
            Globals.Trude = new Trude(4, 1, Content, Globals.Graphics, Globals.Player, Globals.StatisticsScene, Globals.AchievementsScene);
            _optionsScene = new OptionsScene();
            _roomScene = new RoomScene(this);
            _levelScene = new LevelScene( this, 4);
            
            // Hier die Startszene auswählen, in der wir das Spiel starten. Sollte "MAINMENU" sein.
            Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
            _inGameScene = _levelScene;

            
            Song backgroundMusic = Globals.Content.Load<Song>("backgroundMusic");
            MediaPlayer.Play(backgroundMusic);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _font = Content.Load<SpriteFont>("font");
            _aTimer = new Timer(60f); // 60 Sekunden Timer
            _aTimer.Start();
            _bannerTexture = Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
            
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

        protected override void Update(GameTime gameTime){

            // Zähler, der die Zeit pro Level zählt (brauchen wir für Statistiken):
            _inGameScene.secondsPerLevel += gameTime.ElapsedGameTime.TotalSeconds;
            Globals.GameTime = gameTime;
            
            // check if game is running
            if (!IsActive) return;
            
            
            // Taste ESC: Verlässt das Spiel, wenn im Hauptmenü.
            // Sonst kehren wir ins Hauptmenü zurück.
            Globals.Input.HandleKeyInput(Keyboard.GetState(), Keys.Escape, () =>
            {
                if (Globals.LastActiveScene == Scenes.MAINMENU &&
                    Globals.CurrentlyActiveScene.activeScene != Scenes.LEVEL && Globals.CurrentlyActiveScene.activeScene != Scenes.PAUSE)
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

            if (_isTimerRunning)
            {
                _countdownTime -= gameTime.ElapsedGameTime.TotalSeconds; // Zeit abziehen
                if (_countdownTime <= 0)
                {
                    _countdownTime = 0; // Sicherstellen, dass der Countdown nicht negativ wird
                    _isTimerRunning = false; // Timer stoppen
                    Console.WriteLine("Zeit ist abgelaufen"); // Optional: Debug-Ausgabe
                }
            }
            

            if (Globals.MainMenuScene.MainMenuChoice == MainMenuChoice.NEWGAME)
            {
                Globals.ResetInGameData();
                Globals.LoadInGameData();
                _levelScene = new LevelScene( this, 3);
                _inGameScene = _levelScene;
                _roomScene = new RoomScene(this);
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                Globals.Trude = new Trude(4, 1, Content, Globals.Graphics, Globals.Player, Globals.StatisticsScene, Globals.AchievementsScene);

            }

            if (Globals.MainMenuScene.MainMenuChoice == MainMenuChoice.LOADGAME)
            {
                _levelScene = new LevelScene(this,3);
                _inGameScene = _levelScene;
                _roomScene = new RoomScene(this);
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                Globals.Trude = new Trude(4, 1, Content, Globals.Graphics, Globals.Player, Globals.StatisticsScene, Globals.AchievementsScene);

                
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
            }
            
            if (!Globals.Player.isAlive() && Globals.CurrentlyActiveScene.activeScene is Scenes.LEVEL or Scenes.ROOM)
            {
                Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;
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
                case Scenes.LEVEL:
                    if (_inGameScene.levelFinished)
                    {
                        Globals.Level++;
                        _levelScene = new LevelScene(this, 3);
                        _inGameScene = _levelScene;
                    }
                    _inGameScene.Update();
                    break;
                case Scenes.ROOM:
                    _inGameScene.Update();
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Update();
                    break;
                case Scenes.PUZZLE:
                    _puzzleScene.Update(gameTime);
                    break;
                case Scenes.CONTROLS:
                    _controlsScene.Update();
                    break;
                case Scenes.TECHDEMO:
                    Globals.TechDemoScene.Update();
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

            // Trigger puzzles if the timer in room scene ends.
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM && _countdownTime <= 0)
            {
                // Achievement Lichtgeschwindigkeit jetzt nicht mehr in dieser Ebene möglich:
                Globals.AchievementsScene.SetLichtgeschwZeitWarAbgelaufen();
                
                // Go To Puzzle Scene:
                Globals.CurrentlyActiveScene.activeScene = Scenes.PUZZLE;
            }
            
            // If puzzle is solved, switch to level scene.
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.PUZZLE && _puzzleScene.PuzzleIsSolved)
            {
                _levelScene.AdjustLevel();
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
                _bonusTime += _countdownTime;
                ResetTimer();
            }

            base.Update(gameTime);
        }

        private static void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            if (_countdownTime > 0)
            {
                while (_countdownTime > 0)
                {
                    _countdownTime -= 1;
                }
                Console.Clear();
                Console.WriteLine($"{_countdownTime} Sekunden verbleiben.");
            }
            else
            {
                _aTimer.Stop();
                Console.WriteLine("Zeit ist abgelaufen");
            }
        }
        private void ResetTimer()
        {
            _countdownTime = 60;
            _isTimerRunning = true; // Timer aktivieren
        }

        // Draws the current Scene
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointWrap);
            
            switch (Globals.CurrentlyActiveScene.activeScene)
            {
                case Scenes.MAINMENU:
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
                case Scenes.LEVEL:
                case Scenes.ROOM:
                    _inGameScene.Draw(_spriteBatch);
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Draw(_spriteBatch);
                    break;
                case Scenes.PUZZLE:
                    _puzzleScene.Draw(_spriteBatch);
                    break;
                case Scenes.TECHDEMO:
                    Globals.TechDemoScene.Draw();
                    break;
                case Scenes.CONTROLS:
                    _controlsScene.Draw(_spriteBatch);
                    break;
 
            }

            if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM)
            {
                if (_countdownTime > 0)
                {
                    Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                    _spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
                    string timerText = ($"Timer: {Math.Ceiling(_countdownTime)} Sekunden");
                    _spriteBatch.DrawString(_font, timerText, new Vector2(360, 25), Color.Black);
                    string bonusText = ($"Bonuszeit: {Math.Ceiling(_bonusTime)} Sekunden");
                    _spriteBatch.DrawString(_font, bonusText, new Vector2(345, 43), Color.Black);
                }
                else
                {
                    Vector2 bannerPosition = new Vector2(325, 10); // Position des Banners
                    _spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
                    string timerText = ($"Zeit ist abgelaufen!");
                    _spriteBatch.DrawString(_font, timerText, new Vector2(360, 25), Color.Black);
                }
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        //Switch betweeen the smaller Room and the Level (with multiple rooms) when entering/exiting rooms. 
        public void ChangeScene(Door door)
        {
            if (chest != null)
            {
                foreach (var chest1 in chest)
                {
                    if (chest1.ChestOpened)
                    {
                        _bonusTime += _countdownTime; // Bonuszeit hinzufügen
                        _countdownTime = 0; // Timer stoppen
                        Console.WriteLine($"Bonuszeit hinzugefügt: {_bonusTime}");
                        break; // Nur die erste gefundene geöffnete Truhe verarbeiten
                    }
                }
            }
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.LEVEL)
            {
                _roomScene = new RoomScene(this);
                _roomScene.AdjustRoom(_levelScene, door);
                Globals.CurrentlyActiveScene.activeScene = Scenes.ROOM;
                _inGameScene = _roomScene;
                _countdownTime += _bonusTime;
                ResetTimer();
            }
            else if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM)
            {
                _levelScene.AdjustLevel();
                Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
                _bonusTime += _countdownTime;
                ResetTimer();
            }

            Globals.SaveInGameData();
        }

        public void GameOver()
        {
            Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEOVER;

        }

        public void Pause()
        {
            Globals.CurrentlyActiveScene.activeScene = Scenes.PAUSE;
        }

    }
}
