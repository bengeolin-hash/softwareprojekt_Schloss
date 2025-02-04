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
    public float SliderValue;
    public Vector2 SliderPosition;

    public SliderView(Vector2 sliderPosition, int initialSliderValue)
    {
        SliderPosition = sliderPosition;
        SliderValue = initialSliderValue;
        
        ScaleSlider(sliderPosition);
    }
    
    public void ScaleSlider(Vector2 newPosition)
    {
        SliderPosition = newPosition;
        float scale = ScreenManager.scaleFactor;

        _sliderBarTexture = CreateTexture((int)(200 * scale), (int)(20 * scale), Color.Gray);
        _sliderHandleTexture = CreateTexture((int)(20 * scale), (int)(20 * scale), Color.Red);

        _sliderBarRect = new Rectangle((int)SliderPosition.X, (int)SliderPosition.Y, (int)(200 * scale), (int)(20 * scale));
        _minSliderX = (int)SliderPosition.X;
        _maxSliderX = _minSliderX + _sliderBarRect.Width - (int)(20 * scale);

        int initialHandleX = _minSliderX + (int)((SliderValue / 100f) * (_maxSliderX - _minSliderX));
        _sliderHandleRect = new Rectangle(initialHandleX, (int)SliderPosition.Y, (int)(20 * scale), (int)(20 * scale));
    }
    public void SetSliderTo(float value)
    {
        SliderValue = Math.Clamp(value, 0, 100); // Sicherstellen, dass der Wert zwischen 0 und 100 liegt
        _sliderHandleRect.X = _minSliderX + (int)((SliderValue / 100f) * (_maxSliderX - _minSliderX));
    }


    private Texture2D CreateTexture(int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(Globals.Graphics.GraphicsDevice, width, height);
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
            if (!IsDragging && _sliderHandleRect.Contains(mousePosition))
            {
                IsDragging = true;
            }

            if (IsDragging)
            {
                _sliderHandleRect.X = Math.Clamp(mouseState.X - _sliderHandleRect.Width / 2, _minSliderX, _maxSliderX);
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
