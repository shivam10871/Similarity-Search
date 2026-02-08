using Rhino.Geometry;
using System;
using System.Linq;

namespace CadCanonicalizer
{
    public static class NormalEntropyExtractor
    {
        private const int NORMAL_BINS = 32;

        public static double Compute(Mesh mesh)
        {
            double[] bins = new double[NORMAL_BINS];

            foreach (var face in mesh.Faces)
            {
                Vector3d n;

                if (face.IsTriangle)
                {
                    n = Vector3d.CrossProduct(
                        mesh.Vertices[face.B] - mesh.Vertices[face.A],
                        mesh.Vertices[face.C] - mesh.Vertices[face.A]
                    );
                }
                else
                {
                    n = Vector3d.CrossProduct(
                        mesh.Vertices[face.B] - mesh.Vertices[face.A],
                        mesh.Vertices[face.D] - mesh.Vertices[face.A]
                    );
                }

                if (!n.Unitize()) continue;

                // Project normal onto Z for simple bucketing
                double v = (n.Z + 1.0) * 0.5; // [-1,1] → [0,1]
                int index = Math.Min((int)(v * NORMAL_BINS), NORMAL_BINS - 1);
                bins[index]++;
            }

            // Normalize
            double sum = bins.Sum();
            if (sum == 0) return 0;

            for (int i = 0; i < bins.Length; i++)
                bins[i] /= sum;

            // Shannon entropy
            double entropy = 0;
            foreach (var p in bins)
            {
                if (p > 0)
                    entropy -= p * Math.Log(p);
            }

            return entropy; // higher = more organic
        }
    }
}
