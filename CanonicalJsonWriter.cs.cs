using Rhino.Geometry;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CadCanonicalizer
{
    public static class CanonicalJsonWriter
    {
        public static void Write(
            string outputPath,
            Mesh mesh,
            List<Point3d> rawPoints,
            List<Point3d> normalizedPoints,
            int seed
        )
        {
            var bbox = mesh.GetBoundingBox(true);

            var jsonObject = new
            {
                versions = new
                {
                    mesh = Versions.MeshProfile,
                    sampling = Versions.PointCloud,
                    normalization = "norm_v1"
                },
                canonicalization = new
                {
                    seed = seed,
                    point_count = rawPoints.Count,
                    sampling_method = "area_weighted_triangle_surface",
                    units = "mm"
                },
                metadata = new
                {
                    mesh = new
                    {
                        vertex_count = mesh.Vertices.Count,
                        face_count = mesh.Faces.Count
                    },
                    bbox = new
                    {
                        min = new[] { bbox.Min.X, bbox.Min.Y, bbox.Min.Z },
                        max = new[] { bbox.Max.X, bbox.Max.Y, bbox.Max.Z },
                        diagonal = bbox.Diagonal.Length
                    }
                },
                point_cloud = new
                {
                    raw = rawPoints.Select(p => new[] { p.X, p.Y, p.Z }).ToList(),
                    normalized = normalizedPoints.Select(p => new[] { p.X, p.Y, p.Z }).ToList()
                }
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            File.WriteAllText(outputPath, JsonSerializer.Serialize(jsonObject, options));
        }
    }
}
