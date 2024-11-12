using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CollisionAndSound;

public class Game1 : Game
{
    Texture2D comet;
    Texture2D background;
    Vector2 cometPosition;
    private Vector2 cometDirection;
    private Vector2 rotationRadius;
    float cometSpeed;
    private bool created_comet = false;
    Song hit;
    Song shot;
    Song collision;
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
        _graphics.ApplyChanges();
        cometDirection = new Vector2(-1, 0);
        cometSpeed = 0.1f;
        cometPosition = Vector2.Zero;
        base.Initialize();
    }

    
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        comet = Content.Load<Texture2D>("comet");
        background = Content.Load<Texture2D>("cosmos");
        hit = Content.Load<Song>("sword");
        shot = Content.Load<Song>("shot1");
        collision = Content.Load<Song>("collision1");

        

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();




        var mState = Mouse.GetState();
        if (mState.RightButton == ButtonState.Pressed)
        {
            MediaPlayer.Play(hit);
        }

        if (mState.LeftButton == ButtonState.Pressed)
        {
            MediaPlayer.Play(shot);
            created_comet = true; //comet = new comet;
            cometPosition = new Vector2(mState.Position.X, mState.Position.Y);


        }

        if (created_comet)
        {
            cometPosition = cometPosition + cometSpeed*cometPosition;
        }

        if (cometPosition.X <= 0)
        {
            MediaPlayer.Play(collision);
            created_comet = false;
        }

        base.Update(gameTime);
        
    }
    

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();
        if (created_comet)
        {
            // Calculate the target and scale size for the comet
            float targetSize = Math.Min(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight) / 6.0f;
            float scale = targetSize / Math.Max(comet.Width, comet.Height);
            _spriteBatch.Draw(
                comet,
                cometPosition,
                null,
                Color.White,
                0f,
                new Vector2(comet.Width / 2, comet.Height / 2),
                new Vector2(scale, scale),
                SpriteEffects.None,
                0f
            );
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
