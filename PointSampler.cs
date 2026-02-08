using Rhino.Geometry;
using System;
using System.Collections.Generic;

namespace CadCanonicalizer
{
    public static class PointSampler
    {
        public static List<Point3d> Sample(
            Mesh mesh,
            int pointCount,
            int seed
        )
        {
            var rand = new Random(seed);
            var points = new List<Point3d>(pointCount);

            int faceCount = mesh.Faces.Count;
            if (faceCount == 0)
                throw new Exception("Mesh has no faces");

            // Compute face areas
            double[] areas = new double[faceCount];
            double totalArea = 0;

            for (int i = 0; i < faceCount; i++)
            {
                areas[i] = GetFaceArea(mesh, i);
                totalArea += areas[i];
            }

            if (totalArea <= 0)
                throw new Exception("Mesh has zero surface area");

            // Area-weighted sampling
            for (int i = 0; i < pointCount; i++)
            {
                double r = rand.NextDouble() * totalArea;
                int faceIndex = 0;

                while (r > areas[faceIndex])
                {
                    r -= areas[faceIndex];
                    faceIndex++;
                }

                points.Add(SampleFace(mesh, faceIndex, rand));
            }

            return points;
        }

        private static Point3d SampleFace(Mesh mesh, int index, Random rand)
        {
            var face = mesh.Faces[index];
            var v = mesh.Vertices;

            if (face.IsTriangle)
            {
                return SampleTriangle(
                    v[face.A], v[face.B], v[face.C], rand
                );
            }

            return SampleQuad(
                v[face.A], v[face.B], v[face.C], v[face.D], rand
            );
        }

        private static Point3d SampleTriangle(
            Point3d A, Point3d B, Point3d C, Random rand
        )
        {
            double u = rand.NextDouble();
            double v = rand.NextDouble();

            if (u + v > 1)
            {
                u = 1 - u;
                v = 1 - v;
            }

            return A + u * (B - A) + v * (C - A);
        }

        private static Point3d SampleQuad(
            Point3d A, Point3d B, Point3d C, Point3d D, Random rand
        )
        {
            double a1 = TriangleArea(A, B, C);
            double a2 = TriangleArea(A, C, D);

            return rand.NextDouble() * (a1 + a2) < a1
                ? SampleTriangle(A, B, C, rand)
                : SampleTriangle(A, C, D, rand);
        }

        private static double GetFaceArea(Mesh mesh, int index)
        {
            var f = mesh.Faces[index];
            var v = mesh.Vertices;

            if (f.IsTriangle)
                return TriangleArea(v[f.A], v[f.B], v[f.C]);

            return TriangleArea(v[f.A], v[f.B], v[f.C]) +
                   TriangleArea(v[f.A], v[f.C], v[f.D]);
        }

        private static double TriangleArea(Point3d A, Point3d B, Point3d C)
        {
            return 0.5 * Vector3d.CrossProduct(B - A, C - A).Length;
        }
    }
}
