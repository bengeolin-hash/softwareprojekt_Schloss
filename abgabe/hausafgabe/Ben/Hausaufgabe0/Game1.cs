using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Hausaufgabe0
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D _uniLogo;
        Texture2D _background;
        SoundEffect _logoHit;
        SoundEffect _logoMiss;

        Vector2 _center = new Vector2(470, 332);
        float _angle = 0;
        bool _mouseReleased = true;
        Vector2 _logoPosition = new Vector2(100, 100);
        float _zoom = 0.35f;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 1024;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _uniLogo = Content.Load<Texture2D>("Unilogo");
            _background = Content.Load<Texture2D>("Background");
            _logoHit = Content.Load<SoundEffect>("Logo_hit");
            _logoMiss = Content.Load<SoundEffect>("Logo_miss");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _angle = _angle + 2 * (float)Math.PI / 120;
            _logoPosition.X = _center.X + (float)Math.Sin(_angle) * 300;
            _logoPosition.Y = _center.Y + (float)Math.Cos(_angle) * 300;

            MouseState mouse = Mouse.GetState();
            if (mouse.LeftButton == ButtonState.Pressed && _mouseReleased)
            {
                float zoomedHeight = _zoom * _uniLogo.Height;
                float zoomedWidth = _zoom * _uniLogo.Width;
                Vector2 centerLogo = _logoPosition + new Vector2(zoomedWidth / 2, zoomedHeight / 2);
                float mouseLogoDist = Vector2.Distance(centerLogo, mouse.Position.ToVector2());
                Debug.WriteLine(mouseLogoDist.ToString());
                if (mouseLogoDist > zoomedHeight / 2)
                {
                    _logoMiss.Play();
                }
                else
                {
                    _logoHit.Play();
                }
                _mouseReleased = false;

            }

            if (mouse.LeftButton == ButtonState.Released)
            {
                _mouseReleased = true;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            _spriteBatch.Draw(_background, new Vector2(0, 0), Color.White);
            _spriteBatch.Draw(_uniLogo, _logoPosition, null, Color.Black, 0f, Vector2.Zero, _zoom, SpriteEffects.None, 0f);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
