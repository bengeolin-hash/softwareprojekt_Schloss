using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

public class Explosion
{
    private readonly Texture2D _spriteSheet;
    private readonly Vector2 _position;
    private readonly int _frameWidth, _frameHeight;    // Dimension of each frame in the Sprite Sheet
    private readonly int _totalFrames;
    private int _currentFrame;
    private readonly float _frameDuration;
    private float _elapsedTime;
    private readonly float _maxRadius;        //Current Radius of the explosion (used for scaling)
    private float _currentRadius;
    private bool _isFinished;

    public bool IsFinished => _isFinished;

    public Explosion(Texture2D spriteSheet, Vector2 position, int frameWidth, int frameHeight, int totalFrames, float maxRadius, float animationDuration)
    {
        _spriteSheet = spriteSheet;
        _position = position;
        _frameWidth = frameWidth;
        _frameHeight = frameHeight;
        _totalFrames = totalFrames;
        _maxRadius = maxRadius;
        
        // Calculate the duration of each frame based on the total animation duration
        _frameDuration = animationDuration / _totalFrames;
        _elapsedTime = 0f;
        _currentFrame = 0;
        _isFinished = false;
    }

    public void Update()
    {
        if (_isFinished) return;

        _elapsedTime += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        // Update the current frame
        if (_elapsedTime >= _frameDuration)
        {
            _elapsedTime -= _frameDuration; // Reset elapsed time for the next frame
            _currentFrame++;

            if (_currentFrame >= _totalFrames)
            {
                _isFinished = true; // Animation is complete
            }
        }

        // Scale the radius based on animation progress
        _currentRadius = (_currentFrame / (float)_totalFrames) * _maxRadius;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (_isFinished) return;

        // Calculate the source rectangle for the current frame
        Rectangle sourceRect = new Rectangle(_currentFrame * _frameWidth, 0, _frameWidth, _frameHeight);
        
        // Determine the scaling factor based on the current radius
        float scale = _currentRadius / (_frameWidth / 2.0f);

        // Draw the current frame of the explosion with scaling
        spriteBatch.Draw(
            _spriteSheet,              // Texture to draw
            _position,                 // Position on the screen
            sourceRect,               // Source rectangle from the sprite sheet
            Color.White,              // Color tint (none applied)
            0f,                       // Rotation (none)
            new Vector2(_frameWidth / 2f, _frameHeight / 2f), // Origin (center of the frame)
            scale,                    // Scaling factor
            SpriteEffects.None,       // No sprite effects
            0f                        // Draw layer depth
        );
    }
}