using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss
{
    public class Player
    {
        private Texture2D spriteSheet;
        private int frameWidth;
        private int frameHeight;
        private int currentFrame;           // aktueller Frame
        private double timeCounter;         // Zeit für den Frame wechsel
        private double frameRate = 0.1;     // Sekunden pro Frame (z.B 0.1s für 10 fps)
        private int totalFrames;            // gesamtzahl der Frames im Sprite Sheet
        private float scale;                // skalierung

        public Player(Texture2D spriteSheet, int frameColumns, int frameRows)
        {
            this.spriteSheet = spriteSheet;
            this.frameWidth = spriteSheet.Width / frameColumns;
            this.frameHeight = spriteSheet.Height / frameRows;
            this.totalFrames = frameColumns * frameRows;

            // skalierung
            scale = 5f;
        }
        public void Update(GameTime gameTime)
        {
            // Zeit für das nächste Frame-Update berechnen
            timeCounter += gameTime.ElapsedGameTime.TotalSeconds;
            if (timeCounter > frameRate)
            {
                currentFrame++;             // nächster Frame
                timeCounter -= frameRate;   // Zeit zurücksetzen

                if (currentFrame >= totalFrames)    // Zurück zum Anfang wenn Frames durch sind
                    currentFrame = 0;
            }
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 playerPosition)
        {
            int columns = spriteSheet.Width / frameWidth;
            int row = currentFrame / columns;
            int column = currentFrame % columns;

            // bereich für aktuellen Frame berechnen
            Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);

            // Spieler-Sprite zeichnen
            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointWrap, null, null);

            spriteBatch.Draw(spriteSheet,
                        playerPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        scale,
                        SpriteEffects.None,
                        0f);

            spriteBatch.End();
        }
    }
}
