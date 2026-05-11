using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Projectile_DemolitionBomb_CE : Projectile
{
    private int ticksToDetonation;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ticksToDetonation, "ticksToDetonation");
    }

    protected override void Tick()
    {
        base.Tick();
        if (ticksToDetonation <= 0)
        {
            return;
        }

        ticksToDetonation--;
        if (ticksToDetonation <= 0)
        {
            Explode();
        }
    }

    protected override void Impact(Thing hitThing, bool blockedByShield = false)
    {
        if (blockedByShield || def.projectile.explosionDelay == 0)
        {
            Explode();
            return;
        }

        landed = true;
        ticksToDetonation = def.projectile.explosionDelay;
        GenExplosion.NotifyNearbyPawnsOfDangerousExplosive(this, def.projectile.damageDef, launcher.Faction, launcher);
    }

    protected virtual void Explode()
    {
        var map = Map;
        Destroy();
        if (def.projectile.explosionEffect != null)
        {
            var effecter = def.projectile.explosionEffect.Spawn();
            effecter.Trigger(new TargetInfo(Position, map), new TargetInfo(Position, map));
            effecter.Cleanup();
        }

        var drawPos = launcher.DrawPos;
        var vector = Position.ToVector3Shifted();
        var angle = (drawPos - vector).AngleFlat();
        var range = def.projectile.stoppingPower;
        var vector3_By_AngleFlat = MYDE_ModFront.GetVector3_By_AngleFlat(vector, range, angle);
        vector3_By_AngleFlat.ToIntVec3();
    }
}