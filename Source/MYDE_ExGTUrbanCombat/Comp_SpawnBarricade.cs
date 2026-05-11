using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[StaticConstructorOnStartup]
public class Comp_SpawnBarricade : ThingComp
{
    public int ColdDownTick;

    private Texture2D barricadeFinish;
    private Texture2D barricadeUnFinish;

    public string Label;

    public CompProperties_SpawnBarricade Props => props as CompProperties_SpawnBarricade;

    private static List<IntVec3> GetPos_North(IntVec3 Pos)
    {
        return
        [
            Pos + new IntVec3(0, 0, 0),
            Pos + new IntVec3(1, 0, 0),
            Pos + new IntVec3(-1, 0, 0)
        ];
    }

    private static List<IntVec3> GetPos_South(IntVec3 Pos)
    {
        return
        [
            Pos + new IntVec3(0, 0, 0),
            Pos + new IntVec3(1, 0, 0),
            Pos + new IntVec3(-1, 0, 0)
        ];
    }

    private static List<IntVec3> GetPos_East(IntVec3 Pos)
    {
        return
        [
            Pos + new IntVec3(0, 0, -1),
            Pos + new IntVec3(0, 0, 0),
            Pos + new IntVec3(0, 0, 1)
        ];
    }

    private static List<IntVec3> GetPos_West(IntVec3 Pos)
    {
        return
        [
            Pos + new IntVec3(0, 0, -1),
            Pos + new IntVec3(0, 0, 0),
            Pos + new IntVec3(0, 0, 1)
        ];
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref ColdDownTick, "ColdDownTick");
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        if (ColdDownTick < Props.ColdDownMax)
        {
            ColdDownTick++;
            if (barricadeUnFinish == null) 
            {
                barricadeUnFinish = ContentFinder<Texture2D>.Get(Props.UI_UnFinish_Patch);
            }
            Label = (Props.ColdDownMax - ColdDownTick).ToStringSecondsFromTicks();
            yield return new Command_Action
            {
                action = DoSomething,
                defaultLabel = Label,
                defaultDesc = Props.Desc,
                icon = barricadeUnFinish
            };
        }
        else if (ColdDownTick >= Props.ColdDownMax)
        {
            if (barricadeFinish == null) {
                barricadeFinish = ContentFinder<Texture2D>.Get(Props.UI_Finish_Patch);
            }
            
            Label = Props.Label;
            yield return new Command_Action
            {
                action = DoSomething,
                defaultLabel = Label,
                defaultDesc = Props.Desc,
                icon = barricadeFinish
            };
        }

        if (DebugSettings.ShowDevGizmos)
        {
            yield return new Command_Action
            {
                defaultLabel = "Max",
                action = delegate { ColdDownTick = Props.ColdDownMax; }
            };
        }
    }

    private void DoSomething()
    {
        var Map = parent.Map;
        var Pawn = parent as Pawn;
        if (ColdDownTick < Props.ColdDownMax)
        {
            return;
        }

        var targetingParameters = new TargetingParameters
        {
            canTargetLocations = true,
            validator = target =>
                target.IsValid && !target.Cell.Fogged(Map) && target.Cell.InBounds(Map) && target.Cell.Walkable(Map)
        };
        Find.Targeter.BeginTargeting(targetingParameters, delegate(LocalTargetInfo Target)
        {
            if (Pawn == null)
            {
                return;
            }

            var position = Pawn.Position;
            var cell = Target.Cell;
            var drawPos = Pawn.DrawPos;
            var centerVector = Target.CenterVector3;
            _ = (drawPos - centerVector).AngleFlat();
            var lengthHorizontal = (position - cell).LengthHorizontal;
            if (!(lengthHorizontal <= Props.Range))
            {
                return;
            }

            ((Projectile)GenSpawn.Spawn(Props.SpawnThingDef, position, Map)).Launch(Pawn, drawPos, cell, cell,
                ProjectileHitFlags.All);
            ColdDownTick = 0;
        }, delegate(LocalTargetInfo Target)
        {
            var cell = Target.Cell;
            if (Pawn != null)
            {
                var drawPos = Pawn.DrawPos;
                var centerVector = Target.CenterVector3;
                var num = (drawPos - centerVector).AngleFlat();
                var rot = Rot4.North;
                if (num is >= 0f and < 45f)
                {
                    rot = Rot4.South;
                }
                else if (num is >= 45f and < 90f)
                {
                    rot = Rot4.West;
                }

                if (num is >= 90f and < 135f)
                {
                    rot = Rot4.West;
                }

                if (num is >= 135f and < 180f)
                {
                    rot = Rot4.North;
                }

                if (num is >= 180f and < 225f)
                {
                    rot = Rot4.North;
                }

                if (num is >= 225f and < 270f)
                {
                    rot = Rot4.East;
                }

                if (num is >= 270f and < 315f)
                {
                    rot = Rot4.East;
                }

                if (num is >= 315f and < 360f)
                {
                    rot = Rot4.South;
                }

                var list = new List<IntVec3>();
                if (rot == Rot4.North)
                {
                    list = GetPos_North(cell);
                }
                else if (rot == Rot4.South)
                {
                    list = GetPos_South(cell);
                }
                else if (rot == Rot4.East)
                {
                    list = GetPos_East(cell);
                }
                else if (rot == Rot4.West)
                {
                    list = GetPos_West(cell);
                }

                GenDraw.DrawFieldEdges(list);
            }

            GenExplosion.RenderPredictedAreaOfEffect(parent.Position, Props.Range, Color.white);
        }, null);
    }

    public override void CompTick()
    {
        base.CompTick();
        if (ColdDownTick < Props.ColdDownMax)
        {
            ColdDownTick++;
        }
    }
}