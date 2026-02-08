using Rhino;
using Rhino.Commands;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Render.CustomRenderMeshes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadCanonicalizer
{
    public class CadCanonicalizerCommand : Command
    {
        public override string EnglishName => "AIPASimilarityTest";
        public static CadCanonicalizerCommand Instance { get; private set; }
        public CadCanonicalizerCommand()
        {
            // Rhino only creates one instance of each command class defined in a
            // plug-in, so it is safe to store a refence in a static property.
            Instance = this;
        }

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {

            var dialog = new Rhino.UI.OpenFileDialog
            {
                Filter = "STEP Files (*.step;*.stp)|*.step;*.stp",
                Title = "Select STEP file"
            };

            if (!dialog.ShowOpenDialog())
                return Result.Cancel;

            string stepFilePath = dialog.FileName;

            RhinoDoc.Open(stepFilePath, out bool t5);

            var activeDoc = RhinoDoc.ActiveDoc;

            IEnumerable<RhinoObject> brepObjects = activeDoc.Objects.GetObjectList(ObjectType.Brep).ToList();

            List<RhinoObject> brepObjectsList = brepObjects.ToList();

            foreach (var obj in brepObjectsList)
            {
                obj.Geometry.GetBoundingBox(true);
                RhinoApp.WriteLine($"Brep Object Id: {obj.Geometry.GetBoundingBox(true)}");
            }

            Mesh mesh = Mesh.CreateFromBrep(brepObjectsList[0].Geometry as Brep)[0];

            double currentEntropy = NormalEntropyExtractor.Compute(mesh);
            RhinoApp.WriteLine($"Normal entropy: {currentEntropy}");

            int N = 20000;
            int seed = 42;

            var points = PointSampler.Sample(mesh, N, seed);
            var metadata = MetadataExtractor.Extract(mesh);

            var normalized = PointCloudNormalizer.Normalize(points);

            var bbox = BoundingBox.Empty;
            foreach (var p in normalized)
                bbox.Union(p);

            var rawPoints = PointSampler.Sample(mesh, N, seed);
            var normalizedPoints = PointCloudNormalizer.Normalize(rawPoints);

            string jsonPath = @"C:\Users\DWIJAA\Downloads\cube_canonical.json";

            CanonicalJsonWriter.Write(
                jsonPath,
                mesh,
                rawPoints,
                normalizedPoints,
                seed
            );

            RhinoApp.WriteLine($"Normalized bbox diagonal: {bbox.Diagonal.Length}");

            var vector = PointCloudVectorizerV0.Vectorize(normalizedPoints);

            RhinoApp.WriteLine($"Vector length: {vector.Length}");
            RhinoApp.WriteLine($"Vector[0..4]: {string.Join(", ", vector.Take(5))}");
            RhinoApp.WriteLine($"Vector sum: {vector.Sum()}");

            if (BaselineVectorStore.BaselineVector == null)
            {
                BaselineVectorStore.BaselineVector = vector;
                BaselineVectorStore.BaselineLabel = stepFilePath;
                BaselineVectorStore.BaselineEntropy = currentEntropy;
                BaselineVectorStore.BaselinePoints = normalizedPoints;
                RhinoApp.WriteLine("Baseline vector stored.");
            }
            else
            {
                double similarity = VectorMath.CosineSimilarity(
                    BaselineVectorStore.BaselineVector,
                    vector
                );
                //double adjustedSimilarity = AdjustSimilarity(
                //    similarity,
                //    BaselineVectorStore.BaselineEntropy,
                //    currentEntropy
                //);

                RhinoApp.WriteLine(
                    $"Cosine similarity vs baseline ({BaselineVectorStore.BaselineLabel}): {similarity}"
                );
                // RhinoApp.WriteLine($"Adjusted similarity: {adjustedSimilarity}");

                var globalSim = VectorMath.CosineSimilarity(
    BaselineVectorStore.BaselineVector,
    vector
);

                double finalSimilarity = globalSim;

                if (globalSim > 0.85)
                {
                    var structuralA = StructuralDescriptor.Compute(
                        BaselineVectorStore.BaselinePoints
                    );

                    var structuralB = StructuralDescriptor.Compute(
                        normalizedPoints
                    );

                    bool compatible = StructuralGate.IsCompatible(
                        structuralA,
                        structuralB
                    );

                    RhinoApp.WriteLine(
                        $"PCA gate: {(compatible ? "PASS" : "FAIL")} | " +
                        $"r1={structuralB.AxisRatio1:F3}, r2={structuralB.AxisRatio2:F3}"
                    );

                    finalSimilarity = SimilarityEvaluator.Evaluate(
                        globalSim,
                        structuralA,
                        structuralB
                    );
                }

                RhinoApp.WriteLine($"Final similarity: {finalSimilarity}");

            }

            return Result.Success;
        }
    }
}
