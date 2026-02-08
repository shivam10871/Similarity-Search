using Rhino.Geometry;

namespace CadCanonicalizer
{
    public static class MetadataExtractor
    {
        public static object Extract(Mesh mesh)
        {
            var bbox = mesh.GetBoundingBox(true);

            return new
            {
                vertex_count = mesh.Vertices.Count,
                face_count = mesh.Faces.Count,
                bbox = new
                {
                    min = new[] { bbox.Min.X, bbox.Min.Y, bbox.Min.Z },
                    max = new[] { bbox.Max.X, bbox.Max.Y, bbox.Max.Z },
                    diagonal = bbox.Diagonal.Length
                }
            };
        }
    }
}
