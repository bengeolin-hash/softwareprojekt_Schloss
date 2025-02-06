using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

public class DamageNumber
{
    public Vector2 Position { get; set; }
    public int Damage { get; set; }
    public float Timer { get; set; }
    public float Duration { get; set; }
    public Color Color { get; set; }
    public float Scale { get; set; }
    public float Alpha { get; set; }

    public DamageNumber(Vector2 position, int damage, float duration)
    {
        Position = position;
        Damage = damage;
        Duration = duration;
        Timer = 0f;
        Color = Color.Red; // Standardfarbe
        Scale = 1f;
        Alpha = 1f;
    }

    public void Update()
    {
        Timer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        // Bewegung nach oben
        Position = new Vector2(Position.X, Position.Y + 0.5f);

        // Verblassen über die Zeit
        Alpha = 1f - (Timer / Duration);

        // Skalierung für eine kleine "Pop"-Animation
        if (Timer < Duration * 0.2f)
        {
            Scale = 1f + (Timer / (Duration * 0.2f)) * 0.5f;
        }
        else
        {
            Scale = MathHelper.Lerp(1.5f, 1f, (Timer - Duration * 0.2f) / (Duration * 0.8f));
        }
    }

    public void Draw()
    {
        if (Timer >= Duration) return;

        // Zeichne die Schadenszahl mit Animation
        Vector2 origin = Globals.fontSmall.MeasureString(Damage.ToString()) / 2;
        Globals.SpriteBatch.DrawString(
            Globals.fontSmall,
            Damage.ToString(),
            Position - Globals.World.Position,
            Color * Alpha,
            0f,
            origin,
            Scale,
            SpriteEffects.None,
            0f
        );
    }
}