using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class BookGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _bookTexture;
    private List<Vector2> _bookPosition;
    private Vector2 _origin;
    private Random _random;
    private Rectangle _roomBounds;
    
    public BookGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        // Raumgrenzen festlegen (ganze Fenstergröße)
        _roomBounds = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
        _random = new Random();

        _bookPosition = new List<Vector2>();
        for (int i = 0; i < 5; i++) // 5 Bücher
        {
            _bookPosition.Add(GetRandomPosition(_roomBounds));
        }
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Buch-Textur laden
        _bookTexture = Content.Load<Texture2D>("book");

        // Ursprung für die Buch-Textur zentrieren
        _origin = new Vector2(_bookTexture.Width / 2, _bookTexture.Height / 2);
    }

    private Vector2 GetRandomPosition(Rectangle roomBounds)
    {
        // Zufällige Position innerhalb der Raumgrenzen berechnen
        int randomX = _random.Next(roomBounds.Left, roomBounds.Right);
        int randomY = _random.Next(roomBounds.Top, roomBounds.Bottom);
        return new Vector2(randomX, randomY);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();

        // Buch zeichnen
        foreach (var position in _bookPosition)
        {
            _spriteBatch.Draw(_bookTexture, position, null, Color.White, 0f, _origin, 1.0f, SpriteEffects.None, 0f);
        }

        base.Draw(gameTime);
    }
}
