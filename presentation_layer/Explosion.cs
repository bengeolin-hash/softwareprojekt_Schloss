using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

public class Explosion
{
    private Texture2D spriteSheet;
    private Vector2 position;
    private int frameWidth, frameHeight;    // Dimension of each frame in the Sprite Sheet
    private int totalFrames;
    private int currentFrame;
    private float frameDuration;
    private float elapsedTime;
    private float maxRadius;        //Current Radius of the explosion (used for scaling)
    private float currentRadius;
    private bool isFinished;

    public bool IsFinished => isFinished;

    public Explosion(Texture2D spriteSheet, Vector2 position, int frameWidth, int frameHeight, int totalFrames, float maxRadius, float animationDuration)
    {
        this.spriteSheet = spriteSheet;
        this.position = position;
        this.frameWidth = frameWidth;
        this.frameHeight = frameHeight;
        this.totalFrames = totalFrames;
        this.maxRadius = maxRadius;
        
        // Calculate the duration of each frame based on the total animation duration
        this.frameDuration = animationDuration / totalFrames;
        this.elapsedTime = 0f;
        this.currentFrame = 0;
        this.isFinished = false;
    }

    public void Update(GameTime gameTime)
    {
        if (isFinished) return;

        elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Update the current frame
        if (elapsedTime >= frameDuration)
        {
            elapsedTime -= frameDuration; // Reset elapsed time for the next frame
            currentFrame++;

            if (currentFrame >= totalFrames)
            {
                isFinished = true; // Animation is complete
            }
        }

        // Scale the radius based on animation progress
        currentRadius = (currentFrame / (float)totalFrames) * maxRadius;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (isFinished) return;

        // Calculate the source rectangle for the current frame
        Rectangle sourceRect = new Rectangle(currentFrame * frameWidth, 0, frameWidth, frameHeight);
        
        // Determine the scaling factor based on the current radius
        float scale = currentRadius / (frameWidth / 2.0f);

        // Draw the current frame of the explosion with scaling
        spriteBatch.Draw(
            spriteSheet,              // Texture to draw
            position,                 // Position on the screen
            sourceRect,               // Source rectangle from the sprite sheet
            Color.White,              // Color tint (none applied)
            0f,                       // Rotation (none)
            new Vector2(frameWidth / 2f, frameHeight / 2f), // Origin (center of the frame)
            scale,                    // Scaling factor
            SpriteEffects.None,       // No sprite effects
            0f                        // Draw layer depth
        );
    }
}