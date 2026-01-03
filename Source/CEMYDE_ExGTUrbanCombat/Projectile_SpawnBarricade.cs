using RimWorld;
using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Projectile_SpawnBarricade : Projectile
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
    }

    protected virtual void Explode()
    {
        var vector = origin;
        var vector2 = destination;
        var num = (vector - vector2).AngleFlat();
        var rot = Rot4.North;
        if (num is >= 0f and < 45f)
        {
            rot = Rot4.South;
        }
        else if (num is >= 45f and < 90f)
        {
            rot = Rot4.West;
        }

        if (num is >= 90f and < 135f)
        {
            rot = Rot4.West;
        }

        if (num is >= 135f and < 180f)
        {
            rot = Rot4.North;
        }

        if (num is >= 180f and < 225f)
        {
            rot = Rot4.North;
        }

        if (num is >= 225f and < 270f)
        {
            rot = Rot4.East;
        }

        if (num is >= 270f and < 315f)
        {
            rot = Rot4.East;
        }

        if (num is >= 315f and < 360f)
        {
            rot = Rot4.South;
        }

        var thing = ThingMaker.MakeThing(MYDE_ThingDefOf.ST_Barricade);
        GenSpawn.Spawn(thing, Position, Map, rot).SetFaction(Faction.OfPlayer);
        Destroy();
    }
}