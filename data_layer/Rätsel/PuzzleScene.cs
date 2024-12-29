using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;


namespace Schloss.data_layer;

public class PuzzleScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _PuzzleBackgroundTexture;
    private float _stretchBackgroundBy = 1;

    public void Update()
    {
        //..
    }

    public PuzzleScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        _PuzzleBackgroundTexture = content.Load<Texture2D>("PuzzleSceneBackground");
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_PuzzleBackgroundTexture, new Vector2(0, 0), Color.White);
        
    }
}

