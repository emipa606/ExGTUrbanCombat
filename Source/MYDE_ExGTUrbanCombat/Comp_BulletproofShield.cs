using RimWorld;
using UnityEngine;
using Verse;

namespace MYDE_ExGTUrbanCombat;

[StaticConstructorOnStartup]
public class Comp_BulletproofShield : ThingComp
{
    private static readonly Material Shield_North =
        MaterialPool.MatFrom("Things/Apparel/ST_BulletproofShield/ST_BulletproofShield_north",
            ShaderDatabase.Transparent);

    private static readonly Material Shield_South =
        MaterialPool.MatFrom("Things/Apparel/ST_BulletproofShield/ST_BulletproofShield_south",
            ShaderDatabase.Transparent);

    private static readonly Material Shield_East =
        MaterialPool.MatFrom("Things/Apparel/ST_BulletproofShield/ST_BulletproofShield_east",
            ShaderDatabase.Transparent);

    private static readonly Material Shield_West =
        MaterialPool.MatFrom("Things/Apparel/ST_BulletproofShield/ST_BulletproofShield_west",
            ShaderDatabase.Transparent);

    private static readonly Mesh Scale_15 = MeshMakerPlanes.NewPlaneMesh(1.5f);

    public CompProperties_BulletproofShield Props => props as CompProperties_BulletproofShield;

    public override void CompDrawWornExtras()
    {
        base.CompDrawWornExtras();
        Draw_BulletproofShield();
    }

    private void Draw_BulletproofShield()
    {
        var apparel = parent as Apparel;
        var wearer = apparel?.Wearer;
        if (wearer is not { Drafted: true })
        {
            return;
        }

        if (wearer.Rotation == Rot4.North)
        {
            var matrix = default(Matrix4x4);
            var pos = wearer.DrawPos + new Vector3(0f, 0f, 0f);
            pos.y = AltitudeLayer.PawnRope.AltitudeFor(-0.1f);
            matrix.SetTRS(s: new Vector3(1f, 1f, 1f), pos: pos, q: Quaternion.AngleAxis(0f, Vector3.up));
            Graphics.DrawMesh(Scale_15, matrix, Shield_North, 0);
        }

        if (wearer.Rotation == Rot4.South)
        {
            var matrix2 = default(Matrix4x4);
            var pos2 = wearer.DrawPos + new Vector3(0f, 0f, 0f);
            pos2.y = AltitudeLayer.MoteOverhead.AltitudeFor(0.8f);
            matrix2.SetTRS(s: new Vector3(1f, 1f, 1f), pos: pos2, q: Quaternion.AngleAxis(0f, Vector3.up));
            Graphics.DrawMesh(Scale_15, matrix2, Shield_South, 0);
        }

        if (wearer.Rotation == Rot4.East)
        {
            var matrix3 = default(Matrix4x4);
            var drawPos = wearer.DrawPos;
            drawPos.y = AltitudeLayer.PawnRope.AltitudeFor(0.8f);
            matrix3.SetTRS(s: new Vector3(1f, 1f, 1f), pos: drawPos, q: Quaternion.AngleAxis(0f, Vector3.up));
            Graphics.DrawMesh(Scale_15, matrix3, Shield_East, 0);
        }

        if (wearer.Rotation != Rot4.West)
        {
            return;
        }

        var matrix4 = default(Matrix4x4);
        var drawPos2 = wearer.DrawPos;
        drawPos2.y = AltitudeLayer.PawnRope.AltitudeFor(0.8f);
        matrix4.SetTRS(s: new Vector3(1f, 1f, 1f), pos: drawPos2, q: Quaternion.AngleAxis(0f, Vector3.up));
        Graphics.DrawMesh(Scale_15, matrix4, Shield_West, 0);
    }
}