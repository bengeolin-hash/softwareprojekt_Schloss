using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Schloss.data_layer;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Schloss.logic_layer; // benötigt für AchievementManager
using Schloss.visual_logic_layer;
using System.Collections.Generic; // benötigt für RoomScene


namespace Schloss
{
    public class Game1 : Game
    {
        
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Song _backgroundMusic;

        private Player _player;
        private Trude _trude;
        private Inventory _inventory;

        private ScenesClass _activeScene;
        private LevelScene _levelScene;
        private RoomScene _roomScene;
        private MainMenuScene _mainMenuScene;
        private AchievementsScene _achievementsScene;
        private StatisticsScene _statisticsScene;
        private OptionsScene _optionsScene;
        private GameOverScene _gameOverScene;
        private InGameScene _inGameScene;   // pointer to either roomScene or levelScene
        private SoundManager _soundManager;

        private AchievementManager _achievementManager;
        
        SavedOptionsData _optionsData;
        private const string PATH = "savedOptionsData.json";

        private bool muted;

        // Main game class responsible for initializing and managing the game loop and scenes
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
            LoadOptions();
            _soundManager = new SoundManager(Content);
            muted = _optionsData.Muted;

            _soundManager.PlayBackgroundMusic();
        }

        protected override void Initialize()
        {
            // Spieler anlegen:
            _player = new Player(4, 1, Content, _graphics);
            
            // Trude anlegen:
            _trude = new Trude(4, 1, Content, _graphics, _player);
            
            // Inventory anlegen
            _inventory = new Inventory(Content, _player);

            // Szenen initialisieren
            _activeScene = new ScenesClass(Scenes.MAINMENU);
            _mainMenuScene = new MainMenuScene(Content, _graphics, _activeScene);
            _achievementsScene = new AchievementsScene(Content, _graphics, _activeScene);
            _statisticsScene = new StatisticsScene(Content, _graphics, _activeScene);
            _optionsScene = new OptionsScene(Content, _graphics, _activeScene);
            _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude);
            _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 4);
            _gameOverScene = new GameOverScene(Content, _graphics, _activeScene);
            
            // Hier die Startszene auswählen, in der wir das Spiel starten. Sollte "MAINMENU" sein.
            _activeScene.activeScene = Scenes.LEVEL;
            _inGameScene = _levelScene;

            // Achievements initialisieren
            _achievementManager = new AchievementManager();
            _achievementManager.InitializeAchievements();
            
            _graphics.IsFullScreen = _optionsData.FullScreen;
            _soundManager.muted = _optionsData.Muted;
            _optionsScene.IsAllSoundMuted = _optionsData.Muted;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        } 
        protected override void UnloadContent()
        {
            // Stellt sicher, dass Musik gestoppt wird, wenn Spiel beendet wird
            MediaPlayer.Stop();
            base.UnloadContent();
        }

        protected override void Update(GameTime gameTime)
        {
            // Taste ESC: Verlässt das Spiel, wenn im Hauptmenü.
            // Sonst kehren wir ins Hauptmenü zurück.
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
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
            }

            if (_mainMenuScene.MainMenuChoice is MainMenuChoice.NEWGAME or MainMenuChoice.LOADGAME)
            {
                _levelScene = new LevelScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude, 3);
                _inGameScene = _levelScene;
                if (_mainMenuScene.MainMenuChoice is MainMenuChoice.NEWGAME)
                {
                    _inGameScene.Reset();
                    _roomScene = new RoomScene(Content, _graphics, this, _mainMenuScene, _inventory, _player, _trude);
                }
                _mainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            }

            
            _soundManager.muted = muted;
            
            
            _soundManager.checkIfBackgroundMusicIsMuted();

            if (_soundManager.muted && _optionsScene.IsMusicMuted)
            {
                MediaPlayer.Volume = 0;
            }
            else if (!_soundManager.muted && _optionsScene.IsMusicMuted)
            {
                MediaPlayer.Volume = 0;
            }
            else if (_soundManager.muted && !_optionsScene.IsMusicMuted)
            {
                MediaPlayer.Volume = 0;
            }
            else if (!_soundManager.muted && !_optionsScene.IsMusicMuted)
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
                case Scenes.OPTIONS:
                    _optionsScene.Update();
                    LoadOptions();
                    muted = _optionsData.Muted;
                    break;
                case Scenes.LEVEL:
                case Scenes.ROOM:
                    _inGameScene.Update(gameTime, _soundManager);
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Update();
                    break;
                case Scenes.EXIT:
                    Exit(); // Scene.EXIT beendet das Spiel
                    break;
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
                case Scenes.LEVEL:
                case Scenes.ROOM:
                    _inGameScene.Draw(_spriteBatch);
                    break;
                case Scenes.GAMEOVER:
                    _gameOverScene.Draw(_spriteBatch);
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        //Switch betweeen the smaller Room and the Level (with multiple rooms) when entering/exiting rooms. 
        public void ChangeScene(Door door)
        {

            if (_activeScene.activeScene == Scenes.LEVEL)
            {
                _roomScene.AdjustRoom(_levelScene, door);
                _activeScene.activeScene = Scenes.ROOM;
                _inGameScene = _roomScene;
            }
            else if (_activeScene.activeScene == Scenes.ROOM)
            {
                _activeScene.activeScene = Scenes.LEVEL;
                _inGameScene = _levelScene;
            }
        }

        public void GameOver()
        {
            _activeScene.activeScene = Scenes.GAMEOVER;

        }
        

    }
}
