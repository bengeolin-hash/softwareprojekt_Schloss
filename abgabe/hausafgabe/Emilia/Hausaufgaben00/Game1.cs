using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using System;

namespace MeinSpiel;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _backgroundTexture;
    private Texture2D _logoTexture;
    private SoundEffect _soundA;
    private SoundEffect _soundB;
    private Vector2 _screenCenter;
    private Vector2 _logoOrigin;
    private float _rotationRadius;
    private float _logoScale;
    private float _rotationAngle;
    private bool _wasMouseClickedLastFrame;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _screenCenter = new Vector2(_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2);
        _rotationRadius = 100f;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _backgroundTexture = Content.Load<Texture2D>("Background");
        _logoTexture = Content.Load<Texture2D>("Unilogo");
        _logoOrigin = new Vector2(_logoTexture.Width / 2, _logoTexture.Height / 2);
        float maxLogoWidth = _graphics.PreferredBackBufferWidth * 0.5f;
        float maxLogoHeight = _graphics.PreferredBackBufferHeight * 0.5f;
        _logoScale = Math.Min(maxLogoWidth / _logoTexture.Width, maxLogoHeight / _logoTexture.Height);
        _soundA = Content.Load<SoundEffect>("Logo_hit");
        _soundB = Content.Load<SoundEffect>("Logo_miss");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _rotationAngle += (float)gameTime.ElapsedGameTime.TotalSeconds;

        MouseState mouseState = Mouse.GetState();
        Vector2 mousePosition = new Vector2(mouseState.X, mouseState.Y);
        float x = _screenCenter.X + _rotationRadius * (float)Math.Cos(_rotationAngle);
        float y = _screenCenter.Y + _rotationRadius * (float)Math.Sin(_rotationAngle);
        Vector2 logoPosition = new Vector2(x, y);

        Rectangle logoRectangle = new Rectangle((int)(logoPosition.X - _logoOrigin.X * _logoScale), 
                                                (int)(logoPosition.Y - _logoOrigin.Y * _logoScale), 
                                                (int)(_logoTexture.Width * _logoScale), 
                                                (int)(_logoTexture.Height * _logoScale));

        if (mouseState.LeftButton == ButtonState.Pressed && !_wasMouseClickedLastFrame)
        {
            if (logoRectangle.Contains(mouseState.X, mouseState.Y))
            {
                _soundA.Play();
            }
            else
            {
                _soundB.Play();
            }
        }
        _wasMouseClickedLastFrame = mouseState.LeftButton == ButtonState.Pressed;


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
{
    GraphicsDevice.Clear(Color.CornflowerBlue);

    _spriteBatch.Begin();
    _spriteBatch.Draw(_backgroundTexture, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
    
    float x = _screenCenter.X + _rotationRadius * (float)Math.Cos(_rotationAngle);
        float y = _screenCenter.Y + _rotationRadius * (float)Math.Sin(_rotationAngle);
        Vector2 logoPosition = new Vector2(x, y);

        _spriteBatch.Draw(
            _logoTexture,
            logoPosition,
            null,
            Color.White,
            0f,               // Keine Rotation des Logos selbst
            _logoOrigin,
            0.3f,               // Skalierung (1 = Originalgröße)
            SpriteEffects.None,
            0f
        );
        _spriteBatch.End();

        base.Draw(gameTime);
}

    }
