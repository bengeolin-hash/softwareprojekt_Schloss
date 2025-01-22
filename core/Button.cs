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

    public float scale { get; set; }

    private Color _defaultColor = Color.White; // Standardfarbe
    private Color _hoverColor = Color.LightGray; // Farbe beim Hover
    private Color _disabledColor = Color.DarkGray; // Farbe für deaktivierten Button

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
        Texture = texture;
        Hitbox = new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y);
        OnClick = onClick;
        _isEnabled = true; // Standardmäßig aktiviert
        _currentColor = _defaultColor;
        scale = texture.Height / size.Y;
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

    private void calcHitbox()
    {
        Rectangle screen = ScreenManager.currentScreen;
        int x = Hitbox.X + screen.X;
        int y = Hitbox.Y + screen.Y;
        int w = Hitbox.Width; // * screen.Width/10;
        int h = Hitbox.Height; // * screen.Height/10;
        Hitbox = new Rectangle(x, y, w, h);

    }

    /// <summary>
    /// Zeichnet den Button auf den Bildschirm.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch)
    {

        spriteBatch.Draw(Texture,
            Hitbox,
            _currentColor);
/*
 *         spriteBatch.Draw(
            Texture, // The texture to draw
            Hitbox, // The position and size of the drawing on the screen
            null, // No source rectangle, draw the entire texture
            _currentColor, // The color of the sprite
            0f, // Rotation (in radians)
            Vector2.Zero, // Origin of rotation (center of the texture)
            scale, // Scaling factor
            SpriteEffects.None, // Sprite effects (e.g., flipping)
            0f // Layer depth (drawing order)
        );}
 */
    }
}