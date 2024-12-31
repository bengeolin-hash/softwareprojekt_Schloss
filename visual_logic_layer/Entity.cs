using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Schloss.logic_layer;

namespace Schloss;

public class Entity : Collidable
{
    public EntityType Type { get; set; }         // e g "player" "enemy" "weapon"
    public Texture2D SpriteSheet;
    protected int frameWidth;
    protected int frameHeight;
    protected int currentFrame;           // aktueller Frame
    protected double timeCounter;         // Zeit f�r den Frame wechsel
    protected double frameRate;           // Sekunden pro Frame (z.B 0.1s f�r 10 fps)
    protected int totalFrames;            // gesamtzahl der Frames im Sprite Sheet
    public bool goLeft = false;           // flip sprite if true
    protected const int scale = 5;        // skalierung

    protected ContentManager Content;
    
    public int maxLifePoints = 100;
    public int lifePoints = 20;

    private Vector2 _pos;
    public Vector2 position { get { return _pos; } protected set { _pos = value; } }
    
    protected GraphicsDeviceManager _graphics;
    protected const int RectangleSize = 50;

    protected int frameColumns;
    protected int frameRows;

    private Texture2D _pixel;
    
    
    public Entity(int frameColumns, int frameRows, ContentManager content, GraphicsDeviceManager graphics, float frameRate)
    {
        this.frameColumns = frameColumns;
        this.frameRows = frameRows;
        this.frameRate = frameRate;

        Content = content;
        _graphics = graphics;
        _pixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected void Initialize()
    {
        frameWidth = SpriteSheet.Width / frameColumns;
        frameHeight = SpriteSheet.Height / frameRows;
        totalFrames = frameColumns * frameRows;
    }
    
    public void Update(GameTime gameTime)
    {
        // Zeit f�r das n�chste Frame-Update berechnen
        timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
        if (timeCounter > frameRate)
        {
            currentFrame++;             // n�chster Frame
            timeCounter -= frameRate;   // Zeit zur�cksetzen

            if (currentFrame >= totalFrames)    // Zur�ck zum Anfang wenn Frames durch sind
                currentFrame = 0;
        }
    }

    public void moveIfPossible(int dx, int dy, World world, TileManager tileManager)
    {
        Rectangle r = getWorldBBox(world);
        Rectangle rNew = r; // value copy
        rNew.Offset(dx, dy);
        if (tileManager.checkCollision(rNew, this)) return;
        moveBy(dx, dy, world);
        if (tileManager.NeedRegister(r, rNew) || (dx == 0 && dy == 0))
        {
            tileManager.Unregister(this);
            tileManager.Register(rNew, this);
        }
        currentBbox = rNew;
        System.Diagnostics.Debug.Assert(currentBbox == getWorldBBox(world));
    }

    public virtual void moveBy(int dx, int dy, World world) {}

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        int columns = SpriteSheet.Width / frameWidth;
        int row = currentFrame / columns;
        int column = currentFrame % columns;

        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
        if (false)
        {
            Rectangle r = registeredBbox;
            Rectangle r2 = currentBbox;
            r2.Offset(-worldPosition);
            r.Offset(-worldPosition);
            spriteBatch.Draw(_pixel, r, Type == EntityType.Enemy ? Color.Red : Color.Green);
            spriteBatch.Draw(_pixel, r2, Type == EntityType.Enemy ? new Color(255, 0, 0, 128) : new Color(0, 255, 0, 128));
        }

        if (Type == EntityType.Enemy)
        {
            spriteBatch.Draw(SpriteSheet,
                position - worldPosition,
                sourceRectangle,
                Color.White,
                0f,
                Vector2.Zero,
                scale,
                goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                0f);

        } else if (Type == EntityType.Player)
        {
            spriteBatch.Draw(SpriteSheet,
                position,
                sourceRectangle,
                Color.White,
                0f,
                Vector2.Zero,
                scale,
                goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                0f);
        }
    }

    public Rectangle getBoundingBox()
    {
        return new Rectangle((int) position.X, (int) position.Y, frameWidth * scale, frameHeight * scale);
    }
    
    // check
    public bool isAlive()
    {
        return lifePoints > 0f;
    }
}
