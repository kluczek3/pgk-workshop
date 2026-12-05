using UnityEngine;

namespace Workshop
{
    public enum Block : byte { Air, Grass, Dirt, Stone, Coal, Iron, Gold, Log, Leaves, Bedrock }

    /// Tryby podglądu chunka (używa ich menu i ViewFilter).
    public enum ViewMode { All, OresOnly, Slice }

    public static class BlockInfo
    {
        public static bool IsOre(Block b) => b == Block.Coal || b == Block.Iron || b == Block.Gold;

        /// Kolory zamiast tekstur: nie potrzeba żadnych plików graficznych.
        public static Color ColorOf(Block b)
        {
            switch (b)
            {
                case Block.Grass:   return new Color(0.40f, 0.63f, 0.27f);
                case Block.Dirt:    return new Color(0.50f, 0.35f, 0.23f);
                case Block.Stone:   return new Color(0.50f, 0.51f, 0.52f);
                case Block.Coal:    return new Color(0.19f, 0.19f, 0.21f);
                case Block.Iron:    return new Color(0.80f, 0.60f, 0.47f);
                case Block.Gold:    return new Color(0.93f, 0.77f, 0.20f);
                case Block.Log:     return new Color(0.37f, 0.26f, 0.16f);
                case Block.Leaves:  return new Color(0.24f, 0.48f, 0.20f);
                case Block.Bedrock: return new Color(0.08f, 0.08f, 0.10f);
                default:            return Color.magenta;
            }
        }
    }
}