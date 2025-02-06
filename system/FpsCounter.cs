using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Schloss;

namespace Schloss
{
    public class SimpleFps
    {
        private double frames = 0;
        private double updates = 0;
        private double elapsed = 0;
        private double last = 0;
        private double now = 0;
        public double msgFrequency = 1.0f; 
        public string msg = "";

        /// <summary>
        /// The msgFrequency here is the reporting time to update the message.
        /// </summary>
        public void Update()
        {
            now = Globals.GameTime.TotalGameTime.TotalSeconds;
            elapsed = (double)(now - last);
            if (elapsed > msgFrequency)
            {
                msg = " Fps: " + (frames / elapsed);
                //Console.WriteLine(msg);
                elapsed = 0;
                frames = 0;
                updates = 0;
                last = now;
            }
            updates++;
        }

        public void DrawFps(Vector2 fpsDisplayPosition)
        {
            Globals.SpriteBatch.DrawString(Globals.fontSmall, msg, fpsDisplayPosition, Color.White);
            frames++;
        }
    }
}