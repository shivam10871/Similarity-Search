using Rhino.Geometry;
using System.Collections.Generic;

namespace CadCanonicalizer
{
    public static class BaselineVectorStore
    {
        public static double[] BaselineVector { get; set; }
        public static string BaselineLabel { get; set; }
        public static double BaselineEntropy { get; set; }
        public static List<Point3d> BaselinePoints;
    }
}
