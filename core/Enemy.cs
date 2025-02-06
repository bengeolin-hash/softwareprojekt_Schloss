using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;


namespace Schloss;

/* all Coordinates are absolute Coordinates not World
 */

public class Enemy : Entity
{
    public Texture2D _enemySpriteSheet;
    int _enemyType;
    protected int Speed;
    public int Damage;
    public int AttackRange = 100;
    public float AttackCooldown;
    public float attackTimer = 0f;
    protected int framesPerMove = 0;
    
    public bool IsFrozen = false;
    protected float _freezeTimer = 0f;
    
    public bool IsBurning = false;
    protected float _timeSinceLastDamage = 0f;
    protected float _burnInterval = 0.25f;
    protected float _burnTimer = 0f;

    protected int _burningDamage = 0;
    
    public bool IsDead = false;
    
    protected float _lastMove = 0;
    protected Vector2 _lwp = new Vector2();
    protected List<Vector2> _path = new List<Vector2>();
    public bool WillBeKilledNextUpdate = false; // Wenn True, dann wird dieser Gegener im nächsten Update entfernt (brauche ich, wenn die Geister ihn töten).

    // Burning Animations
    private Texture2D burningSprite;
    private Rectangle[] fireCastFrames;
    private int currentFrame = 0;
    private double frameTime = 100; // Zeit pro Frame in Millisekunden

    protected Rectangle RoomArea;
    
    private string damageText;
    private double showDamageDuration = 5;
    private double showDamageTimer = 0;
    private DamageNumber _damageNumber;

    protected Enemy(Rectangle roomArea):
        base( 4, 1, 0.8f)
    {
        Type = EntityType.Enemy;
        RoomArea = roomArea;
        
        // random position for enemy spawn
        Random random = new Random();
        int padding = 300;
        
        // Define the spawn bounds with padding
        int minX = RoomArea.X + padding;
        int maxX = RoomArea.X + RoomArea.Width - padding;
        int minY = RoomArea.Y + padding;
        int maxY = RoomArea.Y + RoomArea.Height - padding;
        
        // Ensure the spawn area is valid
        if (maxX > minX && maxY > minY)
        {
            int spawnX = random.Next(minX, maxX);
            int spawnY = random.Next(minY, maxY);

            // Set enemy position
            Position = new Vector2(spawnX, spawnY);
        }
        
        // get everythign for animating enemy on fire
        frameTime = 500;
        burningSprite = Globals.Content.Load<Texture2D>("fireEffect");
        int frameWidth = burningSprite.Width / 4; // 30 Frames
        int frameHeight = burningSprite.Height;

        fireCastFrames = new Rectangle[4];
        for (int i = 0; i < 4; i++)
        {
            fireCastFrames[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight);
        }
        
        CurrentBbox = GetWorldBBox();
        damageText = "";
    }

    public void InitializeEnemyStats()
    {
        LifePoints = MaxLifePoints;
        HealthBar = new StatusBar(76, 5);
    }

    public void Freeze(float duration)
    {
        IsFrozen = true;
        _freezeTimer = duration;
    }

    public void Burn(int damage, float duration)
    {
        IsBurning = true;
        _timeSinceLastDamage = 0;
        _burnTimer = duration;
        _burningDamage = damage;
    }

    public void ShowDamage(int damage)
    {
        _damageNumber = new DamageNumber(Position, damage, 20);
    }
    
    public virtual void Update()
    {
        if (LifePoints <= 0)
        {
            IsDead = true;
            return;
        }
        
        
        if (IsFrozen)
        {
            _freezeTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_freezeTimer <= 0)
            {
                IsFrozen = false; 
            }
            return; 
        }

        if (IsBurning)
        {
            _timeSinceLastDamage += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            _burnTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_timeSinceLastDamage >= _burnInterval)
            {
                LifePoints -= _burningDamage;
                ShowDamage(_burningDamage);
                _timeSinceLastDamage = 0f;
            }

