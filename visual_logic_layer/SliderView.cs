using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Point = System.Drawing.Point;
using Rectangle = System.Drawing.Rectangle;

namespace Schloss.visual_logic_layer;

public class SliderView
{
    private Texture2D sliderBarTexture;
    private Texture2D sliderHandleTexture;

    private Rectangle sliderBarRect;
    private Rectangle sliderHandleRect;

    public bool isDragging = false;
    private int minSliderX, maxSliderX;
    public float sliderValue; // Initialer Wert, 50% Lautstärke

    private ContentManager _content;
    private GraphicsDeviceManager _graphics;
    
    public Vector2 Position;

    public SliderView(ContentManager content, GraphicsDeviceManager graphic, Vector2 position, int initialSliderValue)
    {
        _content = content;
        _graphics = graphic;

        Position = position;
        sliderValue = initialSliderValue;
        
        
        LoadContent();
    }
    
    private void LoadContent()
    {
        // Erstelle Slider-Leiste (300x20, Grau)
        sliderBarTexture = CreateTexture(200, 20, Color.Gray);

        // Erstelle Slider-Griff (20x40, Rot)
        sliderHandleTexture = CreateTexture(20, 20, Color.Red);

        // Setze die Position der Slider-Komponenten
        sliderBarRect = new Rectangle((int)Position.X, (int)Position.Y, 200, 20); // x, y, Breite, Höhe
        sliderHandleRect = new Rectangle((int)(Position.X + 150), (int)Position.Y, 20, 20); // x, y, Breite, Höhe

        // Setze Grenzen des Handles
        minSliderX = sliderBarRect.X;
        maxSliderX = sliderBarRect.X + sliderBarRect.Width - sliderHandleRect.Width;
    }
    
    private Texture2D CreateTexture(int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(_graphics.GraphicsDevice, width, height);
        Color[] data = new Color[width * height];
        for (int i = 0; i < data.Length; ++i) data[i] = color;
        texture.SetData(data);
        return texture;
    }
    
    public void Update(MouseState mouseState)
    {
        var mousePosition = new Point(mouseState.X, mouseState.Y);

        if (mouseState.LeftButton == ButtonState.Pressed)
        {
            // Start Dragging, wenn die Maus den Griff berührt
            if (!isDragging && sliderHandleRect.Contains(mousePosition))
            {
                isDragging = true;
            }

            // Bewege den Slider, wenn er gezogen wird
            if (isDragging)
            {
                sliderHandleRect.X = Math.Clamp(mouseState.X - sliderHandleRect.Width / 2, minSliderX, maxSliderX);
                
                // Berechne den Slider-Wert (z.B. Lautstärke von 0 bis 100)
                sliderValue = (int)(((sliderHandleRect.X - minSliderX) / (float)(maxSliderX - minSliderX)) * 100);
            }
        }
        else
        {
            isDragging = false;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(sliderBarTexture, new Vector2(sliderBarRect.X, sliderBarRect.Y), Color.White);
        spriteBatch.Draw(sliderHandleTexture, new Vector2(sliderHandleRect.X, sliderHandleRect.Y), Color.White);
    }
}