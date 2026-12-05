using UnityEngine;

namespace Workshop
{
    /// Buduje dane jednego chunka: tablica bloków [x, y, z].
    /// Kolejność etapów: wysokość terenu -> warstwy -> rudy -> drzewa.
    public static class ChunkGenerator
    {
        public const int Size = 16;     // szerokość i głębokość chunka
        public const int Height = 64;   // wysokość chunka: kamień pod powierzchnią + powietrze nad nią

        public static Block[,,] Generate(int seed, int octaves, float frequency)
        {
            var blocks = new Block[Size, Height, Size];
            var tops = new int[Size, Size];

            for (int x = 0; x < Size; x++)
            for (int z = 0; z < Size; z++)
            {
                // ZADANIE 1: wysokość kolumny pochodzi z szumu
                float h = TerrainNoise.HeightAt(x, z, seed, octaves, frequency);
                int top = Mathf.Clamp(Mathf.RoundToInt(h), 4, Height - 12);   // zapas na drzewa
                tops[x, z] = top;

                for (int y = 0; y <= top; y++)
                {
                    if (y == 0 || (y == 1 && Hash(x, z, seed) % 2 == 0)) blocks[x, y, z] = Block.Bedrock; // podłoga świata
                    else if (y == top)                                    blocks[x, y, z] = Block.Grass;
                    else if (y >= top - 3)                                blocks[x, y, z] = Block.Dirt;
                    else                                                  blocks[x, y, z] = OreGenerator.PickOre(x, y, z, seed); // ZADANIE 2
                }
            }

            PlaceTrees(blocks, tops, seed);
            return blocks;
        }

        /// Prosty hash współrzędnych i ziarna (losowość bez stanu).
        static int Hash(int x, int z, int seed)
        {
            unchecked
            {
                int h = (x * 73856093) ^ (z * 19349663) ^ (seed * 83492791);
                h ^= h >> 13;
                return h & 0x7fffffff;
            }
        }

        /// Rzeczy na ziemi: kilka drzew w losowych miejscach (dalej niż 2 bloki od krawędzi).
        static void PlaceTrees(Block[,,] blocks, int[,] tops, int seed)
        {
            var rng = new System.Random(seed);
            for (int i = 0; i < 6; i++)
            {
                int x = rng.Next(2, Size - 2);
                int z = rng.Next(2, Size - 2);
                int y = tops[x, z];

                for (int t = 1; t <= 3; t++) blocks[x, y + t, z] = Block.Log;
                for (int dy = 3; dy <= 4; dy++)
                for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                    if (blocks[x + dx, y + dy, z + dz] == Block.Air)
                        blocks[x + dx, y + dy, z + dz] = Block.Leaves;
                blocks[x, y + 5, z] = Block.Leaves;
            }
        }
    }
}