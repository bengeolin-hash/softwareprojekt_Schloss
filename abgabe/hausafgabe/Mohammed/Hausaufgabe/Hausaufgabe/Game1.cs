using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Hausaufgabe;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    // Assets
    private Texture2D _background;
    private Texture2D _uniLogo;
    
    private SoundEffect _logoHitSound;
    private SoundEffect _logoMissSound;
    
    bool mousePressed;
    
    // Uni Logo Positioning and Movement
    private const int WindowWidth = 1280;
    private const int WindowHeight = 1024;
    private Vector2 _logoPosition = Vector2.Zero; // Starting position of the Uni Logo

    private Vector2 _windowCenter = new (WindowWidth / 2, WindowHeight / 2);

    private float _rotationAngle;

    private Rectangle _uniLogoHitBox;
    private const float LogoScale = 0.3f;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = WindowWidth;
        _graphics.PreferredBackBufferHeight = WindowHeight;
        _graphics.ApplyChanges();
        

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Load Images
        _background = Content.Load<Texture2D>("Background");
        _uniLogo = Content.Load<Texture2D>("Unilogo");

        
        // Load Sounds
        _logoHitSound = Content.Load<SoundEffect>("Logo_hit");
        _logoMissSound = Content.Load<SoundEffect>("Logo_miss");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        
        // Move Uni Logo, using x = r * cos(rotation angle), y = r * sin(rotation angle)
        _rotationAngle += (float)gameTime.ElapsedGameTime.TotalSeconds * 0.5f; // multiplied by 0.5f to slow the Movement

        int r = 300;
        _logoPosition.X = _windowCenter.X + r * (float)Math.Cos(_rotationAngle);
        _logoPosition.Y = _windowCenter.Y + r * (float)Math.Sin(_rotationAngle);
        
        int logoWidth = (int)(_uniLogo.Width * LogoScale);
        int logoHeight = (int)(_uniLogo.Height * LogoScale);
        
        // Create a hitbox for the uni logo to use the .Contain function to see if it was clicked on
        _uniLogoHitBox = new (
            (int)(_logoPosition.X - logoWidth / 2),
            (int)(_logoPosition.Y - logoHeight / 2),
            logoWidth,
            logoHeight
        );
        
        // Initialize Mouse
        MouseState mouse = Mouse.GetState();
        Point mousePosition = mouse.Position;
        
        if (mouse.LeftButton == ButtonState.Pressed && mousePressed == false)
        {
            mousePressed = true;

            // Check if the mouse is clicked while on the radius of the Uni Logo
            if (_uniLogoHitBox.Contains(mousePosition))
            {
                _logoHitSound.Play(); // Make Sound when the Uni Logo is pressed on with the mouse button
            }
            else
            {
                _logoMissSound.Play(); // Make Sound when the Uni Logo is pressed on with the mouse button
            }
        }

        if (mouse.LeftButton == ButtonState.Released)
        {
            mousePressed = false;
        }
        
        
        
        
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        _spriteBatch.Begin();
        // Background Image
        _spriteBatch.Draw(_background, new Vector2(0, 0), Color.White);
        
        // Uni-Logo Image
        _spriteBatch.Draw(_uniLogo, _logoPosition, null, Color.White, 0f, new Vector2(_uniLogo.Width / 2, _uniLogo.Height / 2), LogoScale, SpriteEffects.None, 0f);
        
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}