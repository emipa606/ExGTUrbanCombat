using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Verb_LaunchDemolitionBomb : Verb_LaunchProjectileStatic
{
    public override void DrawHighlight(LocalTargetInfo target)
    {
        var drawPos = CasterPawn.DrawPos;
        var centerVector = target.CenterVector3;
        var angle = (drawPos - centerVector).AngleFlat();
        //Log.Message(angle.ToString());
        var stoppingPower = verbProps.defaultProjectile.projectile.stoppingPower;
        var vector3_By_AngleFlat = MYDE_ModFront.GetVector3_By_AngleFlat(centerVector, stoppingPower, angle);
        GenExplosion.RenderPredictedAreaOfEffect(Caster.Position, verbProps.range, verbProps.explosionRadiusRingColor);
        GenExplosion.RenderPredictedAreaOfEffect(vector3_By_AngleFlat.ToIntVec3(),
            verbProps.defaultProjectile.projectile.explosionRadius, verbProps.explosionRadiusRingColor);
    }
}