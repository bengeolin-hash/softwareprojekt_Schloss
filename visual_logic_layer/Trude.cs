using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Schloss.logic_layer;
using Schloss.visual_logic_layer;

namespace Schloss;

public class Trude : CollidingObject
{
    
    public EntityType Type { get; set; }
    protected ContentManager Content;
    public Texture2D SpriteSheetStanding;
    public Texture2D SpriteSheetWalking;
    public Texture2D SpriteSheetKO;
    public Texture2D SpriteSheetAttacking;
    protected GraphicsDeviceManager _graphics;
    protected Player _player;
    
    protected int frameWidth;
    protected int frameHeight;
    protected int currentFrame; // aktueller Frame
    protected double timeCounter; // Zeit für den Frame wechseln
    protected double frameRate = 0.5; // Sekunden pro Frame
    protected int totalFrames; // Gesamtzahl der Frames im Sprite Sheet
    public bool goLeft = false; // Flip sprite if true
    protected const int scaleTrude = 10; // Skalierung speziell für Trude - da diese größer angezeigt werden soll.
    
    // Leben von Trude
    public int maxLifePoints = 500;
    public int lifePoints = 500;

    // Die States in denen sich Trude befinden kann:
    private enum TrudeState
    {
        STANDING,
        WALKING,
        KO,
        ATTACKING
    };
    private TrudeState _trudeState;
    
    public Vector2 position;
    
    protected const int RectangleSize = 50;

    // Für das Auslesen der einzelnen Bilder aus dem Sprite
    protected int frameColumns;
    protected int frameRows;
    
    public Trude(int frameColumns, int frameRows, ContentManager content, GraphicsDeviceManager graphics, Player player)
    {
        Content = content;
        _graphics = graphics;
        _player = player;
        
        this.frameColumns = frameColumns;
        this.frameRows = frameRows;
        
        _trudeState = TrudeState.STANDING;
        
        Type = EntityType.Trude;
        // Trudes Bilder:
        SpriteSheetStanding = Content.Load<Texture2D>("trudeSprites_standing");
        SpriteSheetWalking = Content.Load<Texture2D>("trudeSprites_walking");
        SpriteSheetKO = Content.Load<Texture2D>("trudeSprites_KO");
        SpriteSheetAttacking = Content.Load<Texture2D>("trudeSprites_attacking");
            
        position = new Vector2(_graphics.PreferredBackBufferWidth / (float)2 - RectangleSize / (float)2,
            _graphics.PreferredBackBufferHeight / (float)2 - RectangleSize / (float)2);
            
        Initialize();
    }

    protected void Initialize()
    {
        frameWidth = SpriteSheetStanding.Width / frameColumns;
        frameHeight = SpriteSheetStanding.Height / frameRows;
        totalFrames = frameColumns * frameRows;
    }

    public void SetLifepoints(int points)
    {
        /*
         Verrechnet Trudes Lebenspunkte mit dem eingegebenen Wert.
         -50 zieht 50 Punkte ab
         80 addiert 80 Punkte hinzu
         */
        
        // Falls ein Überlauf stattfinden sollte, wird stattdessen nur das Maximum erreicht.
        if ((lifePoints + points) >= maxLifePoints)
        {
            lifePoints = maxLifePoints;
        } else if ((lifePoints + points) <= maxLifePoints)
        {
            lifePoints = 0;
        } else
        {
            lifePoints += points;
        }
    }
    
    public void Update(GameTime gameTime, World world)
    {
        // Wenn Leben aufgebraucht, dann in den K.O Stand setzen:
        if (lifePoints <= 0)
        {
            _trudeState = TrudeState.KO;
        }
        else
        {
            _trudeState = TrudeState.STANDING;
        }
        
        switch (_trudeState)
        {
            case TrudeState.STANDING:
                // Zeit für das nächste Frame-Update berechnen:
                timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
                if (timeCounter > frameRate)
                {
                    currentFrame++; // Nächster Frame.
                    timeCounter -= frameRate;   // Zeit zurücksetzen

                     // Zurück zum Anfang wenn Frames durch sind:
                    if (currentFrame >= totalFrames)
                    {
                        currentFrame = 0;
                    }
                }
                break;
            case TrudeState.WALKING:
                // Zeit für das nächste Frame-Update berechnen:
                timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
                if (timeCounter > frameRate)
                {
                    currentFrame++; // Nächster Frame.
                    timeCounter -= frameRate;   // Zeit zurücksetzen

                    // Zurück zum Anfang wenn Frames durch sind:
                    if (currentFrame >= totalFrames)
                    {
                        currentFrame = 0;
                    }
                }
                if ((_player.position.X - world.position.X) < position.X)
                {
                    position.X += 1;
                }
                if ((_player.position.X - world.position.X) > position.X)
                {
                    position.X -= 1;
                }
                break;
            case TrudeState.KO:
                // Zeit für das nächste Frame-Update berechnen:
                timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
                if (timeCounter > frameRate)
                {
                    currentFrame++; // Nächster Frame.
                    timeCounter -= frameRate;   // Zeit zurücksetzen

                    // Zurück zum Anfang wenn Frames durch sind:
                    if (currentFrame >= totalFrames)
                    {
                        currentFrame = 0;
                    }
                }
                break;
            case TrudeState.ATTACKING:
                // Zeit für das nächste Frame-Update berechnen:
                timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
                if (timeCounter > frameRate)
                {
                    currentFrame++; // Nächster Frame.
                    timeCounter -= frameRate;   // Zeit zurücksetzen

                    // Zurück zum Anfang wenn Frames durch sind:
                    if (currentFrame >= totalFrames)
                    {
                        currentFrame = 0;
                    }
                }
                break;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        int columns = SpriteSheetStanding.Width / frameWidth;
        int row = currentFrame / columns;
        int column = currentFrame % columns;

        // Bereich für aktuellen Frame berechnen:
        Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);

        switch (_trudeState)
        {
            case TrudeState.STANDING:
                spriteBatch.Draw(SpriteSheetStanding,
                    position - worldPosition,
                    sourceRectangle,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    scaleTrude,
                    goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                    0f);
                break;
            case TrudeState.WALKING:
                spriteBatch.Draw(SpriteSheetWalking,
                    position - worldPosition,
                    sourceRectangle,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    scaleTrude,
                    goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                    0f);
                break;
            case TrudeState.KO:
                spriteBatch.Draw(SpriteSheetKO,
                    position - worldPosition,
                    sourceRectangle,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    scaleTrude,
                    goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                    0f);
                break;
            case TrudeState.ATTACKING:
                spriteBatch.Draw(SpriteSheetAttacking,
                    position - worldPosition,
                    sourceRectangle,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    scaleTrude,
                    goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                    0f);
                break;
        }
    }

    public Rectangle getBoundingBox()
    {
        return new Rectangle((int) position.X, (int) position.Y, frameWidth * scaleTrude, frameHeight * scaleTrude);
    }
}
