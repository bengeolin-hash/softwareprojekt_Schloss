using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public abstract class Entity : Collidable
{
    public EntityType Type { get; set; }         // e g "player" "enemy" "weapon"
    public Texture2D SpriteSheet;
    protected int FrameWidth;
    protected int FrameHeight;
    protected int CurrentFrame;           // aktueller Frame
    protected double TimeCounter;         // Zeit f�r den Frame wechsel
    protected int TotalFrames;            // gesamtzahl der Frames im Sprite Sheet
    public bool _isFacingLeft = false;           // flip sprite if true
    protected const int Scale = 5;        // skalierung
    
    public int MaxLifePoints = 100;
    public int LifePoints { get { return _lifePoints; } set { if (Vulnarable) _lifePoints = value; } }
    private int _lifePoints = 20;
    public bool Vulnarable = true;

    public Vector2 Position { get; protected set; }

    protected const int RectangleSize = 50;

    protected int FrameColumns;
    protected readonly int FrameRows;
    protected float FrameRate;

    protected StatusBar HealthBar;

    protected readonly Texture2D Pixel;
    
    public Entity(int frameColumns, int frameRows, float frameRate)
    {
        FrameColumns = frameColumns;
        FrameRows = frameRows;
        FrameRate = frameRate;

        
        Pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        Pixel.SetData([Color.White]);
    }

    protected void Initialize()
    {
        FrameWidth = SpriteSheet.Width / FrameColumns;
        FrameHeight = SpriteSheet.Height / FrameRows;
        TotalFrames = FrameColumns * FrameRows;
    }
    
    public void Update()
    {
        // Zeit f�r das n�chste Frame-Update berechnen
        TimeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;
        if (TimeCounter > FrameRate)
        {
            CurrentFrame++;             // n�chster Frame
            TimeCounter -= FrameRate;   // Zeit zur�cksetzen

            if (CurrentFrame >= TotalFrames)    // Zur�ck zum Anfang wenn Frames durch sind
                CurrentFrame = 0;
        }
    }

    public bool MoveIfPossible(int dx, int dy)
    {
        Rectangle r = GetWorldBBox();
        Rectangle rNew = r; // value copy
        rNew.Offset(dx, dy);
        if (Globals.TileManager.checkCollision(rNew, this)) return false;
        if (Globals.TileManager.NeedRegister(r, rNew) || (dx == 0 && dy == 0))
        {
            Globals.TileManager.Unregister(this);
            MoveBy(dx, dy);
            Globals.TileManager.Register(this);
        }
        else MoveBy(dx, dy);
        System.Diagnostics.Debug.Assert(CurrentBbox == rNew);
        return true;
    }

    public abstract void MoveBy(int dx, int dy);

    public abstract Rectangle GetWorldBBox();

    public Rectangle GetBoundingBox()
    {
        return new Rectangle((int) Position.X - FrameWidth * Scale / 2, (int) Position.Y - FrameHeight * Scale / 2, FrameWidth * Scale, FrameHeight * Scale);
    }

    protected void DrawDebugBox()
    {
        if (true)
        {
            Rectangle r2 = CurrentBbox;
            r2.Offset(-Globals.World.Position);
            Globals.SpriteBatch.Draw(Pixel, r2, Type == EntityType.Enemy ? new Color(255, 0, 0, 128) : new Color(0, 255, 0, 128));
        }
    }
    
    // check
    public bool isAlive()
    {
        return LifePoints > 0f;
    }
}
