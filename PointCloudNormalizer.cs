using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadCanonicalizer
{
    public static class PointCloudNormalizer
    {
        public static List<Point3d> Normalize(List<Point3d> points)
        {
            if (points == null || points.Count == 0)
                throw new ArgumentException("Point cloud is empty");

            // 1️⃣ Compute centroid
            Point3d centroid = ComputeCentroid(points);

            // 2️⃣ Center points
            var centered = points
                .Select(p => p - centroid)
                .ToList();

            List<Vector3d> centeredVectors = points
               .Select(p => p - centroid)   // Point - Point = Vector
               .ToList();

            // 3️⃣ Compute scale (bounding box diagonal)
            double scale = ComputeBoundingBoxDiagonal(centeredVectors);

            if (scale <= 0)
                throw new Exception("Invalid scale during normalization");

            // 4️⃣ Scale normalize
            return centeredVectors
                .Select(v => new Point3d(
                    v.X / scale,
                    v.Y / scale,
                    v.Z / scale
                ))
                .ToList();
        }

        private static Point3d ComputeCentroid(List<Point3d> points)
        {
            double x = 0, y = 0, z = 0;

            foreach (var p in points)
            {
                x += p.X;
                y += p.Y;
                z += p.Z;
            }

            int n = points.Count;
            return new Point3d(x / n, y / n, z / n);
        }

        private static double ComputeBoundingBoxDiagonal(List<Vector3d> vectors)
        {
            BoundingBox bbox = BoundingBox.Empty;

            foreach (var v in vectors)
                bbox.Union(new Point3d(v));

            return bbox.Diagonal.Length;
        }
    }
}
