using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Projectile_DemolitionBomb : Projectile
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

        var position = Position;
        var map2 = map;
        var explosionRadius = def.projectile.explosionRadius;
        var damageDef = def.projectile.damageDef;
        var thing = launcher;
        var damageAmount = DamageAmount;
        var armorPenetration = ArmorPenetration;
        var soundExplode = def.projectile.soundExplode;
        var thingDef = equipmentDef;
        var thingDef2 = def;
        var thing2 = intendedTarget.Thing;
        var postExplosionSpawnThingDef = def.projectile.postExplosionSpawnThingDef;
        var postExplosionSpawnThingDefWater = def.projectile.postExplosionSpawnThingDefWater;
        var postExplosionSpawnChance = def.projectile.postExplosionSpawnChance;
        var postExplosionSpawnThingCount = def.projectile.postExplosionSpawnThingCount;
        var postExplosionGasType = def.projectile.postExplosionGasType;
        var preExplosionSpawnThingDef = def.projectile.preExplosionSpawnThingDef;
        var preExplosionSpawnChance = def.projectile.preExplosionSpawnChance;
        var preExplosionSpawnThingCount = def.projectile.preExplosionSpawnThingCount;
        var drawPos = launcher.DrawPos;
        var vector = Position.ToVector3Shifted();
        var angle = (drawPos - vector).AngleFlat();
        var range = def.projectile.stoppingPower;
        var vector3_By_AngleFlat = MYDE_ModFront.GetVector3_By_AngleFlat(vector, range, angle);
        var intVec = vector3_By_AngleFlat.ToIntVec3();
        GenExplosion.DoExplosion(intVec, map2, explosionRadius, damageDef, thing, damageAmount, armorPenetration,
            soundExplode, thingDef, thingDef2, thing2, postExplosionSpawnThingDef, postExplosionSpawnChance,
            postExplosionSpawnThingCount, postExplosionGasType, null, 0,
            def.projectile.applyDamageToExplosionCellsNeighbors,
            preExplosionSpawnThingDef, preExplosionSpawnChance, preExplosionSpawnThingCount,
            def.projectile.explosionChanceToStartFire, def.projectile.explosionDamageFalloff,
            origin.AngleToFlat(destination), null, null, true,
            def.projectile.damageDef.expolosionPropagationSpeed, 0f, true, postExplosionSpawnThingDefWater,
            def.projectile.screenShakeFactor);
    }
}