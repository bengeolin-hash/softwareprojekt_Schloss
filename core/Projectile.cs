using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

// Klasse für Projektile //
// auch wenn wir keine Porjectile haben, erstmal behalten vllt weden die zu Zaubern "curses"
public class Projectile
{
    public Vector2 Position; // Aktuelle Position Projektils
    public Vector2 Velocity; // Geschwindigkeit und Richtung Projektils
    public Texture2D Texture; // Bild des Projektils
    public bool IsActive; // Status des Projektils (aktiv oder inaktiv)
    
    public float scaling =0.3f / 2; // fit picture to wanted size (needed for use of  right Texture-Width etc)

    private float _maxDistance = 500f; // Maximale Distanz, die Projektil fliegen kann
    private float _distanceTraveled = 0f; // Bereits zurückgelegte Distanz

    // Konstruktor der Klasse
    public Projectile(Texture2D texture, Vector2 screenCenter, Vector2 direction)
    {
        Texture = texture;
        Position = screenCenter;
        Velocity = direction * 5f; // Geschwindigkeit des Projektils
        IsActive = true; // Projektil zu Beginn aktiv
 

    }

    // Methode zum Aktualisieren der Projektilposition
    public void Update(GameTime gameTime)
    {
        if (IsActive)
        {
            Position += Velocity ; // Position des Projektils basierend auf Geschwindigkeit aktualisieren
            _distanceTraveled += Velocity.Length(); // Zurückgelegte Distanz berechnen

            // Wenn maximale Distanz erreicht, Projektil deaktivieren
            if (_distanceTraveled >= _maxDistance)
            {
                IsActive = false;
            }
        }
    }
    
    // Methode zum Zeichnen des Projektils
    public void Draw(SpriteBatch spriteBatch)
    {
        if (IsActive)
        {
            // Zeichnet Projektil an aktuellen Position
            spriteBatch.Draw(Texture, Position, null, Color.White, 0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0f);
        }
    }
// get the center of the object
    public Vector2 GetCenter()
    {
        return Position + new Vector2(Texture.Width / 2f, Texture.Height / 2f);
    }
    public bool CheckCollisionWithWall(int width, int height)
    {
        return ((this.Position.X <= (0- this.Texture.Width * this.scaling)) || (this.Position.X > (width-  this.Texture.Width * this.scaling))
            || (this.Position.Y <= (0- this.Texture.Height * this.scaling)) || this.Position.Y > (height-  this.Texture.Height * this.scaling));

    }
    public bool CheckCollisionWithProjectile(Projectile other)
    {
        // Calculate the center of the current projectile
        Vector2 thisCenter = Position + new Vector2(Texture.Width * scaling / 2f, Texture.Height * scaling / 2f);

        // Calculate the center of the other projectile
        Vector2 otherCenter = other.Position + new Vector2(other.Texture.Width * other.scaling / 2f, other.Texture.Height * other.scaling / 2f);

        // Calculate the distance between the two centers
        float distance = Vector2.Distance(thisCenter, otherCenter);

        // Calculate the combined radius (approximation based on scaled width and height)
        float thisRadius = (Texture.Width * scaling + Texture.Height * scaling) / 4f;
        float otherRadius = (other.Texture.Width * other.scaling + other.Texture.Height * other.scaling) / 4f;

        // Check if the distance is less than the sum of the radii (indicating a collision)
        return distance < (thisRadius + otherRadius);
    }
}