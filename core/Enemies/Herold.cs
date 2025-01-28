using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Herold : Enemy
{
    private float _teleportCooldown;     // Time between Teleports
    private float _teleportTimer;

    private float _rangedAttackCooldown;
    private float _rangedAttackTimer;

    public Herold(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
        FrameColumns = 8;
        FrameRate = 0.1f;
        MaxLifePoints = 150 * Globals.Level;
        _speed = 2;
        _damage = 6;
        attackRange = 200; // Demon has a ranged attack
        attackCooldown = 0.25f;
        
        Initialize();
    }

    public override void Update()
    {        
        base.Update();
        
        // Update timers
        _teleportTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
        _rangedAttackTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
        
        // Teleport if the Cooldown is over
        if (_teleportTimer >= _teleportCooldown)
        {
            //..
        }
        
        // Perform ranged attack if the cooldown is over and the player is within range.
        if (_rangedAttackTimer >= _rangedAttackCooldown)
        {
            //..
        }
    }
    
}