using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// importiert um 'List'-Klasse nutzen zu können
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class AchievementsScene
{
    private GraphicsDeviceManager _graphics;
    private GraphicUtils _graphicUtils;
    
    private Texture2D _AchievementsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    public void Update()
    {
        // ...
    }
    
    public AchievementsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _graphicUtils = new GraphicUtils(graphics);
        
        
        _AchievementsMenuBackgroundTexture = content.Load<Texture2D>("AchievementsMenu_Background");
        // Hintergrundbild über gesamtes Fenster strecken
        _stretchBackgroundBy = _graphicUtils.StretchBackgroundBy(_AchievementsMenuBackgroundTexture);

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_AchievementsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
    }
}