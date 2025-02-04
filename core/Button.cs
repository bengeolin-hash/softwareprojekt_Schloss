using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class Button
{
    public string Label { get; }
    public Texture2D Texture { get; }
    public Rectangle Hitbox { get; set; }
    public Action OnClick { get; }

    public SpriteFont Font { get; }

    public float Scale { get; set; }

    private Color _defaultColor = Color.White; // Standardfarbe
    private Color _hoverColor = Color.LightGray; // Farbe beim Hover
    private Color _disabledColor = Color.DarkGray; // Farbe für deaktivierten Button
    private Color _fontColor = Color.Black; // Farbe für deaktivierten Button

    private Color _currentColor;

    private bool _isHovered;
    private bool _isEnabled;

    /// <param name="label">Text oder Beschreibung des Buttons (optional).</param>
    /// <param name="texture">Textur des Buttons.</param>
    /// <param name="position">Position des Buttons (linke obere Ecke).</param>
    /// <param name="size">Größe des Buttons (Breite, Höhe).</param>
    /// <param name="onClick">Aktion, die beim Klicken ausgeführt wird.</param>
    public Button(string label, Texture2D texture, Vector2 position, Vector2 size, Action onClick)
    {
        Label = label;
        Texture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        Hitbox = new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y);
        OnClick = onClick;
        _isEnabled = true; // Standardmäßig aktiviert
        _currentColor = _defaultColor;
        Scale = texture.Height / size.Y;
        Font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

    }

    /// <summary>
    /// Aktiviert oder deaktiviert den Button.
    /// </summary>
    /// <param name="enabled">`true`, um den Button zu aktivieren, `false`, um ihn zu deaktivieren.</param>
    public void SetEnabled(bool enabled)
    {
        _isEnabled = enabled;
        _currentColor = _isEnabled ? _defaultColor : _disabledColor;
    }

    /// <summary>
    /// Aktualisiert den Button und prüft auf Mausinteraktion.
    /// </summary>
    public void Update(MouseState mouseState, MouseState previousMouseState)
    {
        if (!_isEnabled)
            return; // Kein Update, wenn der Button deaktiviert ist

        Point mousePosition = mouseState.Position;
        _isHovered = Hitbox.Contains(mousePosition);

        // Hover-Farbe setzen
        _currentColor = _isHovered ? _hoverColor : _defaultColor;

        // Mausklick verarbeiten
        if (_isHovered && mouseState.LeftButton == ButtonState.Pressed &&
            previousMouseState.LeftButton == ButtonState.Released)
        {
            OnClick?.Invoke();
        }
    }

    public System.Drawing.Rectangle UpdateHitbox(int x, int y)
    {
        float scale = ScreenManager.scaleFactor;
        Hitbox = new Rectangle(x, y, (int)(Hitbox.Width* scale), (int)(Hitbox.Height*scale));
            // Beispiel: Mindestgröße sicherstellen
            if (Hitbox.Width < 450 || Hitbox.Height < 150)
                Hitbox = new Rectangle(x, y, 450, 150);
            if (Hitbox.Width < 45 || Hitbox.Height < 15)
                Hitbox = new Rectangle(x, y, 45, 15);
            return new System.Drawing.Rectangle(Hitbox.X, Hitbox.Y, Hitbox.Width, Hitbox.Height);


    }
    


    /// <summary>
    /// Zeichnet den Button auf den Bildschirm.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch)
    {

        spriteBatch.Draw(
            Texture,
            Hitbox, // Use the scaled destination rectangle
            null, // No source rectangle, draw the entire texture
            _currentColor, // Tint color
            0f, // No rotation
            Vector2.Zero, // Origin at the top-left corner
            SpriteEffects.None, // No sprite effects
            0f // Layer depth
        );

        Vector2 textSize = Font.MeasureString(Label);
        Vector2 textPosition = new Vector2(
            Hitbox.X + (Texture.Width / 2f) - (textSize.X / 2f), // Center the text horizontally
            Hitbox.Y + (Texture.Height / 2f) - (textSize.Y / 2f) // Center the text vertically
        );

        spriteBatch.DrawString(Font, Label, textPosition, _fontColor, 0f, Vector2.Zero,
            1.2f * ScreenManager.scaleFactor, SpriteEffects.None, 0f);
    }
}