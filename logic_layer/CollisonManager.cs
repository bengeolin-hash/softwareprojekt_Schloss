using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss.logic_layer;

public static class CollisonManager
{
    public static bool CheckCollisionWithWall(Vector2 position, Texture2D texture, float scaling, int width, int height)
        {
            return position.X <= (0 - texture.Width * scaling) ||
                   position.X > (width - texture.Width * scaling) ||
                   position.Y <= (0 - texture.Height * scaling) ||
                   position.Y > (height - texture.Height * scaling);
        }
    
    public static bool CheckCollisionBetweenProjectiles(Projectile p1, Projectile p2)
        {
            Vector2 p1Center = p1.GetCenter();
            Vector2 p2Center = p2.GetCenter();
            float distance = Vector2.Distance(p1Center, p2Center);
    
            float p1Radius = (p1.Texture.Width * p1.scaling + p1.Texture.Height * p1.scaling) / 4f;
            float p2Radius = (p2.Texture.Width * p2.scaling + p2.Texture.Height * p2.scaling) / 4f;
    
            return distance < (p1Radius + p2Radius);
        }
}