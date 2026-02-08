using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadCanonicalizer
{
    public static class StructuralDescriptor
    {
        public static StructuralFeatures Compute(List<Point3d> normalizedPoints)
        {
            if (normalizedPoints == null || normalizedPoints.Count < 10)
                throw new ArgumentException("Not enough points for PCA");

            // 1️⃣ Compute centroid
            Point3d centroid = Point3d.Origin;
            foreach (var p in normalizedPoints)
                centroid += p;
            centroid /= normalizedPoints.Count;

            // 2️⃣ Covariance
            double xx = 0, xy = 0, xz = 0;
            double yy = 0, yz = 0, zz = 0;

            foreach (var p in normalizedPoints)
            {
                var q = p - centroid;

                xx += q.X * q.X;
                xy += q.X * q.Y;
                xz += q.X * q.Z;

                yy += q.Y * q.Y;
                yz += q.Y * q.Z;

                zz += q.Z * q.Z;
            }

            int n = normalizedPoints.Count;
            xx /= n; xy /= n; xz /= n;
            yy /= n; yz /= n;
            zz /= n;

            var values = Eigen3x3.Eigenvalues(
     xx, xy, xz,
     yy, yz,
     zz
 )
 .Select(v => Math.Max(v, 1e-12))
 .OrderByDescending(v => v)
 .ToArray();


            return new StructuralFeatures
            {
                AxisRatio1 = values[0] / values[1],
                AxisRatio2 = values[1] / values[2]
            };
        }


    //    private static int CountDirectionalClusters(List<Point3d> points)
    //    {
    //        if (points.Count == 0) return 0;

    //        var directions = points
    //      .Select(p =>
    //      {
    //          var v = p - Point3d.Origin;   // Vector3d
    //          v.Unitize();
    //          return v;
    //      })
    //      .ToList();


    //        double angleThreshold = Math.Cos(25 * Math.PI / 180); // ~25 degrees
    //        var clusters = new List<Vector3d>();

    //        foreach (var d in directions)
    //        {
    //            bool assigned = false;
    //            foreach (var c in clusters)
    //            {
    //                if (Vector3d.Multiply(d, c) > angleThreshold)
    //                {
    //                    assigned = true;
    //                    break;
    //                }
    //            }
    //            if (!assigned)
    //                clusters.Add(d);
    //        }

    //        return clusters.Count;
    //    }
    }

    public class StructuralFeatures
    {
        public int ProtrusionCount;
        public double MeanRadius;
        public double StdRadius;
        public double AxisRatio1;
        public double AxisRatio2;
    }
}
