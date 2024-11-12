using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

// Klasse für Projektile //
public class Projectile
{
    public Vector2 Position; // Aktuelle Position Projektils
    public Vector2 Velocity; // Geschwindigkeit und Richtung Projektils
    public Texture2D Texture; // Bild des Projektils
    public bool IsActive; // Status des Projektils (aktiv oder inaktiv)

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
            Position += Velocity; // Position des Projektils basierend auf Geschwindigkeit aktualisieren

            _distanceTraveled += Velocity.Length(); // Zurückgelegte Distanz berechnen

            // Wenn maximale Distanz erreicht, Projektil deaktivieren
            if (_distanceTraveled >= _maxDistance)
            {
                IsActive = false;
            }
        }
    }

    public void ProjectilePhysics(GameTime gameTime)
    {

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


    public bool CheckCollisionWithWall(int width, int height)
    {
        return (this.Position.X <= 0 || this.Position.X > width) && (this.Position.Y >= 0 || this.Position.Y < height);

    }
}