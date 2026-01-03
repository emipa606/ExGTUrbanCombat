using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[StaticConstructorOnStartup]
public class Comp_HemostaticStation : ThingComp
{
    public readonly int GetPawnTickMax = 60;
    public int GetPawnTick;

    public int HealPawnTick;

    public Pawn TargetPawn_A;

    public Pawn TargetPawn_B;

    public CompProperties_HemostaticStation Props => props as CompProperties_HemostaticStation;

    public override void CompTick()
    {
        base.CompTick();
        GetPawnTick++;
        if (GetPawnTick >= GetPawnTickMax)
        {
            GetPawnTick = 0;
            if (TargetPawn_A == null || TargetPawn_B == null)
            {
                var map = parent.Map;
                var list = new List<Thing>();
                var list2 = new List<Pawn>();
                var num = 6;
                for (var i = -num; i <= num; i++)
                {
                    for (var j = -num; j <= num; j++)
                    {
                        var c = parent.Position + new IntVec3(i, 0, j);
                        list.AddRange(c.GetThingList(map));
                    }
                }

                //Log.Message($"总人数{list.Count}");
                foreach (var thing in list)
                {
                    if (thing.Faction != Faction.OfPlayer || thing is not Pawn ||
                        thing is not Pawn { Dead: false } pawn)
                    {
                        continue;
                    }

                    var hediffs = pawn.health.hediffSet.hediffs;
                    var list3 = new List<Hediff>();
                    foreach (var hediff in hediffs)
                    {
                        if (hediff.TendableNow() &&
                            (hediff is Hediff_Injury || hediff is Hediff_MissingPart))
                        {
                            list3.Add(hediff);
                        }
                    }

                    if (list3.Count > 0)
                    {
                        list2.Add(pawn);
                    }
                }

                //Log.Message($"目标人数{list.Count}");
                if (list2.Count > 0)
                {
                    TargetPawn_A ??= list2.RandomElement();

                    TargetPawn_B ??= list2.RandomElement();
                }
            }
        }

        if (TargetPawn_A == null && TargetPawn_B == null)
        {
            return;
        }

        HealPawnTick++;
        if (HealPawnTick < Props.HealPawnTickMax)
        {
            return;
        }

        HealPawnTick = 0;
        if (TargetPawn_A != null)
        {
            HealPawn_A();
        }

        if (TargetPawn_B != null)
        {
            HealPawn_B();
        }
    }

    private void HealPawn_A()
    {
        var hediffs = TargetPawn_A.health.hediffSet.hediffs;
        var list = new List<Hediff>();
        foreach (var hediff in hediffs)
        {
            if (hediff.TendableNow() && (hediff is Hediff_Injury || hediff is Hediff_MissingPart))
            {
                list.Add(hediff);
            }
        }

        if (list.Count > 0)
        {
            var hediff = list.RandomElement();
            hediff.Tended(Rand.Range(0.1f, 0.3f), 1f);
        }
        else
        {
            TargetPawn_A = null;
            GetPawnTick = GetPawnTickMax;
        }
    }

    private void HealPawn_B()
    {
        var hediffs = TargetPawn_B.health.hediffSet.hediffs;
        var list = new List<Hediff>();
        foreach (var hediff in hediffs)
        {
            if (hediff.TendableNow() && (hediff is Hediff_Injury || hediff is Hediff_MissingPart))
            {
                list.Add(hediff);
            }
        }

        if (list.Count > 0)
        {
            var hediff = list.RandomElement();
            hediff.Tended(Rand.Range(0.1f, 0.3f), 1f);
        }
        else
        {
            TargetPawn_B = null;
            GetPawnTick = GetPawnTickMax;
        }
    }

    public override void PostDraw()
    {
        base.PostDraw();
        if (TargetPawn_A != null)
        {
            var a = parent.DrawPos + new Vector3(-0.15f, 0f, -0.4f);
            a.y = AltitudeLayer.Shadows.AltitudeFor(-0.5f);
            var drawPos = TargetPawn_A.DrawPos;
            drawPos.y = AltitudeLayer.Shadows.AltitudeFor(-0.5f);
            var mat = MaterialPool.MatFrom("Things/Building/Pipe", ShaderDatabase.Transparent);
            GenDraw.DrawLineBetween(a, drawPos, 0f, mat, 0.1f);
        }

        if (TargetPawn_B == null)
        {
            return;
        }

        var a2 = parent.DrawPos + new Vector3(-0.15f, 0f, -0.4f);
        a2.y = AltitudeLayer.Shadows.AltitudeFor(-0.5f);
        var drawPos2 = TargetPawn_B.DrawPos;
        drawPos2.y = AltitudeLayer.Shadows.AltitudeFor(-0.5f);
        var mat2 = MaterialPool.MatFrom("Things/Building/Pipe", ShaderDatabase.Transparent);
        GenDraw.DrawLineBetween(a2, drawPos2, 0f, mat2, 0.1f);
    }
}