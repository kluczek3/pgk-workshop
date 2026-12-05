using System.Collections.Generic;
using UnityEngine;

namespace Workshop
{
    public class MeshData
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<int> Triangles = new List<int>();
        public readonly List<Color> Colors = new List<Color>();
        public readonly List<Vector2> UVs = new List<Vector2>();   // (0..1, 0..1) na każdej ścianie; uv.y to "góra-dół" na bokach bloków
    }

    /// Zamienia tablicę bloków na siatkę. Każda widoczna ściana = 4 wierzchołki + 2 trójkąty.
    public static class ChunkMesher
    {
        public static MeshData Build(Block[,,] blocks, ViewMode mode, bool faceCulling)
        {
            var data = new MeshData();

            for (int x = 0; x < ChunkGenerator.Size; x++)
            for (int y = 0; y < ChunkGenerator.Height; y++)
            for (int z = 0; z < ChunkGenerator.Size; z++)
            {
                if (!IsDrawn(blocks, x, y, z, mode)) continue;

                for (int axis = 0; axis < 3; axis++)          // 0 = X, 1 = Y, 2 = Z
                for (int sign = -1; sign <= 1; sign += 2)     // ściana z minusa albo z plusa
                {
                    int nx = x + (axis == 0 ? sign : 0);
                    int ny = y + (axis == 1 ? sign : 0);
                    int nz = z + (axis == 2 ? sign : 0);

                    // face culling: ściana przylegająca do innego bloku jest niewidoczna
                    if (faceCulling && IsDrawn(blocks, nx, ny, nz, mode)) continue;
                    AddFace(data, blocks[x, y, z], x, y, z, axis, sign);
                }
            }
            return data;
        }

        /// Blok jest rysowany, gdy nie jest powietrzem i przechodzi filtr widoku (ZADANIE 3).
        static bool IsDrawn(Block[,,] blocks, int x, int y, int z, ViewMode mode)
        {
            if (x < 0 || y < 0 || z < 0 || x >= ChunkGenerator.Size || y >= ChunkGenerator.Height || z >= ChunkGenerator.Size)
                return false;
            Block b = blocks[x, y, z];
            return b != Block.Air && ViewFilter.IsVisible(b, x, y, z, mode);
        }

        static void AddFace(MeshData d, Block b, int x, int y, int z, int axis, int sign)
        {
            int u = (axis + 2) % 3, v = (axis + 1) % 3;      // dwie osie leżące w płaszczyźnie ściany
            float[] o = { x, y, z };
            if (sign > 0) o[axis] += 1;                      // ściana z plusa leży na przeciwnym brzegu bloku

            // kolejność narożników = zgodnie z ruchem wskazówek zegara patrząc z zewnątrz (tak Unity wybiera przód)
            int[,] corners = sign > 0
                ? new[,] { { 0, 0 }, { 0, 1 }, { 1, 1 }, { 1, 0 } }
                : new[,] { { 0, 0 }, { 1, 0 }, { 1, 1 }, { 0, 1 } };

            // wygląd: cieniowanie ścian + lekkie, stałe dla bloku rozjaśnienie/przyciemnienie
            float shade = axis == 1 ? (sign > 0 ? 1f : 0.5f) : (axis == 0 ? 0.8f : 0.65f);
            float k = shade * Jitter(x, y, z, b == Block.Leaves ? 0.22f : 0.10f);

            Color c = BlockInfo.ColorOf(b);
            float alpha = 1f;
            if (b == Block.Grass && axis == 1 && sign < 0) c = BlockInfo.ColorOf(Block.Dirt);   // spód darni to ziemia
            if (b == Block.Grass && axis != 1)
            {
                c = BlockInfo.ColorOf(Block.Dirt);   // bok darni to ziemia z paskiem trawy u góry,
                alpha = shade;                       // a pasek dorysowuje shader (alfa < 1 jest dla niego znacznikiem)
            }

            int start = d.Vertices.Count;
            for (int i = 0; i < 4; i++)
            {
                float[] q = { o[0], o[1], o[2] };
                q[u] += corners[i, 0];
                q[v] += corners[i, 1];
                // chunk wyśrodkowany: przesuwamy o połowę szerokości
                d.Vertices.Add(new Vector3(q[0] - ChunkGenerator.Size / 2f, q[1], q[2] - ChunkGenerator.Size / 2f));
                d.Colors.Add(new Color(c.r * k, c.g * k, c.b * k, alpha));

                // uv: na bokach uv.y zawsze biegnie wzdłuż osi Y (góra-dół)
                float cu = corners[i, 0], cv = corners[i, 1];
                d.UVs.Add(u == 1 ? new Vector2(cv, cu) : new Vector2(cu, cv));
            }
            d.Triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
        }

        /// Stała dla danego bloku losowa wartość około 1 (np. 0,95 do 1,05): hash współrzędnych, bez stanu.
        static float Jitter(int x, int y, int z, float amount)
        {
            unchecked
            {
                int h = (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
                h ^= h >> 15;
                h *= 0x2c1b3c6d;
                h ^= h >> 12;
                return 1f + ((h & 1023) / 1023f - 0.5f) * amount;
            }
        }
    }
}