            if (_burnTimer <= 0)
            {
                IsBurning = false;
            }
        }

        _damageNumber?.Update();

        if (framesPerMove-- < 0)
        {
            if ((_lwp - Globals.World.Position).Length() > 25) _path = new List<Vector2>();
            framesPerMove = 2;
            if (_path == null)
            {
                int dx = (Position.X < Globals.Player.Position.X + Globals.World.Position.X) ? Speed : -Speed;
                int dy = (Position.Y < Globals.Player.Position.Y + Globals.World.Position.Y) ? Speed : -Speed;
                bool possible = MoveIfPossible(dx, dy);
                if (!possible) _path = new List<Vector2>();
            }
            else
            {
                if (_path.Count == 0)
                {
                    _path = new AStar(RoomArea, GetRealWorldBbox(), Globals.TileManager, 3, this, Globals.Player)
                    .MakePath(Globals.Player.GetWorldBBox().Location.ToVector2(), Position);
                    _lwp = Globals.World.Position;
                }
                if (_path == null) return;
                if (_path.Count == 0) return;
                Vector2 toMove = _path[0] - Position;
                Vector2 step = Vector2.Normalize(toMove) * Speed;
                if (toMove.Length() < 0.5 || toMove.Length() < step.Length())
                {
                    step = toMove;
                    _path.RemoveAt(0);
                }
                bool possible = MoveIfPossible((int)step.X, (int)step.Y);
                if (!possible) _path = new List<Vector2>();
            }
        }
        
        base.Update();
    }

    public virtual void Draw()
    {
        // Draw Enemy Texture
        int columns = SpriteSheet.Width / FrameWidth;
        int row = CurrentFrame / columns;
        int column = CurrentFrame % columns;

        // Draw Healthbar
        var healthBarPosition = new Vector2(Position.X - Globals.World.Position.X, Position.Y - Globals.World.Position.Y - 20);
        HealthBar.Draw(LifePoints, MaxLifePoints, Color.Red, healthBarPosition);
        
        // bereich für aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * FrameWidth, row * FrameHeight, FrameWidth, FrameHeight);
        var origin = new Vector2(sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);
        Globals.SpriteBatch.Draw(SpriteSheet, Position - Globals.World.Position, sourceRectangle, IsBurning ? Color.Red : IsFrozen ? Color.CornflowerBlue : Color.White, 0f, Vector2.Zero, 
                        Scale, IsFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        
        // Draw Debug Info
        Globals.DrawDebugBox(CurrentBbox);
        
        // Schaden anzeigen
        if (showDamageTimer >= showDamageDuration)
        {
            Globals.SpriteBatch.DrawString(Globals.fontSmall, $"-{damageText}", Position - Globals.World.Position + new Vector2(50, -100), Color.Aquamarine);
            showDamageTimer += Globals.GameTime.ElapsedGameTime.TotalSeconds;
        }
        
        /*if (_path is { Count: > 0 })
        {
            Vector2 p = Position;
            foreach (Vector2 vec in _path)
            {
                DrawLine(Globals.SpriteBatch, p, vec);
                p = vec;
            }
        }*/
        
        // draw fire flame if entity is burning
        if (IsBurning && burningSprite != null)
        {
            currentFrame = (currentFrame + 1) % fireCastFrames.Length;
 
            Console.WriteLine("drawing enemy on FIRE\n");
            Vector2 flamePosition = new Vector2(
                Position.X- Globals.World.Position.X+SpriteSheet.Width/2, 
                Position.Y-Globals.World.Position.Y
            );
                
            Globals.SpriteBatch.Draw(burningSprite, flamePosition, fireCastFrames[currentFrame], Color.White);

        }
        
        
        _damageNumber?.Draw();
    }

    private Rectangle ToRect(Vector2 a, Vector2 b)
    {
        //we need to figure out the top left and bottom right coordinates
        //we need to account for the fact that a and b could be any two opposite points of a rectangle, not always coming into this method as topleft and bottomright already.
        int smallestX = (int)Math.Min(a.X, b.X); //Smallest X
        int smallestY = (int)Math.Min(a.Y, b.Y); //Smallest Y
        int largestX = (int)Math.Max(a.X, b.X);  //Largest X
        int largestY = (int)Math.Max(a.Y, b.Y);  //Largest Y

        //calc the width and height
        int width = largestX - smallestX;
        int height = largestY - smallestY;

        //assuming Y is small at the top of screen
        return new Rectangle(smallestX, smallestY, width, height);
    }

    protected void DrawLine(SpriteBatch spriteBatch, Vector2 from, Vector2 to)
    {
        var r2 = ToRect(to, from);
        if (r2.Width == 0) r2.Width = 2;
        if (r2.Height == 0) r2.Height = 2;
        r2.X -= (int) Globals.World.Position.X;
        r2.Y -= (int) Globals.World.Position.Y;
        spriteBatch.Draw(Globals.Pixel, r2, new Color(200, 200, 0, 128));
    }

    public override void MoveBy(int dx, int dy)
    {
        Vector2 p = Position;
        p.X += dx;
        p.Y += dy;
        Position = p;
        if (dx != 0)
        {
            // GoLeft = dx < 0 && _lastMove < 0;
            _lastMove = dx;
        }
        CurrentBbox = GetWorldBBox();
    }

    public override Rectangle GetWorldBBox()
    {
        Rectangle r = new Rectangle((int)Position.X, (int)Position.Y, FrameWidth * Scale, FrameHeight * Scale);
        r.X += r.Width/10;
        r.Y += r.Height/10;
        r.Width -= r.Width/5;
        r.Height -= r.Height/5;
        return r;
    }

    protected Rectangle GetRealWorldBbox() { return new Rectangle((int)Position.X, (int)Position.Y, FrameWidth * Scale, FrameHeight * Scale); }
}