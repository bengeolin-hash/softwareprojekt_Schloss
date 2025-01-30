using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class World
{
    public Vector2 Position;  // Position of the world (not the player)

    private Vector2 _previousScreenCenter;

    public World(Vector2 position)
    {
        Position = position;

        _previousScreenCenter = Globals.Player.Position;
    }

    public void Update()
    {
        Vector2 currentScreenCenter = Globals.Player.Position;

        // If the screen size changed, adjust the world position
        if (currentScreenCenter != _previousScreenCenter)
        {
            Vector2 centerChange = currentScreenCenter - _previousScreenCenter;
            
            // Move the world in the opposite direction to keep the player centered
            Position -= centerChange;

            // Update stored screen center
            _previousScreenCenter = currentScreenCenter;
        }
    }
}