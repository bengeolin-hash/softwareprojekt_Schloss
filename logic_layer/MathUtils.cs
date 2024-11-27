using System;
using Microsoft.Xna.Framework;

namespace Schloss.logic_layer;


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
}