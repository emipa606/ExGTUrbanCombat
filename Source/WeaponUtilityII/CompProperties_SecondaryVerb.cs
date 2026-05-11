using Verse;

namespace WeaponUtilityII;

internal class CompProperties_SecondaryVerb : CompProperties
{
    public readonly string description = "";

    public readonly string mainCommandIcon = "UI/Buttons/Reload";

    public readonly string mainWeaponLabel = "";

    public readonly string secondaryCommandIcon = "UI/Buttons/Reload";

    public readonly string secondaryWeaponLabel = "";
    public readonly VerbProperties verbProps = new();

    public CompProperties_SecondaryVerb()
    {
        compClass = typeof(CompSecondaryVerb);
    }
}