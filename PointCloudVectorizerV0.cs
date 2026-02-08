using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadCanonicalizer
{
    public static class PointCloudVectorizerV0
    {
        private const int RADIAL_BINS = 128;
        private const int PAIRWISE_BINS = 128;
        private const int PAIR_SAMPLES = 5000;

        public static double[] Vectorize(List<Point3d> normalizedPoints)
        {
            if (normalizedPoints == null || normalizedPoints.Count == 0)
                throw new ArgumentException("Point cloud is empty");

            var radial = ComputeRadialHistogram(normalizedPoints);
            var pairwise = ComputePairwiseHistogram(normalizedPoints);

            // Optional scalars
            double meanRadius = normalizedPoints
                .Average(p => p.DistanceTo(Point3d.Origin));

            double varianceRadius = normalizedPoints
                .Select(p => Math.Pow(p.DistanceTo(Point3d.Origin) - meanRadius, 2))
                .Average();

            return radial
                .Concat(pairwise)
                .Concat(new[] { meanRadius, varianceRadius })
                .ToArray();
        }

        // ---------------------------
        // Radial Histogram
        // ---------------------------
        private static double[] ComputeRadialHistogram(List<Point3d> points)
        {
            double[] bins = new double[RADIAL_BINS];

            foreach (var p in points)
            {
                double r = p.DistanceTo(Point3d.Origin); // ∈ [0, ~0.5]
                int index = Math.Min(
                    (int)(r * RADIAL_BINS),
                    RADIAL_BINS - 1
                );
                bins[index]++;
            }

            NormalizeHistogram(bins);
            return bins;
        }

        // ---------------------------
        // Pairwise Distance Histogram
        // ---------------------------
        private static double[] ComputePairwiseHistogram(List<Point3d> points)
        {
            double[] bins = new double[PAIRWISE_BINS];

            int n = points.Count;

            for (int i = 0; i < PAIR_SAMPLES; i++)
            {
                int a = (i * 37) % n;
                int b = (i * 91 + 17) % n;


                if (a == b) continue;

                double d = points[a].DistanceTo(points[b]); // ∈ [0, ~1]

                int index = Math.Min(
                    (int)(d * PAIRWISE_BINS),
                    PAIRWISE_BINS - 1
                );
                bins[index]++;
            }

            NormalizeHistogram(bins);
            return bins;
        }

        // ---------------------------
        // Histogram Normalization
        // ---------------------------
        private static void NormalizeHistogram(double[] bins)
        {
            double sum = bins.Sum();
            if (sum <= 0) return;

            for (int i = 0; i < bins.Length; i++)
                bins[i] /= sum;
        }
    }
}
