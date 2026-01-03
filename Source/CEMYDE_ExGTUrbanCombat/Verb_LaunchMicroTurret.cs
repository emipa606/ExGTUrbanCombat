using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Verb_LaunchMicroTurret : Verb_LaunchProjectileStatic
{
    public override void DrawHighlight(LocalTargetInfo target)
    {
        GenExplosion.RenderPredictedAreaOfEffect(Caster.Position, verbProps.range, verbProps.explosionRadiusRingColor);
        GenExplosion.RenderPredictedAreaOfEffect(target.Cell, 28.9f, verbProps.explosionRadiusRingColor);
    }
}