using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace hausaufgabe;

public class Game1 : Game
{
    Texture2D ball;
    Vector2 ballPosition;
    private Vector2 rotationRadius;
    float ballSpeed;
    SoundEffect hit;
    SoundEffect miss;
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

        // TODO: Add your initialization logic here
        rotationRadius = new Vector2(_graphics.PreferredBackBufferWidth / 5, _graphics.PreferredBackBufferHeight / 5);

        ballPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2,
            _graphics.PreferredBackBufferHeight / 2) + rotationRadius;
        ballSpeed = 2f;
        base.Initialize();
    }

    
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        hit = Content.Load<SoundEffect>("Logo_hit");
        miss = Content.Load<SoundEffect>("Logo_miss");
        ball = Content.Load<Texture2D>("Unilogo");

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here
        float updatedBallSpeed = ballSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;



        var mState = Mouse.GetState();

        if (mState.LeftButton == ButtonState.Pressed)
        {
            // calc distance mousclick, center of ball
            //float x = ball.Width / 2.0f;
            // float y = ball.Height / 2.0f;
            // float rad = MathF.Sqrt(x * x + y * y);
            float rad = ball.Width / 12.0f;
            Vector2 mousePosition = new Vector2(mState.Position.X, mState.Position.Y);

// Calculate the distance vector from the ball to the mouse cursor
            Vector2 distanceVector = mousePosition - ballPosition;
            if (distanceVector.Length() < rad)
            {
                //play sound
                hit.Play();
            }
            else

            {
                //play other sound
                miss.Play();
            }
        }


// MOVEMENT added, later
        float rot_x = rotationRadius.X * MathF.Cos(updatedBallSpeed) - rotationRadius.Y * MathF.Sin(updatedBallSpeed);
        float rot_y = rotationRadius.X * MathF.Sin(updatedBallSpeed) + rotationRadius.Y * MathF.Cos(updatedBallSpeed);
        rotationRadius = new Vector2(rot_x, rot_y);
        ballPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2,
            _graphics.PreferredBackBufferHeight / 2) + rotationRadius;

        base.Update(gameTime);
    }
    

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();
        // Step 1: Calculate the target size for the ball
        float targetSize = Math.Min(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight) / 6.0f;

        // Step 2: Calculate the scaling factor based on the original ball size
        float scale = targetSize / Math.Max(ball.Width, ball.Height);
        _spriteBatch.Draw(
            ball,
            ballPosition,
            null,
            Color.White,
            0f,
            new Vector2(ball.Width / 2, ball.Height / 2),
            new Vector2(scale, scale),
            SpriteEffects.None,
            0f
        );
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}