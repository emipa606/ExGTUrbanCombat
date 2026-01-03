using System;
using UnityEngine;

namespace MYDE_ExGTUrbanCombat;

public static class MYDE_ModFront
{
    public static Vector3 GetVector3_By_AngleFlat(Vector3 Center, float Range, float Angle)
    {
        var x = Center.x;
        var z = Center.z;
        var x2 = x - (Range * (float)Math.Sin(Angle * Math.PI / 180.0));
        var z2 = z - (Range * (float)Math.Cos(Angle * Math.PI / 180.0));
        return new Vector3(x2, Center.y, z2);
    }
}