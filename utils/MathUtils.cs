using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;


public class MathUtils
{
    /// <summary>
    /// Berechnet den euklidischen Abstand zwischen zwei 2D-Koordinatenpaaren.
    /// </summary>
    /// <param name="vector1">Das erste 2D-Koordinatenpaar (x, y).</param>
    /// <param name="vector2">Das zweite 2D-Koordinatenpaar (x, y).</param>
    /// <returns>Der Abstand als float.</returns>
    public static float GetDistance(Vector2 vector1, Vector2 vector2)
    {
        float dx = vector2.X - vector1.X;
        float dy = vector2.Y - vector1.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    // Methode zum Erstellen einer Kreistextur
    public static Texture2D CreateCircle(int radius, Color color, GraphicsDevice graphics)
    {
        if (radius < 1) radius = 1; // Radius darf nicht 0 sein.
        int diameter = radius * 2;
        Texture2D texture = new Texture2D(graphics, diameter, diameter);

        Color[] data = new Color[diameter * diameter];

        float center = radius;
        float radiusSquared = radius * radius;

        for (int y = 0; y < diameter; y++)
        {
            for (int x = 0; x < diameter; x++)
            {
                // Überprüfen, ob der Punkt innerhalb des Kreises liegt
                float distanceSquared = (x - center) * (x - center) + (y - center) * (y - center);
                if (distanceSquared <= radiusSquared)
                {
                    data[y * diameter + x] = color;
                }
                else
                {
                    data[y * diameter + x] = Color.Transparent;
                }
            }
        }

        texture.SetData(data);
        return texture;
    }
    
    // Convert from XNA Vector 2 to System-Numerics Vector2
    public static System.Numerics.Vector2 ToSystemNumerics(Vector2 xnaVector)
    {
        return new System.Numerics.Vector2(xnaVector.X, xnaVector.Y);
    }
    
    // Convert from System.Numerics Vector2 to XNA Vector2
    public static Vector2 ToXna(System.Numerics.Vector2 numericsVector)
    {
        return new Vector2(numericsVector.X, numericsVector.Y);
    }
    
}