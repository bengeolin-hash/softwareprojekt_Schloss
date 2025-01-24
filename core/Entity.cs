using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public abstract class Entity : Collidable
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
    
    public int maxLifePoints = 100;
    public int lifePoints { get { return _lifePoints; } set { if (vulnarable) _lifePoints = value; } }
    private int _lifePoints = 20;
    public bool vulnarable = true;

    private Vector2 _pos;
    public Vector2 position { get { return _pos; } protected set { _pos = value; } }
    
    protected const int RectangleSize = 50;

    protected int frameColumns;
    protected int frameRows;

    protected Texture2D _pixel;
    protected Vector2 healthBarPosition;
    protected int healthBarWidth;
    protected int healthBarHeight;
    Color healthBarColor;



    protected readonly Random Random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
    
    
    public Entity(int frameColumns, int frameRows, float frameRate)
    {
        this.frameColumns = frameColumns;
        this.frameRows = frameRows;
        this.frameRate = frameRate;

        _pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected void Initialize()
    {
        frameWidth = SpriteSheet.Width / frameColumns;
        frameHeight = SpriteSheet.Height / frameRows;
        totalFrames = frameColumns * frameRows;
        
        // Lebensbalken
        if (this is Player)
        {
            healthBarColor = Color.LawnGreen;
            healthBarWidth = 200;
            healthBarHeight = 20;
            
        }
        else
        {
            healthBarColor = Color.Red;
            healthBarWidth = 50;
            healthBarHeight = 5;
        }

    }

    protected void DrawHealthBar()
    {
        // Hintergrundbalken (grau)
        
        Rectangle backgroundRect = new Rectangle((int)healthBarPosition.X, (int)healthBarPosition.Y, healthBarWidth, healthBarHeight);
        Globals.SpriteBatch.Draw(_pixel, backgroundRect, Color.Gray);
        
        int lifeBarWidth = (int)(healthBarWidth * ((float)lifePoints / maxLifePoints)); // Breite basierend auf Lebenspunkten
        Rectangle lifeBarRect = new Rectangle((int)healthBarPosition.X, (int)healthBarPosition.Y, lifeBarWidth, healthBarHeight);
        Globals.SpriteBatch.Draw(_pixel, healthBarPosition, lifeBarRect, healthBarColor, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1);
    }
    
    public void Update()
    {
        // Zeit f�r das n�chste Frame-Update berechnen
        timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;
        if (timeCounter > frameRate)
        {
            currentFrame++;             // n�chster Frame
            timeCounter -= frameRate;   // Zeit zur�cksetzen

            if (currentFrame >= totalFrames)    // Zur�ck zum Anfang wenn Frames durch sind
                currentFrame = 0;
        }
    }

    public bool moveIfPossible(int dx, int dy, World world, TileManager tileManager)
    {
        Rectangle r = getWorldBBox();
        Rectangle rNew = r; // value copy
        rNew.Offset(dx, dy);
        if (tileManager.checkCollision(rNew, this)) return false;
        if (tileManager.NeedRegister(r, rNew) || (dx == 0 && dy == 0))
        {
            tileManager.Unregister(this);
            moveBy(dx, dy);
            tileManager.Register(this);
        }
        else moveBy(dx, dy);
        System.Diagnostics.Debug.Assert(currentBbox == rNew);
        return true;
    }

    public abstract void moveBy(int dx, int dy);

    public abstract Rectangle getWorldBBox();

    public Rectangle getBoundingBox()
    {
        return new Rectangle((int) position.X, (int) position.Y, frameWidth * scale, frameHeight * scale);
    }

    protected void drawDebugBox()
    {
        if (false)
        {
            Rectangle r2 = currentBbox;
            r2.Offset(-Globals.World.position);
            Globals.SpriteBatch.Draw(_pixel, r2, Type == EntityType.Enemy ? new Color(255, 0, 0, 128) : new Color(0, 255, 0, 128));
        }
    }
    
    // check
    public bool isAlive()
    {
        return lifePoints > 0f;
    }
}
