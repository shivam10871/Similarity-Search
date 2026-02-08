using System;

namespace CadCanonicalizer
{
    public static class Eigen3x3
    {
        // Computes eigenvalues of a symmetric 3x3 matrix
        public static double[] Eigenvalues(
            double xx, double xy, double xz,
            double yy, double yz,
            double zz
        )
        {
            // Based on analytic solution for symmetric matrices

            double p1 = xy * xy + xz * xz + yz * yz;

            if (p1 == 0)
            {
                // Diagonal matrix
                return new[] { xx, yy, zz };
            }

            double q = (xx + yy + zz) / 3.0;

            double p2 =
                (xx - q) * (xx - q) +
                (yy - q) * (yy - q) +
                (zz - q) * (zz - q) +
                2.0 * p1;

            double p = Math.Sqrt(p2 / 6.0);

            // B = (1 / p) * (A - q * I)
            double bx = (xx - q) / p;
            double by = (yy - q) / p;
            double bz = (zz - q) / p;
            double bxy = xy / p;
            double bxz = xz / p;
            double byz = yz / p;

            double r =
                (bx * by * bz +
                 2 * bxy * bxz * byz -
                 bx * byz * byz -
                 by * bxz * bxz -
                 bz * bxy * bxy) / 2.0;

            // Clamp due to numerical precision
            r = Math.Max(-1.0, Math.Min(1.0, r));

            double phi = Math.Acos(r) / 3.0;

            double eig1 = q + 2 * p * Math.Cos(phi);
            double eig3 = q + 2 * p * Math.Cos(phi + (2.0 * Math.PI / 3.0));
            double eig2 = 3 * q - eig1 - eig3;

            return new[] { eig1, eig2, eig3 };
        }
    }
}
