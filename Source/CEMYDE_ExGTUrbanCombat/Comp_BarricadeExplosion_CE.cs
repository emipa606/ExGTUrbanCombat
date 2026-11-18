using CombatExtended;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[StaticConstructorOnStartup]
public class Comp_BarricadeExplosion_CE : ThingComp
{
    private CompProperties_BarricadeExplosion_CE Props => props as CompProperties_BarricadeExplosion_CE;

    public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
    {
        base.PostPostApplyDamage(dinfo, totalDamageDealt);
        if (parent.HitPoints > 0)
        {
            return;
        }

        var position = parent.Position;
        Map map = null;
        if (dinfo.Instigator != null)
        {
            map = dinfo.Instigator.Map;
        }

        map ??= Find.CurrentMap;

        for (var i = 1; i < Props.ExplosiveRange_Max; i += Props.ExplosiveRange_Num)
        {
            if (parent.Rotation == Rot4.North)
            {
                var intVec = position + new IntVec3(0, 0, i);
                GenExplosionCE.DoExplosion(intVec, map, Props.explosiveRadius, Props.explosiveDamageType, parent,
                    Props.damageAmountBase, Props.armorPenetrationBase, Props.explosionSound, null,
                    null, null, Props.postExplosionSpawnThingDef, Props.postExplosionSpawnChance,
                    Props.postExplosionSpawnThingCount, Props.postExplosionGasType, null, 0,
                    Props.applyDamageToExplosionCellsNeighbors, Props.preExplosionSpawnThingDef,
                    Props.preExplosionSpawnChance, Props.preExplosionSpawnThingCount, Props.chanceToStartFire,
                    Props.damageFalloff, null, null, null, Props.doVisualEffects,
                    Props.propagationSpeed);
            }
            else if (parent.Rotation == Rot4.South)
            {
                var intVec2 = position + new IntVec3(0, 0, -i);
                GenExplosionCE.DoExplosion(intVec2, map, Props.explosiveRadius, Props.explosiveDamageType,
                    parent, Props.damageAmountBase, Props.armorPenetrationBase, Props.explosionSound,
                    null, null, null, Props.postExplosionSpawnThingDef,
                    Props.postExplosionSpawnChance, Props.postExplosionSpawnThingCount, Props.postExplosionGasType,
                    null, 0,
                    Props.applyDamageToExplosionCellsNeighbors, Props.preExplosionSpawnThingDef,
                    Props.preExplosionSpawnChance, Props.preExplosionSpawnThingCount, Props.chanceToStartFire,
                    Props.damageFalloff, null, null, null, Props.doVisualEffects,
                    Props.propagationSpeed);
            }
            else if (parent.Rotation == Rot4.East)
            {
                var intVec3 = position + new IntVec3(i, 0, 0);
                GenExplosionCE.DoExplosion(intVec3, map, Props.explosiveRadius, Props.explosiveDamageType,
                    parent, Props.damageAmountBase, Props.armorPenetrationBase, Props.explosionSound,
                    null, null, null, Props.postExplosionSpawnThingDef,
                    Props.postExplosionSpawnChance, Props.postExplosionSpawnThingCount, Props.postExplosionGasType,
                    null, 0,
                    Props.applyDamageToExplosionCellsNeighbors, Props.preExplosionSpawnThingDef,
                    Props.preExplosionSpawnChance, Props.preExplosionSpawnThingCount, Props.chanceToStartFire,
                    Props.damageFalloff, null, null, null, Props.doVisualEffects,
                    Props.propagationSpeed);
            }
            else if (parent.Rotation == Rot4.West)
            {
                var intVec4 = position + new IntVec3(-i, 0, 0);
                GenExplosionCE.DoExplosion(intVec4, map, Props.explosiveRadius, Props.explosiveDamageType,
                    parent, Props.damageAmountBase, Props.armorPenetrationBase, Props.explosionSound,
                    null, null, null, Props.postExplosionSpawnThingDef,
                    Props.postExplosionSpawnChance, Props.postExplosionSpawnThingCount, Props.postExplosionGasType,
                    null, 0,
                    Props.applyDamageToExplosionCellsNeighbors, Props.preExplosionSpawnThingDef,
                    Props.preExplosionSpawnChance, Props.preExplosionSpawnThingCount, Props.chanceToStartFire,
                    Props.damageFalloff, null, null, null, Props.doVisualEffects,
                    Props.propagationSpeed);
            }
        }
    }
}