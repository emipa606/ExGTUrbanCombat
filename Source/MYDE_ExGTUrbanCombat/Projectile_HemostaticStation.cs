using RimWorld;
using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Projectile_HemostaticStation : Projectile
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
        var newThing = ThingMaker.MakeThing(MYDE_ThingDefOf.ST_HemostaticStationActive);
        GenSpawn.Spawn(newThing, Position, Map).SetFaction(Faction.OfPlayer);
        Destroy();
    }
}