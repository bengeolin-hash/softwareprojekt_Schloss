using System;
using System.Data;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class ChangeControlsScene
{
    private SpriteFont _font;
    private bool isWaitingForInput = false;
    private string clickedBindingKey = null;
    
    public ChangeControlsScene()
    {
        _font = Globals.CurrentFont;

    }
    
    public void Draw()
    {
        int count = 0;
        int letterHeight = (int)_font.MeasureString("A").Y;
        foreach (var binding in InputHandler.KeyBindings)
        {
            count++;

            Vector2 position = new Vector2(ScreenManager.currentScreen.X + ScreenManager.Pos1.X, count * letterHeight);
            string text = $"{binding.Key}: {binding.Value}";

            // Draw the text
            Globals.SpriteBatch.DrawString(_font, text, position, Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            // Check if the mouse is hovering over the text
            if (IsMouseOverText(position, _font.MeasureString(text)))
            {
                // Optionally, change text color when hovered
                Globals.SpriteBatch.DrawString(_font, text, position, Color.Yellow, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
            }

        }
        
        if (isWaitingForInput)
        {
            // Optionally, display some message to the user while waiting for input
            Globals.SpriteBatch.DrawString(_font, "Press a key to bind...", new Vector2(ScreenManager.Pos1.X, ScreenManager.Pos9.Y+ letterHeight), Color.Red, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
        }
    }

    public bool IsMouseOverText(Vector2 position, Vector2 textSize)
    {
        var mouseState = Mouse.GetState();

        // Check if the mouse is inside the bounds of the text
        return mouseState.X >= position.X && mouseState.X <= position.X + textSize.X &&
               mouseState.Y >= position.Y && mouseState.Y <= position.Y + textSize.Y;
    }

    public void Update()
    {
        _font = Globals.CurrentFont;

        var mouseState = Mouse.GetState();
    
        if (isWaitingForInput)
        {
            // If waiting for input, check for key press
            KeyboardState keyboardState = Keyboard.GetState();
        
            // If a key is pressed, update the key binding and return to the normal state
            if (keyboardState.GetPressedKeys().Length > 0)
            {
                var newKey = keyboardState.GetPressedKeys()[0]; // Get the first key pressed

                // Update the binding in the dictionary
                if (InputHandler.KeyBindings.ContainsKey(clickedBindingKey))
                {
                    InputHandler.KeyBindings[clickedBindingKey] = newKey; // Update the binding with the new key
                    Globals.SaveOptionData();
                    Globals.InGameScene.UpdateSpeechBubble();
                }

                isWaitingForInput = false; // Stop waiting for input
                Console.WriteLine($"New key for {clickedBindingKey}: {newKey}");
            }
        }
        else
        {
            // Check for mouse click (left button)
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                int y = 100;
                foreach (var binding in InputHandler.KeyBindings)
                {
                    Vector2 position = new Vector2(100, y);
                    string text = $"{binding.Key}: {binding.Value}";

                    // Check if the mouse is clicked on this text
                    if (IsMouseOverText(position, _font.MeasureString(text)))
                    {
                        // Set the clicked binding and enter waiting state
                        clickedBindingKey = binding.Key;
                        isWaitingForInput = true;
                        Console.WriteLine($"Waiting for input to bind: {binding.Key}");
                    }

                    y += 20;
                }
            }
        }
    }

    public void HandleTextClick()
    {
        // Handle the action when the text is clicked, for example:
        Console.WriteLine($"Clicked on");
    }
}