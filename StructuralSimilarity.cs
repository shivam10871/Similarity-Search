using System;

namespace CadCanonicalizer
{
    public static class StructuralSimilarity
    {
        public static double Compare(
            StructuralFeatures a,
            StructuralFeatures b
        )
        {
            double d1 = Math.Abs(Math.Log(a.AxisRatio1) - Math.Log(b.AxisRatio1));
            double d2 = Math.Abs(Math.Log(a.AxisRatio2) - Math.Log(b.AxisRatio2));

            double distance = d1 + d2;

            // Convert distance → similarity
            return Math.Exp(-distance);
        }
    }
}
