using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = Microsoft.Xna.Framework.Vector2;


namespace Schloss
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Song _backgroundMusic;

        private Scenes activeScene;
        private LevelScene _levelScene;
        private RoomScene _roomScene;
        private MainMenuScene _mainMenuScene;
        private InGameScene _inGameScene;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Startszene festlegen
            activeScene = Scenes.MAINMENU;
        }

        protected override void Initialize()
        {
            // Szenen initialisieren
            _mainMenuScene = new MainMenuScene(Content, _graphics);
            _levelScene = new LevelScene(Content, _graphics);
            _roomScene = new RoomScene(Content, _graphics);
            _inGameScene = new InGameScene(Content, _graphics);

            activeScene = Scenes.MAINMENU;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Hintergrundmusik laden
            _backgroundMusic = Content.Load<Song>("backgroundMusic");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(_backgroundMusic);
        }

        protected override void Update(GameTime gameTime)
        {
            // Spiel beenden bei ESC
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (activeScene == Scenes.MAINMENU && _mainMenuScene.MainMenuChoice == MainMenuChoice.STAYMENU)
            {
                activeScene = Scenes.MAINMENU;
            }
            else if (_inGameScene._activeScene == Scenes.ROOM)
            {
                activeScene = Scenes.ROOM;
            }
            else if (_inGameScene._activeScene == Scenes.LEVEL)
            {
                activeScene = Scenes.LEVEL;
            }
            else if (_inGameScene._activeScene == Scenes.ACHIEVEMENTS && _mainMenuScene.MainMenuChoice == MainMenuChoice.ACHIEVEMENTS)
            {
                activeScene = Scenes.ACHIEVEMENTS;
            }
            else if (_inGameScene._activeScene == Scenes.STATISTICS)
            {
                activeScene = Scenes.STATISTICS;
            }

            // Szenen updaten
            switch (activeScene)
            {
                case Scenes.MAINMENU:
                    _mainMenuScene.Update();
                    break;
                case Scenes.LEVEL:
                    _inGameScene.Update(activeScene, gameTime, _levelScene, _roomScene);
                    break;
                case Scenes.ROOM:
                    _inGameScene.Update(activeScene, gameTime, _levelScene, _roomScene);
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointWrap, null, null);

            // Szenen zeichnen
            switch (activeScene)
            {
                case Scenes.MAINMENU:
                    _mainMenuScene.Draw(_spriteBatch);
                    break;
                case Scenes.LEVEL:
                    _inGameScene.Draw(activeScene, _spriteBatch, _levelScene, _roomScene);
                    break;
                case Scenes.ROOM:
                    _inGameScene.Draw(activeScene, _spriteBatch, _levelScene, _roomScene);
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
