using Verse;

namespace MYDE_ExGTUrbanCombat;

public class CompProperties_HemostaticStation : CompProperties
{
    public readonly int HealPawnTickMax = 30;

    public CompProperties_HemostaticStation()
    {
        compClass = typeof(Comp_HemostaticStation);
    }
}