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
        switch (num)
        {
            case >= 0f and < 45f:
                rot = Rot4.South;
                break;
            case >= 45f and < 90f:
            case >= 90f and < 135f:
                rot = Rot4.West;
                break;
            case >= 135f and < 180f:
            case >= 180f and < 225f:
                rot = Rot4.North;
                break;
            case >= 225f and < 270f:
            case >= 270f and < 315f:
                rot = Rot4.East;
                break;
            case >= 315f and < 360f:
                rot = Rot4.South;
                break;
        }

        var newThing = ThingMaker.MakeThing(MYDE_ThingDefOf.ST_Barricade);
        GenSpawn.Spawn(newThing, Position, Map, rot).SetFaction(Faction.OfPlayer);
        Destroy();
    }
}