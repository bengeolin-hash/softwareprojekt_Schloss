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


namespace Schloss
{
    public static class Globals
    {
        public static int level = 1;
        public static GameTime gameTime;
        public static Rectangle currentScreen;

    }
    
    public class Game1 : Game
    {

        private readonly GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Player _player;
        private Trude _trude;
        private Inventory _inventory;
        public List<Chest> chest;
        
        InputHandler _input;

        private ScenesClass _activeScene;
        private LevelScene _levelScene;
        private RoomScene _roomScene;
        private MainMenuScene _mainMenuScene;
        private AchievementsScene _achievementsScene;
        private StatisticsScene _statisticsScene;
        private OptionsScene _optionsScene;
        private GameOverScene _gameOverScene;
        private InGameScene _inGameScene;   // pointer to either roomScene or levelScene
        private PuzzleScene _puzzleScene;
        private Controls _controlsScene;
        private PauseScene _pauseScene;
        private ExplanationScene _explanationScene; 
        private readonly SoundManager _soundManager;
        private static Timer _aTimer;
        private static double _countdownTime = 60;
        private double _bonusTime = 0;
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
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
            LoadOptions();
            _soundManager = new SoundManager(Content);
            _allSoundMuted = _optionsData.Muted;
            _musicMuted = _optionsData.MusicMuted;
            _graphics.IsFullScreen = _optionsData.FullScreen;
            _soundManager.InGameMuted = _musicMuted;

            _soundManager.PlayBackgroundMusic();
        }

        protected override void Initialize()
        
        {
          
            // PLAYER
            _player = new Player(Content, _graphics);
            
            // SCREEN
            this.Window.AllowUserResizing = true;
            ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            this.Window.ClientSizeChanged += (s, e) => ScreenManager.Update(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

            // Inventory anlegen
            _inventory = new Inventory(Content, _player);

            // Szenen initialisieren
            _activeScene = new ScenesClass(Scenes.MAINMENU);
            _mainMenuScene = new MainMenuScene(Content, _graphics, _activeScene);
            _achievementsScene = new AchievementsScene(Content, _graphics, _activeScene, _countdownTime, _spriteBatch, new GameTime());
            _statisticsScene = new StatisticsScene(Content, _graphics, _activeScene);
            _puzzleScene = new PuzzleScene(Content, _graphics, _activeScene, _statisticsScene, _achievementsScene, this);
            _controlsScene = new Controls(Content, _graphics, _activeScene);
            _pauseScene = new PauseScene(Content, _graphics, _activeScene);
            _gameOverScene = new GameOverScene(Content, _graphics, _activeScene);

            _explanationScene = new ExplanationScene(Content, _graphics, _activeScene);
            // Trude anlegen. Muss hier nach dem Initialisieren von _statisticsScene geschehen, damit _statisticsScene reingegeben werden kann:
            _trude = new Trude(4, 1, Content, _graphics, _player, _statisticsScene, _achievementsScene);
            _optionsScene = new OptionsScene(Content, _graphics, _activeScene);
            _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, _statisticsScene, _achievementsScene);
            _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 4, _statisticsScene, _achievementsScene);
            
            // Hier die Startszene auswählen, in der wir das Spiel starten. Sollte "MAINMENU" sein.
            _activeScene.activeScene = Scenes.MAINMENU;
            _inGameScene = _levelScene;
            
