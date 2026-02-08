using CadCanonicalizer;
using System;

public static class StructuralGate
{
    // Log-ratio distance threshold
    // This is scale-invariant and dataset-agnostic
    private const double PCA_DISTANCE_THRESHOLD = 1.2;

    public static bool IsCompatible(
        StructuralFeatures a,
        StructuralFeatures b
    )
    {
        double d1 = Math.Abs(Math.Log(a.AxisRatio1) - Math.Log(b.AxisRatio1));
        double d2 = Math.Abs(Math.Log(a.AxisRatio2) - Math.Log(b.AxisRatio2));

        double distance = d1 + d2;

        return distance < PCA_DISTANCE_THRESHOLD;
    }
}
