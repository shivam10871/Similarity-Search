using CadCanonicalizer;

public static class SimilarityEvaluator
{
    public static double Evaluate(
        double globalSimilarity,
        StructuralFeatures baseline,
        StructuralFeatures candidate
    )
    {
        bool compatible = StructuralGate.IsCompatible(baseline, candidate);

        if (!compatible)
        {
            // Hard structural rejection
            return globalSimilarity * 0.1;
        }

        // Same structural class → trust geometry
        return globalSimilarity;
    }
}
