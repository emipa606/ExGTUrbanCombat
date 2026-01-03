using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MYDE_ExGTUrbanCombat;

public class Verb_LaunchHemostaticStation : Verb_LaunchProjectileStatic
{
    protected override bool TryCastShot()
    {
        var comp = EquipmentSource.GetComp<CompApparelReloadable>();
        if (comp.RemainingCharges < 10)
        {
            return false;
        }

        for (var i = 0; i < 10; i++)
        {
            comp.UsedOnce();
        }

        return base.TryCastShot();
    }

    public override void DrawHighlight(LocalTargetInfo target)
    {
        GenExplosion.RenderPredictedAreaOfEffect(Caster.Position, verbProps.range, verbProps.explosionRadiusRingColor);
        var list = new List<IntVec3>();
        var num = 6;
        for (var i = -num; i <= num; i++)
        {
            for (var j = -num; j <= num; j++)
            {
                var item = target.Cell + new IntVec3(i, 0, j);
                list.Add(item);
            }
        }

        GenDraw.DrawFieldEdges(list);
    }
}