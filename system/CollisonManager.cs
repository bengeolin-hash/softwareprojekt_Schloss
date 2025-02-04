using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

public class CollisonManager
{
    // for switching between room and level (we may want to move it to CollisionManager?)
    // true if Rectancles overlap, false if not
    public static bool CheckCollisionRectangle(Rectangle r1, Rectangle r2)
    {
        if (r1.Intersects(r2)) {return true;}
        return false;
    }

    public static float CheckDistance(Vector2 vector1, Vector2 vector2)
    {
        Vector2 dist = vector1 - vector2;
        return dist.Length();
    }
    
    // just checking whether colliding (no concequences implemented here)
    public static bool IsColliding(CollidingObject object1, CollidingObject object2)
    {
        // handle exeption Type == null?
        if (object1 is Player player)
        {
            if (object2 is Enemy enemy)
            {
                float radius = enemy._enemySpriteSheet.Width / 2f + player.SpriteSheet.Width / 2f;
                if (Vector2.Distance(player.Position, enemy.Position) < radius)
                {
                    Console.WriteLine(("collision of player and enemy \n"));
                    return true;
                }
                return false;
            }
            if (object2 is Weapon weapon)
            {
                // EntityType.Weapon must belong to Enemy 
                //checking whether EntityType.Weapon is in inventar?
                return false;
            }
            if (object2.Type == EntityType.Curse)
            {
                return false;
            }
            
            
        }

        if (object1.Type == EntityType.Enemy)
        {
            if (object2.Type == EntityType.Player)
            {
                return false;
            }
            if (object2.Type == EntityType.Enemy)
            {
                return false;
            }
            if (object2.Type == EntityType.Weapon)
            {
                return false;
            }
            if (object2.Type == EntityType.Curse)
            {
                return false;
            }
        }
        
        if (object1.Type == EntityType.Weapon)
        {
            if (object2.Type == EntityType.Player)
            {
                return false;
            }
            if (object2.Type == EntityType.Enemy)
            {
                return false;
            }
            if (object2.Type == EntityType.Weapon)
            {
                return false;
            }
            if (object2.Type == EntityType.Curse)
            {
                return false;
            }
        }
        if (object1.Type == EntityType.Curse)
        {
            if (object2.Type == EntityType.Player)
            {
                return false;
            }
            if (object2.Type == EntityType.Enemy)
            {
                return false;
            }
            if (object2.Type == EntityType.Weapon)
            {
                return false;
            }
            if (object2.Type == EntityType.Curse)
            {
                return false;
            }
        }
        
        return false;
    }

    // consequemces of a collsion: eg decrease live, play sound when colliding
    public static void ResolveCollision(CollidingObject object1, CollidingObject object2)
    {
        
    }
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
    
            float p1Radius = (p1.Texture.Width * p1.GetScaling() + p1.Texture.Height * p1.GetScaling()) / 4f;
            float p2Radius = (p2.Texture.Width * p2.GetScaling() + p2.Texture.Height * p2.GetScaling()) / 4f;
    
            return distance < (p1Radius + p2Radius);
        }
}