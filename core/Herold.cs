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

    public Herold(Rectangle roomArea, int type, int level) : base(roomArea, type, level)
    {
        maxLifePoints = 150 * level;
        lifePoints = maxLifePoints;

        SpriteSheet = Globals.Content.Load<Texture2D>("enemyTroll");
        
        _speed = 2;
        _damage = 6;
        attackRange = 200; // Demon has a ranged attack
        attackCooldown = 0.25f;
    }

    public override void Update(TileManager tileManager, Rectangle roomRect)
    {        
        
        if (lifePoints <= 0)
        {
            IsDead = true;
            return;
        }
        
        // Ice Zauber
        if (IsFrozen)
        {
            _freezeTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_freezeTimer <= 0)
            {
                IsFrozen = false; // Unfreeze after timer ends
            }
            return; // Skip normal updates if frozen
        }
        
        // Feuer Zauber
        if (IsBurning)
        {
            _timeSinceLastDamage += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            _burnTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_timeSinceLastDamage >= _burnInterval)
            {
                lifePoints -= _burningDamage;
                Console.WriteLine("Burning");
                _timeSinceLastDamage = 0f;
            }

            if (_burnTimer <= 0)
            {
                IsBurning = false;
            }
        }
        
        
        base.Update();
        
        // Pathfinding
        if (framesPerMove-- < 0)
        {
            if ((_lwp - Globals.World.position).Length() > 25) _path = new List<Vector2>();
            framesPerMove = 2;
            if (_path == null)
            {
                int dx = (position.X < Globals.Player.position.X + Globals.World.position.X) ? _speed : -_speed;
                int dy = (position.Y < Globals.Player.position.Y + Globals.World.position.Y) ? _speed : -_speed;
                bool possible = moveIfPossible(dx, dy, Globals.World, tileManager);
                if (!possible) _path = new List<Vector2>();
            }
            else
            {
                if (_path.Count == 0)
                {
                    _path = new AStar(roomRect, getRealWorldBbox(), tileManager, this, Globals.Player)
                        .MakePath(Globals.Player.getWorldBBox().Location.ToVector2(), position);
                    _lwp = Globals.World.position;
                }
                if (_path == null) return;
                if (_path.Count == 0) return;
                Vector2 toMove = _path[0] - position;
                Vector2 step = Vector2.Normalize(toMove) * _speed;
                if (toMove.Length() < 0.5 || toMove.Length() < step.Length())
                {
                    step = toMove;
                    _path.RemoveAt(0);
                }
                bool possible = moveIfPossible((int)step.X, (int)step.Y, Globals.World, tileManager);
                if (!possible) _path = new List<Vector2>();
            }
        }
        
        //SpecificUpdate();

    }

    
    // Updates used for this Enemy only
    public void SpecificUpdate()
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