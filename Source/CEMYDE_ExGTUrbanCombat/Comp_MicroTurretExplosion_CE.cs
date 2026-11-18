using CombatExtended;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[StaticConstructorOnStartup]
public class Comp_MicroTurretExplosion_CE : ThingComp
{
    private int ExplosionDelayTick;

    private CompProperties_MicroTurretExplosion_CE Props => props as CompProperties_MicroTurretExplosion_CE;

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref ExplosionDelayTick, "ExplosionDelayTick");
    }

    public override string CompInspectStringExtra()
    {
        return
            $"{Props.ExplosionLabel}：{(Props.ExplosionDelayTickMax - ExplosionDelayTick).ToStringSecondsFromTicks()}";
    }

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

        GenExplosionCE.DoExplosion(position, map, Props.explosiveRadius, Props.explosiveDamageType, parent,
            Props.damageAmountBase, Props.armorPenetrationBase, Props.explosionSound, null,
            null, null, Props.postExplosionSpawnThingDef, Props.postExplosionSpawnChance,
            Props.postExplosionSpawnThingCount, Props.postExplosionGasType, null, 0,
            Props.applyDamageToExplosionCellsNeighbors, Props.preExplosionSpawnThingDef,
            Props.preExplosionSpawnChance, Props.preExplosionSpawnThingCount, Props.chanceToStartFire,
            Props.damageFalloff, null, null, null, Props.doVisualEffects,
            Props.propagationSpeed);
    }

    public override void CompTick()
    {
        base.CompTick();
        ExplosionDelayTick++;
        if (ExplosionDelayTick < Props.ExplosionDelayTickMax)
        {
            return;
        }

        ExplosionDelayTick = 0;
        var dinfo = new DamageInfo(MYDE_ThingDefOf.MYDE_Damage_CheckExplosion, parent.HitPoints);
        parent.TakeDamage(dinfo);
    }
}