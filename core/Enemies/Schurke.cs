using System;
using System.Collections.Generic;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Schurke : Enemy
{
    private bool Exploded;

    public Schurke(Rectangle roomArea) : base(roomArea)
    {
        Exploded = false;
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDemon");

        MaxLifePoints = 150 * Globals.Level;
        Speed = 2;
        Damage = 10;
        AttackRange = 10;   // Damage in this radius
        
        LifePoints = MaxLifePoints;
        Initialize();
    }

    public override void Update()
    {
        base.Update();
        
        if (LifePoints <= 0 && Globals.TileManager.checkCollision(this.CurrentBbox, Globals.Player))
        {
            Exploded = true;
        }
    }

    public override void Draw()
    {
        if (Exploded)
        {
            //
        }
        else
        {
            base.Draw();
        }
    }
}