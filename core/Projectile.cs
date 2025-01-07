using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

// Klasse für Projektile
public class Projectile
{
    private World _world;
    public Vector2 Position; // Aktuelle Position Projektils
    public Vector2 TargetPosition; // Geschwindigkeit und Richtung Projektils
    private Vector2 _direction;
    private float _projectileSpeed = 5.0f;
    public Texture2D Texture; // Bild des Projektils
    public bool IsActive; // Status des Projektils (aktiv oder inaktiv)
    
    private  float _scaling = 1f; // fit picture to wanted size (needed for use of  right Texture-Width etc)

    private float _maxDistance = 500f; // Maximale Distanz, die Projektil fliegen kann
    private float _distanceTraveled = 0f; // Bereits zurückgelegte Distanz
    
    private static float _cooldownTime = 5f; // Cooldown-Zeit für alle Zauber in Sekunden
    private static float _cooldownTimer = 0f;

    // Konstruktor der Klasse
    public Projectile(World world, Texture2D texture, Vector2 position, Vector2 targetPosition, float scaling, float projectileSpeed)
    {
        _world = world;
        Texture = texture;
        Position = position;
        TargetPosition = targetPosition;
        _scaling = scaling;
        _projectileSpeed = projectileSpeed;
        _direction = new Vector2(Position.X, Position.Y) - new Vector2(TargetPosition.X, TargetPosition.Y);
        
        IsActive = true; // Projektil zu Beginn aktiv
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
            Position -= _direction * _projectileSpeed; // Position Projektil aktualisieren

            _distanceTraveled += _direction.Length(); // Zurückgelegte Distanz berechnen

            // Wenn maximale Distanz erreicht, Projektil deaktivieren
            if (_distanceTraveled >= _maxDistance)
            {
                IsActive = false;
            }
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (IsActive)
        {
            // Zeichnet Projektil an aktuellen Position
            spriteBatch.Draw(Texture, Position - _world.position, null, Color.White, 0f, Vector2.Zero, _scaling, SpriteEffects.None, 0f);
        }
    }
    
    // Get the center of the object:
    public Vector2 GetCenter()
    {
        return Position + new Vector2(Texture.Width * _scaling / 2f, Texture.Height * _scaling / 2f);
    }

    // Gibt die Breite des Projektils zurück:
    public float GetSize()
    {
        return Texture.Width;
    }
    
    public bool CheckCollisionWithWall(int width, int height)
    {
        return ((this.Position.X <= (0- this.Texture.Width * _scaling)) || (this.Position.X > (width-  this.Texture.Width * _scaling))
            || (this.Position.Y <= (0- this.Texture.Height * _scaling)) || this.Position.Y > (height-  this.Texture.Height * _scaling));

    }

    public float GetScaling()
    {
        return _scaling;
    }
    public bool CheckCollisionWithProjectile(Projectile other)
    {
        // Calculate the center of the current projectile
        Vector2 thisCenter = Position + new Vector2(Texture.Width * _scaling / 2f, Texture.Height * _scaling / 2f);

        // Calculate the center of the other projectile
        Vector2 otherCenter = other.Position + new Vector2(other.Texture.Width * other._scaling / 2f, other.Texture.Height * other._scaling / 2f);

        // Calculate the distance between the two centers
        float distance = Vector2.Distance(thisCenter, otherCenter);

        // Calculate the combined radius (approximation based on scaled width and height)
        float thisRadius = (Texture.Width * _scaling + Texture.Height * _scaling) / 4f;
        float otherRadius = (other.Texture.Width * other._scaling + other.Texture.Height * other._scaling) / 4f;

        // Check if the distance is less than the sum of the radii (indicating a collision)
        return distance < (thisRadius + otherRadius);
    }
}