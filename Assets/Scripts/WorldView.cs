using UnityEngine;
using UnityEngine.Rendering;

namespace Workshop
{
    /// Trzyma dane jednego chunka i jego siatkę. Chunk jest wyśrodkowany w punkcie (0, 0, 0).
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class WorldView : MonoBehaviour
    {
        [SerializeField] Material material;   // opcjonalnie: bez niego użyjemy shadera Workshop/VertexColorUnlit

        public int Seed = 12345;
        [Range(1, 6)] public int Octaves = 3;
        public float Frequency = 0.08f;
        public ViewMode Mode = ViewMode.All;
        public bool FaceCulling = true;
        public bool Wire;

        public int TriangleCount { get; private set; }
        public Vector3 Center => new Vector3(0f, ChunkGenerator.Height * 0.35f, 0f);

        Block[,,] blocks;
        Mesh mesh;

        void Start()
        {
            if (material == null) material = new Material(Shader.Find("Workshop/VertexColorUnlit"));
            GetComponent<MeshRenderer>().sharedMaterial = material;

            mesh = new Mesh { name = "Chunk", indexFormat = IndexFormat.UInt32 };
            GetComponent<MeshFilter>().sharedMesh = mesh;
            Regenerate();
        }

        /// Nowe dane bloków + nowa siatka (po zmianie seeda lub parametrów szumu).
        public void Regenerate()
        {
            blocks = ChunkGenerator.Generate(Seed, Octaves, Frequency);
            Remesh();
        }
        
        public void SetWire(bool on)
        {
            Wire = on;
            material.SetFloat("_Wire", on ? 1f : 0f);
        }

        /// Tylko nowa siatka (po zmianie trybu widoku lub face cullingu).
        public void Remesh()
        {
            MeshData d = ChunkMesher.Build(blocks, Mode, FaceCulling);
            mesh.Clear();
            mesh.SetVertices(d.Vertices);
            mesh.SetTriangles(d.Triangles, 0);
            mesh.SetColors(d.Colors);
            mesh.SetUVs(0, d.UVs);
            mesh.RecalculateBounds();
            TriangleCount = d.Triangles.Count / 3;
        }
    }
}
