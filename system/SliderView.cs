using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Point = System.Drawing.Point;
using Rectangle = System.Drawing.Rectangle;

namespace Schloss;

public class SliderView
{
    private Texture2D _sliderBarTexture;
    private Texture2D _sliderHandleTexture;

    private Rectangle _sliderBarRect;
    private Rectangle _sliderHandleRect;

    public bool IsDragging = false;
    private int _minSliderX, _maxSliderX;
    public float SliderValue; // Initialer Wert, 50% Lautstärke

    private ContentManager _content;
    private GraphicsDeviceManager _graphics;
    
    public Vector2 SliderPosition;

    public SliderView(ContentManager content, GraphicsDeviceManager graphic, Vector2 sliderPosition, int initialSliderValue)
    {
        _content = content;
        _graphics = graphic;

        SliderPosition = sliderPosition;
        SliderValue = initialSliderValue;
        
        
        LoadContent();
    }
    
    private void LoadContent()
    {
        // Create the slider bar (300x20, gray)
        _sliderBarTexture = CreateTexture(200, 20, Color.Gray);

        // Create the slider handle (20x40, red)
        _sliderHandleTexture = CreateTexture(20, 20, Color.Red);

        // Set the positions of the slider components
        _sliderBarRect = new Rectangle((int)SliderPosition.X, (int)SliderPosition.Y, 200, 20); // x, y, width, height
        _minSliderX = (int)SliderPosition.X;
        _maxSliderX = _minSliderX + _sliderBarRect.Width - _sliderHandleRect.Width;

        // Calculate the handle's initial X position based on the initial slider value
        int initialHandleX = _minSliderX + (int)((SliderValue / 100f) * (_maxSliderX - _minSliderX));
        _sliderHandleRect = new Rectangle(initialHandleX, (int)SliderPosition.Y, 20, 20); // x, y, width, height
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
            if (!IsDragging && _sliderHandleRect.Contains(mousePosition))
            {
                IsDragging = true;
            }

            // Bewege den Slider, wenn er gezogen wird
            if (IsDragging)
            {
                _sliderHandleRect.X = Math.Clamp(mouseState.X - _sliderHandleRect.Width / 2, _minSliderX, _maxSliderX);
                
                // Berechne den Slider-Wert (z.B. Lautstärke von 0 bis 100)
                SliderValue = (int)(((_sliderHandleRect.X - _minSliderX) / (float)(_maxSliderX - _minSliderX)) * 100);
            }
        }
        else
        {
            IsDragging = false;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sliderBarTexture, new Vector2(_sliderBarRect.X, _sliderBarRect.Y), Color.White);
        spriteBatch.Draw(_sliderHandleTexture, new Vector2(_sliderHandleRect.X, _sliderHandleRect.Y), Color.White);
    }
}