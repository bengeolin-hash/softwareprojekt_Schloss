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

       
        Vector2 _center = new Vector2(470, 332);    // Bildschirmzentrum
        float _angle = 0;                           // aktueller Winkel des uniLogos
        Vector2 _logoPosition = new Vector2(100, 100);

        bool _mouseReleased = true;
        float _zoom = 0.35f;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // initialisiert Fenstergröße
            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 1024;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // laden von Assets
            _uniLogo = Content.Load<Texture2D>("Unilogo");
            _background = Content.Load<Texture2D>("Background");
            _logoHit = Content.Load<SoundEffect>("Logo_hit");
            _logoMiss = Content.Load<SoundEffect>("Logo_miss");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Logo auf der Kreisförmiger Flugbahn um 1/120 weiter bewegen
            _angle = _angle + 2 * (float)Math.PI / 120;
            _logoPosition.X = _center.X + (float)Math.Sin(_angle) * 300;
            _logoPosition.Y = _center.Y + (float)Math.Cos(_angle) * 300;

            MouseState mouse = Mouse.GetState();
            if (mouse.LeftButton == ButtonState.Pressed && _mouseReleased)
            {
                float zoomedHeight = _zoom * _uniLogo.Height;   // zoomed... weil logo auch gezoomed ist.
                float zoomedWidth = _zoom * _uniLogo.Width;
                Vector2 centerLogo = _logoPosition + new Vector2(zoomedWidth / 2, zoomedHeight / 2); // aktueller logo-MP auf kreisbahn
                float mouseLogoDist = Vector2.Distance(centerLogo, mouse.Position.ToVector2());
                Debug.WriteLine(mouseLogoDist.ToString());
                if (mouseLogoDist > zoomedHeight / 2)   // Distanz von Maus zu centerlogo > radius von uniLogo
                {
                    _logoMiss.Play();
                }
                else
                {
                    _logoHit.Play();
                }
                // Dauer eines mausklicks > 1 frame => Sound wird mehrmals abgespielt, deshalb extra bool um "einzelklicken" zu simulieren
                _mouseReleased = false;

            }
            // erst wenn linke Maustaste losgelassen wird kann man erneut klicken
            if (mouse.LeftButton == ButtonState.Released)
            {
                _mouseReleased = true;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // Malen von Logo und Hintergrund
            _spriteBatch.Begin();
            _spriteBatch.Draw(_background, new Vector2(0, 0), Color.White);
            _spriteBatch.Draw(_uniLogo, _logoPosition, null, Color.Black, 0f, Vector2.Zero, _zoom, SpriteEffects.None, 0f);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
