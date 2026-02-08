using System;

namespace CadCanonicalizer
{
    public static class VectorMath
    {
        public static double CosineSimilarity(double[] a, double[] b)
        {
            if (a == null || b == null)
                throw new ArgumentException("Vector is null");

            if (a.Length != b.Length)
                throw new ArgumentException("Vector length mismatch");

            double dot = 0.0;
            double magA = 0.0;
            double magB = 0.0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                magA += a[i] * a[i];
                magB += b[i] * b[i];
            }

            if (magA == 0 || magB == 0)
                return 0.0;

            return dot / (Math.Sqrt(magA) * Math.Sqrt(magB));
        }
    }
}
