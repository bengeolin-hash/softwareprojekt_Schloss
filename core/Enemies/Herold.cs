using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Schloss;

public class Herold : Enemy
{
    private float _teleportCooldown;     // Time between Teleports
    private float _teleportTimer;

    private float _rangedAttackCooldown;
    private float _rangedAttackTimer = 0f;

    public Herold(Rectangle roomArea) : base(roomArea)
    {
        LifePoints = MaxLifePoints;

        SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
        MaxLifePoints = 150 * Globals.Level;
        _speed = 2;
        _damage = 6;
        attackRange = 200; // Demon has a ranged attack
        attackCooldown = 0.25f;
    }

    public override void Update()
    {        
        base.Update();
        SpecificUpdate();
    }

    
    // Updates used for this Enemy only
    private void SpecificUpdate()
    {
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