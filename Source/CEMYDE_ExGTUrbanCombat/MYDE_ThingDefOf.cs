using RimWorld;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[DefOf]
public static class MYDE_ThingDefOf
{
    public static ThingDef ST_Barricade;

    public static ThingDef MYDE_Turret_MicroTurret;

    public static ThingDef MYDE_Gun_MicroTurretTop;

    public static DamageDef MYDE_Damage_CheckExplosion;

    public static ThingDef ST_HemostaticStationActive;

    static MYDE_ThingDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(MYDE_ThingDefOf));
    }
}