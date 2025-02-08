using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class IntroScene
{

        private string _textToDisplay = "Ein Text beispiel für das Intro von unserem Spiel!";
        private string _displayedText = "";
        private float _typingSpeed = 0.01f; // Je weniger desto schneller
        private float _timer;
        private int _currentIndex = 0;
        private bool _textFullyDisplayed = false;

        public IntroScene()
        {
            Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.INTRO)
            {
                _textToDisplay = "Ein Text beispiel für das Intro von unserem Spiel"; // Text für den Vorspann
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            }

            if (Globals.CurrentlyActiveScene.activeScene == Scenes.OUTRO)
            {
                _textToDisplay = "Ein Text beispiel für das Outro von unserem Spiel"; // Text für den Vorspann
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            }
        }
        
        public void Update()
        {
            // Update the typing animation
            if (!_textFullyDisplayed)
            {
                _timer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

                if (_timer >= _typingSpeed)
                {
                    _timer = 0f;
                    if (_currentIndex < _textToDisplay.Length)
                    {
                        _displayedText += _textToDisplay[_currentIndex];
                        _currentIndex++;
                    }
                    else
                    {
                        _textFullyDisplayed = true;
                    }
                }
            }

            // Check for spacebar press to change the scene
            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                if  (Globals.CurrentlyActiveScene.activeScene == Scenes.INTRO) Game1.CreatingGame();
                if (Globals.CurrentlyActiveScene.activeScene == Scenes.OUTRO)
                    Globals.CurrentlyActiveScene.activeScene = Scenes.GAMEWON;
            }
        }

        public void Draw()
        {
            Globals.SpriteBatch.DrawString(Globals.fontSmall, _displayedText, new Vector2(100, 100), Color.White);
            Globals.SpriteBatch.DrawString(Globals.fontSmall, "Leertaste drücken um fortzusetzen", new Vector2(100, Globals.Graphics.GraphicsDevice.Viewport.Height - 40), Color.White);
        }
    }