namespace Workshop
{
    /// ZADANIE 3 (5 min): podgląd wnętrza chunka, czyli które bloki mają być rysowane.
    public static class ViewFilter
    {
        /// Zwraca true, jeśli blok b na pozycji (x, y, z) ma być widoczny w danym trybie.
        public static bool IsVisible(Block b, int x, int y, int z, ViewMode mode)
        {
            // TODO: obsłuż tryby:
            //  ViewMode.All      -> wszystko widoczne
            //  ViewMode.OresOnly -> tylko rudy (użyj BlockInfo.IsOre(b))
            //  ViewMode.Slice    -> tylko połowa chunka, np. x < ChunkGenerator.Size / 2, żeby zajrzeć do środka
            return true;
        }
    }
}
