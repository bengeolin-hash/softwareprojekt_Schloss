using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

// Klasse für Projektile
public class Projectile : Collidable
{
    private World _world;
    public Vector2 Position; // Aktuelle Position Projektils
    public Vector2 TargetPosition; // Geschwindigkeit und Richtung Projektils
    private Vector2 _direction;
    private float _projectileSpeed = 5.0f;
    public Texture2D Texture; // Bild des Projektils
    public bool IsActive; // Status des Projektils (aktiv oder inaktiv)
    
    public readonly int Scaling = 1; // fit picture to wanted size (needed for use of  right Texture-Width etc)

    private float _maxDistance = 500f; // Maximale Distanz, die Projektil fliegen kann
    private float _distanceTraveled; // Bereits zurückgelegte Distanz
    
    public bool IsSpinning;   // Projektile können sich drehen. 
    private float _rotationAngle;  // Aktueller Rotationswinkel
    private readonly float _rotationSpeed = 0.15f;
    public bool Collided;

    // Konstruktor der Klasse
    public Projectile(World world, Texture2D texture, Vector2 position, Vector2 targetPosition, int scaling, float projectileSpeed)
    {
        _world = world;
        Texture = texture;
        Position = position;
        TargetPosition = targetPosition;
        Scaling = scaling;
        _projectileSpeed = projectileSpeed;
        _direction = new Vector2(Position.X, Position.Y) - new Vector2(TargetPosition.X, TargetPosition.Y);
        
        IsActive = true; // Projektil zu Beginn aktiv

        if (Texture != null)
        {
            CurrentBbox = new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                Texture.Width * Scaling,
                Texture.Height * Scaling
            );
        }
    }

    // Cooldown Logik für Zauber/Projektile
    public static void UpdateCooldown(GameTime gameTime)
    {
        
    }
    // Methode zum Aktualisieren der Projektilposition
    public void Update(GameTime gameTime)
    {
        if (IsActive)
        {
            float distance = _direction.Length();
            if (distance > 0) _direction.Normalize();
            Position -= (_direction * _projectileSpeed); // Position Projektil aktualisieren
            CurrentBbox = new Rectangle((int)Position.X, (int)Position.Y, Texture.Width * Scaling, Texture.Height * Scaling);
            
            _distanceTraveled += _direction.Length(); // Zurückgelegte Distanz berechnen

            if (IsSpinning)
            {
                Spin();
            }
            

            if (Globals.TileManager.checkCollision(this.CurrentBbox, Globals.Player))
            {
                //Console.WriteLine("Collided");
                Collided = true;
            }
            else
            {
                Collided = false;
            }
            
            // Wenn maximale Distanz erreicht, Projektil deaktivieren
            if (_distanceTraveled >= _maxDistance)
            {
                IsActive = false;
                Globals.TileManager.Unregister(this);
                Console.WriteLine("Unregistered Projectile");
            }
        }
    }

    /// <summary>
    /// Lege fest, wie weit die Projektile fliegen können.
    /// </summary>
    /// <param name="maxDistance">float = ab welcher Distanz die Projektile gelöscht werden.</param>
    /// <returns>Void.</returns>
    public void SetMaxDistance(float maxDistance)
    {
        _maxDistance = maxDistance;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (IsActive)
        {
            // Zeichnet Projektil an aktuellen Position
            spriteBatch.Draw(Texture, Position - Globals.World.Position, null, Color.White, _rotationAngle, new Vector2(Texture.Width/2, Texture.Height/2), Scaling, SpriteEffects.None, 0f);
        }
    }
    
    // Get the center of the object:
    public Vector2 GetCenter()
    {
        return Position + new Vector2(Texture.Width * Scaling/ 2f, Texture.Height * Scaling / 2f);
    }

    // Gibt die Breite des Projektils zurück:
    public float GetSize()
    {
        return Texture.Width;
    }
    
    public bool CheckCollisionWithWall(int width, int height)
    {
        return ((this.Position.X <= (0- this.Texture.Width * Scaling)) || (this.Position.X > (width-  this.Texture.Width * Scaling))
            || (this.Position.Y <= (0- this.Texture.Height * Scaling)) || this.Position.Y > (height-  this.Texture.Height * Scaling));

    }

    public float GetScaling()
    {
        return Scaling;
    }
    public bool CheckCollisionWithProjectile(Projectile other)
    {
        // Calculate the center of the current projectile
        Vector2 thisCenter = Position + new Vector2(Texture.Width * Scaling / 2f, Texture.Height * Scaling / 2f);

        // Calculate the center of the other projectile
        Vector2 otherCenter = other.Position + new Vector2(other.Texture.Width * other.Scaling / 2f, other.Texture.Height * other.Scaling / 2f);

        // Calculate the distance between the two centers
        float distance = Vector2.Distance(thisCenter, otherCenter);

        // Calculate the combined radius (approximation based on scaled width and height)
        float thisRadius = (Texture.Width * Scaling + Texture.Height * Scaling) / 4f;
        float otherRadius = (other.Texture.Width * other.Scaling + other.Texture.Height * other.Scaling) / 4f;

        // Check if the distance is less than the sum of the radii (indicating a collision)
        return distance < (thisRadius + otherRadius);
    }

    public void Spin()
    {
        _rotationAngle += _rotationSpeed;
        
        // Optional: Keep the angle within the range [0, 2π] for consistency
        if (_rotationAngle >= MathHelper.TwoPi)
        {
            _rotationAngle -= MathHelper.TwoPi;
        }
        else if (_rotationAngle < 0)
        {
            _rotationAngle += MathHelper.TwoPi;
        }
    }
}