namespace CadCanonicalizer
{
    public static class SimilarityCombiner
    {
        public static double Combine(
            double globalSimilarity,
            double structuralSimilarity
        )
        {
            // Strong global match → trust it
            if (globalSimilarity > 0.95)
                return globalSimilarity;

            // Otherwise structure matters
            return globalSimilarity * structuralSimilarity;
        }
    }
}
