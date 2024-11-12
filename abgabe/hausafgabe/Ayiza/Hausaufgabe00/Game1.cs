using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;

namespace Hausaufgabe
{
    public class Game1 : Game
    {
        private Texture2D unilogoTexture;
        private Texture2D backgroundTexture;
        private Vector2 unilogoPosition;
        private Vector2 unilogoSpeed;
        private float unilogoScale = 0.2f;
        private Random random = new Random();
        
        private SoundEffect logoClickSound;
        private SoundEffect backgroundClickSound;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            unilogoPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2);
            
            // Random movement on X and Y.axis 
            unilogoSpeed = new Vector2((float)(random.NextDouble() - 0.5) * 4, (float)(random.NextDouble() - 0.5) * 4);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            unilogoTexture = Content.Load<Texture2D>("unilogo");
            backgroundTexture = Content.Load<Texture2D>("Background");
            
            // sound effects
            logoClickSound = Content.Load<SoundEffect>("Logo_hit");
            backgroundClickSound = Content.Load<SoundEffect>("Logo_miss");
        }

        protected override void Update(GameTime gameTime)
        {
            // Sound effects
            
            MouseState mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                // Logo position at the time of click

                Rectangle logoRectangle = new Rectangle(
                    (int)(unilogoPosition.X - (unilogoTexture.Width * unilogoScale) / 2),
                    (int)(unilogoPosition.Y - (unilogoTexture.Height * unilogoScale) / 2),
                    (int)(unilogoTexture.Width * unilogoScale),
                    (int)(unilogoTexture.Height * unilogoScale)
                    );
                
                // Check if the click was within the logoRectangle

                if (logoRectangle.Contains(mouseState.Position))
                {
                    logoClickSound.Play();
                }
                else
                {
                    backgroundClickSound.Play();
                }
                
            }
            
            // Movement
            unilogoPosition += unilogoSpeed;
            
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            
            if (unilogoPosition.X <= 0 || unilogoPosition.X >= GraphicsDevice.Viewport.Width)
            {
                unilogoSpeed.X *= -1;
            }
            
            if (unilogoPosition.Y <= 0 || unilogoPosition.Y >= GraphicsDevice.Viewport.Height)
            {
                unilogoSpeed.Y *= -1;
            }
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            
            _spriteBatch.Begin();
            
            _spriteBatch.Draw(backgroundTexture, new Rectangle(0,0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height), Color.White);
            
            _spriteBatch.Draw(unilogoTexture, unilogoPosition, null, Color.White, 0f,
                new Vector2(unilogoTexture.Width / 2, unilogoTexture.Height / 2), unilogoScale,
                SpriteEffects.None, 0f);
            
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}