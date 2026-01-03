using Verse;

namespace MYDE_ExGTUrbanCombat;

public class CompProperties_BarricadeExplosion_CE : CompProperties
{
    public readonly float armorPenetrationBase = -1f;

    public readonly int damageAmountBase = -1;

    public readonly bool doVisualEffects = true;

    public readonly float explosiveRadius = 1.9f;

    public readonly int ExplosiveRange_Max = 9;
    public readonly int ExplosiveRange_Num = 2;

    public readonly int postExplosionSpawnThingCount = 1;

    public readonly int preExplosionSpawnThingCount = 1;

    public readonly float propagationSpeed = 1f;

    public bool applyDamageToExplosionCellsNeighbors;

    public float chanceToStartFire;

    public bool damageFalloff;

    public bool explodeOnKilled;

    public SoundDef explosionSound;

    public DamageDef explosiveDamageType;

    public GasType? postExplosionGasType;

    public float postExplosionSpawnChance;

    public ThingDef postExplosionSpawnThingDef;

    public float preExplosionSpawnChance;

    public ThingDef preExplosionSpawnThingDef;

    public CompProperties_BarricadeExplosion_CE()
    {
        compClass = typeof(Comp_BarricadeExplosion_CE);
    }
}