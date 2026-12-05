using UnityEngine;

namespace Workshop
{
    /// ZADANIE 2 (5 min): rudy w kamieniu = próg szumu 3D + pasmo głębokości.
    public static class OreGenerator
    {
        /// Wywoływana dla każdego bloku pod warstwą ziemi. Zwraca Stone albo jedną z rud (Coal, Iron, Gold).
        public static Block PickOre(int x, int y, int z, int seed)
        {
            float o = (seed * 7919) & 1023;   // przesunięcie szumu zależne od seeda

            // TODO: dla każdej rudy sprawdź dwa warunki:
            //  a) pasmo głębokości: y <= maksymalna wysokość rudy
            //  b) próg szumu: Noise3D(x * F + o + przesunięcie, y * F + o + przesunięcie, z * F + o + przesunięcie) > próg
            //  Kolejność: najpierw najrzadsza ruda (Gold), potem Iron, na końcu Coal.
            //  Proponowane wartości: F = 0.35
            //    Gold: y <= 14, przesunięcie 0,   próg 0.68
            //    Iron: y <= 26, przesunięcie 57,  próg 0.64
            //    Coal: y <= 40, przesunięcie 113, próg 0.62
            //  Jeśli rud jest za mało albo za dużo, zmień próg.
            return Block.Stone;
        }

        /// Gotowy szum 3D (0..1): Unity nie ma szumu 3D w Mathf, więc uśredniamy trzy płaszczyzny 2D.
        public static float Noise3D(float x, float y, float z)
        {
            float xy = Mathf.PerlinNoise(x, y);
            float yz = Mathf.PerlinNoise(y, z);
            float xz = Mathf.PerlinNoise(x, z);
            return (xy + yz + xz) / 3f;
        }
    }
}
