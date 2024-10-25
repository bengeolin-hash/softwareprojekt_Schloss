using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Microsoft.Xna.Framework.Audio; // Logo drehen lassen -> Math.PI benötigt

namespace SoftwarePraktikumGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _backgroundPicture;
    private Texture2D _logoMoving; // Logo ohne extra Klasse drehen lassen
    private Rectangle _movingLogoRectangle; // Genutzt für Maße des Logos und der Kollisionsabfrage mit der Maus
    
    private Sprite _sprite; // Sprite hinzufügen
    
    // Logo Variablen:
    private int _degree = 0;
    private int _radius = 0;
    public int _screenWidth;
    public int _screenHeight;
    private (int, int) _middlePosition = (0, 0);

    private SoundEffect _clickSound; // Mausklick und Sound abspielen
    private SoundEffect _missSound; // Mausklick und Sound abspielen
    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // Add your initialization logic here

        base.Initialize();
        
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // use this.Content to load your game content here
        _backgroundPicture = Content.Load<Texture2D>("Background");
        
        // Logo ohne extra Klasse drehen lassen:
        _logoMoving = Content.Load<Texture2D>("Unilogo");
        
        // Sprite hinzufügen
        Texture2D unilogoMoving = Content.Load<Texture2D>("Unilogo");
        Rectangle rectangle = new Rectangle(0, 0, 150, 150);
        _sprite = new Sprite(unilogoMoving, Vector2.Zero, rectangle, 150, 150);
        
        // Mausklick und Sound abspielen
        _clickSound = Content.Load<SoundEffect>("Logo_hit");
        _missSound = Content.Load<SoundEffect>("Logo_miss");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // Add your update logic here

        // Bildschirmgröße abrufen
        _screenWidth = GraphicsDevice.Viewport.Width; // alternativ _graphics.PreferredBackBufferWidth;
        _screenHeight = GraphicsDevice.Viewport.Height; // alternativ _graphics.PreferredBackBufferHeight;
        
        _middlePosition = (_screenWidth / 2, _screenHeight / 2);
        _radius = 100;
        if (this._degree < 360)
        {
            this._degree += 1;
        }
        else
        {
            this._degree = 0;
        }

        var calculatedPosition = GetCirclePosition((0, 0), _radius, _degree);
        Console.WriteLine($"Calculated position: ({calculatedPosition.Item1}, {calculatedPosition.Item2}) Middle Point: ({_middlePosition.Item1}, {_middlePosition.Item2})");
        
        _sprite.position.X = calculatedPosition.Item1 + _middlePosition.Item1 + 80;
        _sprite.position.Y = calculatedPosition.Item2 + _middlePosition.Item2 + 80;
        _movingLogoRectangle = new Rectangle((int)_sprite.position.X - _sprite.width, (int)_sprite.position.Y - _sprite.height, _sprite.width, _sprite.height);
        
        // Mausklick und Sound abfragen
        MouseState mouseState = Mouse.GetState();
        if (mouseState.LeftButton == ButtonState.Pressed) // Linke Maustaste abfragen
        {
            // Maus in Rectangle?
            if (_movingLogoRectangle.Contains(mouseState.Position))
            {
                _clickSound.Play();
            }
            else
            {
                _missSound.Play();
            }
        }
        
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // Add your drawing code here
        
        // Hintergrundbild
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp); // SamplerState PointClamp, zum scharfen Skalieren der Bilder.
        _spriteBatch.Draw(_backgroundPicture, new Rectangle(0, 0, _screenWidth, _screenHeight), Color.White);
        _spriteBatch.End();
        
        // Einfaches Bild ohne Klasse drehen lassen: "_logoMoging"
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_logoMoving, _movingLogoRectangle, Color.White);
        _spriteBatch.End();
        
        // Logo im Mittelpunkt
        /*
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_sprite.texture, new Rectangle(_middlePosition.Item1, _middlePosition.Item2, 10, 10), Color.Black);
        _spriteBatch.End();
        */
        
        base.Draw(gameTime);
    }
    public static (int, int) GetCirclePosition((int, int) middlePosition, int radius, int degree)
    {
        double radians = degree * (Math.PI / 180); // Umrechnung von Grad in Bogenmaß
        int x = middlePosition.Item1 + (int)(radius * Math.Cos(radians));
        int y = middlePosition.Item2 + (int)(radius * Math.Sin(radians));
        return (x, y);
    }
}

