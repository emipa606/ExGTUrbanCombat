using Verse;

namespace MYDE_ExGTUrbanCombat;

public class CompProperties_SpawnBarricade : CompProperties
{
    public readonly int ColdDownMax = 120000;

    public readonly float Range = 1f;

    public string Desc;
    public string Label;

    public ThingDef SpawnThingDef;

    public string UI_Finish_Patch;

    public string UI_UnFinish_Patch;

    public CompProperties_SpawnBarricade()
    {
        compClass = typeof(Comp_SpawnBarricade);
    }
}