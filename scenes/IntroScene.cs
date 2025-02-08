using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class IntroScene
{

        private string _textToDisplay = "Du bist eine mutige Ritterin und hast \n" +
                                        "in der letzten Schlacht heldenhaft Schulter\n" +
                                        "an Schulter mit deinen Bruder gekämpft.\n" +
                                        "Doch dann wurde dieser von einer \n" +
                                        "bösen Zauberin entführt!\n" +
                                        "Nun liegt es an dir ihn zu befreien. \n" +
                                        "Du hast dich auf den Weg zum Schloss \n" +
                                        "der Zauberin gemacht und musst dich \n" +
                                        "durch das Schloss kämpfen um zu deinem \n" +
                                        "Bruder zu kommen. Um in die nächsten Etagen \n" +
                                        "zu kommen musst du in jeder Etage 4 Schlüssel\n" +
                                        "sammeln, die das Tor für das nächste Stockwerk öffnen. \n" +
                                        "Doch du bist nicht allein...";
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
                _textToDisplay = "Sammle Schlüssel in den Räumen und überlebe."; // Text für den Vorspann
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
            }

            if (Globals.CurrentlyActiveScene.activeScene == Scenes.OUTRO)
            {
                _textToDisplay = "Vielen Dank fürs Spielen!"; // Text für das Ende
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
            Globals.SpriteBatch.DrawString(Globals.fontSmall, _displayedText, new Vector2(ScreenManager.currentScreen.X +ScreenManager.Pos1.X, ScreenManager.currentScreen.Y +ScreenManager.Pos1.Y), Color.White);
            Globals.SpriteBatch.DrawString(Globals.fontSmall, "Leertaste drücken um fortzusetzen", new Vector2(100, Globals.Graphics.GraphicsDevice.Viewport.Height - 40), Color.White);
        }
    }