using Rhino;
using Rhino.FileIO;
using System;

namespace CadCanonicalizer
{
    public static class StepImporter
    {
        public static void Import(string stepPath)
        {
            bool wasAlreadyOpen;
            var doc = RhinoDoc.Open(stepPath, out wasAlreadyOpen);
            if (doc == null)
                throw new Exception("Failed to open STEP file");
        }
    }
}