            _input = new InputHandler(Content, _graphics, _mainMenuScene, _inventory, _player, _trude, _statisticsScene, _achievementsScene);

            
            base.Initialize();
        }
        
        

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _font = Content.Load<SpriteFont>("font");
            _aTimer = new Timer(60f); // 60 Sekunden Timer
            _aTimer.Start();
            _bannerTexture = Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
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
            Globals.gameTime = gameTime;
            
            // check if game is running
            if (!IsActive) return;
            
            
            // Taste ESC: Verlässt das Spiel, wenn im Hauptmenü.
            // Sonst kehren wir ins Hauptmenü zurück.
            _input.HandleKeyInput(Keyboard.GetState(), Keys.Escape, () =>
            {
                switch (_activeScene.activeScene)
                {
                    case Scenes.EXIT:
                        Exit();
                        break;
                    default:
                        _activeScene.activeScene = Scenes.MAINMENU;
                        break;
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
            

            if (_mainMenuScene.MainMenuChoice == MainMenuChoice.NEWGAME)
            {
                _inGameScene.Reset();
                Console.WriteLine("Reset");
                // _player = new Player(Content, _graphics);
                _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 3, _statisticsScene, _achievementsScene);
                _inGameScene = _levelScene;
                _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, _statisticsScene, _achievementsScene);
                _mainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                _activeScene.activeScene = Scenes.LEVEL;
                _trude = new Trude(4, 1, Content, _graphics, _player, _statisticsScene, _achievementsScene);

            }

            if (_mainMenuScene.MainMenuChoice == MainMenuChoice.LOADGAME)
            {
                _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 3, _statisticsScene, _achievementsScene);
                _inGameScene = _levelScene;
                _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, _statisticsScene, _achievementsScene);
                _mainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                _trude = new Trude(4, 1, Content, _graphics, _player, _statisticsScene, _achievementsScene);

                
                _activeScene.activeScene = Scenes.LEVEL;
            }
            
            if (!_player.isAlive() && _activeScene.activeScene is Scenes.LEVEL or Scenes.ROOM)
            {
                _activeScene.activeScene = Scenes.GAMEOVER;
            }
            
            
            _soundManager.InGameMuted = _musicMuted;
            _soundManager.checkIfBackgroundMusicIsMuted();
            
            if (_allSoundMuted  && _musicMuted)
            {
                MediaPlayer.Volume = 0;
            }
            else if (_allSoundMuted && !_musicMuted)
            {
                MediaPlayer.Volume = 0;
            }
            else if (!_allSoundMuted && !_musicMuted)
            {
                MediaPlayer.Volume = 1;
            }
            
            // Szenen updaten
            switch (_activeScene.activeScene)
            {
                case Scenes.MAINMENU:
                    _mainMenuScene.Update();
                    break;
                case Scenes.ACHIEVEMENTS:
                    _achievementsScene.Update();
                    break;
                case Scenes.STATISTICS:
                    _statisticsScene.Update();
                    break;
                case Scenes.EXPLANATION:
                    _explanationScene.Update();
                    break;
                case Scenes.OPTIONS:
                    _optionsScene.Update();
                    LoadOptions();
                    _allSoundMuted = _optionsData.Muted;
                    _musicMuted = _optionsData.MusicMuted;
                    break;
                case Scenes.PAUSE:
                    _pauseScene.Update();
                    break;
                case Scenes.LEVEL:
                    if (_inGameScene.levelFinished)
                    {
                        Globals.level++;
                        _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 4, _statisticsScene, _achievementsScene);
                        _inGameScene = _levelScene;
                    }
                    _inGameScene.Update(gameTime, _soundManager);
                    break;
                case Scenes.ROOM:
                    _inGameScene.Update(gameTime, _soundManager);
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
                case Scenes.EXIT:
                    Exit(); // Scene.EXIT beendet das Spiel
                    break;
            }
            
            // Taste R wählen, um Rätsel auszulösen. Wird vorerst nur als Demo verwendet.

            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                _activeScene.activeScene = Scenes.PUZZLE;
            }

            // Trigger puzzles if the timer in room scene ends.
            if (_activeScene.activeScene == Scenes.ROOM && _countdownTime <= 0)
            {
                // Achievement Lichtgeschwindigkeit jetzt nicht mehr in dieser Ebene möglich:
                _achievementsScene.SetLichtgeschwZeitWarAbgelaufen();
                
                // Go To Puzzle Scene:
                _activeScene.activeScene = Scenes.PUZZLE;
            }
            
            // If puzzle is solved, switch to level scene.
            if (_activeScene.activeScene == Scenes.PUZZLE && _puzzleScene.PuzzleIsSolved)
            {
                _levelScene.AdjustLevel();
                _activeScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
                _bonusTime += _countdownTime;
                ResetTimer();
            }

            base.Update(gameTime);
        }

        private void LoadOptions()
        {
            // Load Fullscreen option
            if (File.Exists(PATH))
            {
                var fileContents = File.ReadAllText(PATH);
                _optionsData = JsonSerializer.Deserialize<SavedOptionsData>(fileContents);
            }
            else
            {
                _optionsData = new SavedOptionsData();
            }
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
                SamplerState.PointWrap, null, null);
            
            switch (_activeScene.activeScene)
            {
                case Scenes.MAINMENU:
                    _mainMenuScene.Draw(_spriteBatch);
                    break;
                case Scenes.ACHIEVEMENTS:
                    _achievementsScene.Draw(_spriteBatch);
                    break;
                case Scenes.STATISTICS:
                    _statisticsScene.Draw(_spriteBatch);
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
                    _inGameScene.Draw(gameTime, _spriteBatch);
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Draw(_spriteBatch);
                    break;
                case Scenes.PUZZLE:
                    _puzzleScene.Draw(_spriteBatch);
                    break;
                case Scenes.CONTROLS:
                    _controlsScene.Draw(_spriteBatch);
                    break;
 
            }

            if (_activeScene.activeScene == Scenes.ROOM)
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
                    // trigger puzzle if the timer runs out
                    //_activeScene.activeScene = Scenes.PUZZLE;
                    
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
            if (_activeScene.activeScene == Scenes.LEVEL)
            {
                _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, _statisticsScene, _achievementsScene);
                _roomScene.AdjustRoom(_levelScene, door);
                _activeScene.activeScene = Scenes.ROOM;
                _inGameScene = _roomScene;
                _countdownTime += _bonusTime;
                ResetTimer();
            }
            else if (_activeScene.activeScene == Scenes.ROOM)
            {
                _levelScene.AdjustLevel();
                _activeScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
                _bonusTime += _countdownTime;
                ResetTimer();
            }

            _inGameScene.Save();
            /*else if (_activeScene.activeScene == Scenes.PUZZLE)
            {
                _levelScene.AdjustLevel();
                _activeScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
                bonusTime += countdownTime;
                ResetTimer();
            }*/
        }

        public void GameOver()
        {
            _activeScene.activeScene = Scenes.GAMEOVER;

        }

        public void Pause()
        {
            _activeScene.activeScene = Scenes.PAUSE;
        }

    }
}
