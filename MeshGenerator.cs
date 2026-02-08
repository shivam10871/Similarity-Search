using Rhino.Geometry;
using System;

namespace CadCanonicalizer
{
    public static class MeshGenerator
    {
        public static Mesh CreateFromBrep(Brep brep)
        {
            var meshes = Mesh.CreateFromBrep(brep);
            if (meshes == null || meshes.Length == 0)
                throw new Exception("Failed to create mesh from Brep");

            var combined = new Mesh();
            foreach (var m in meshes)
                combined.Append(m);

            combined.Normals.ComputeNormals();
            combined.Compact();
            return combined;
        }
    }
}
