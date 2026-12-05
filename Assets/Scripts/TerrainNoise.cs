using UnityEngine;

namespace Workshop
{
    /// ZADANIE 1 (5 min): wysokość terenu z szumu fBm (kilka oktaw zamiast jednej warstwy).
    public static class TerrainNoise
    {
        public const float BaseHeight = 34f;   // średnia wysokość terenu
        public const float Amplitude = 7f;     // o ile teren może odbiegać od średniej w najbardziej górzystym miejscu

        /// Wysokość terenu w kolumnie (x, z).
        public static float HeightAt(int x, int z, int seed, int octaves, float frequency)
        {
            // Mathf.PerlinNoise nie ma ziarna, więc przesuwamy współrzędne o liczby zależne od seeda.
            float ox = (seed * 7919) & 1023;
            float oz = (seed * 104729) & 1023;

            // Wersja startowa: jedna warstwa szumu. Teren jest pagórkowaty, ale gładki,
            // a przyciski oktaw w menu niczego nie zmieniają.
            float n = Mathf.InverseLerp(0.2f, 0.8f, Mathf.PerlinNoise(x * frequency + ox, z * frequency + oz));   // 0..1

            // TODO: zamień powyższą linię na sumę `octaves` oktaw (fBm):
            //  1. zacznij od f = frequency, amp = 1, suma = 0, total = 0
            //  2. w pętli po oktawach: suma += Mathf.PerlinNoise(x * f + ox, z * f + oz) * amp
            //     total += amp, następnie amp *= 0.5f (persistence), f *= 2f (lacunarity)
            //  3. n = Mathf.InverseLerp(0.2f, 0.8f, suma / total)

            return BaseHeight + (n - 0.5f) * 2f * Amplitude * Relief(x, z, seed);
        }

        /// GOTOWE: maska rzeźby terenu. Wolny szum daje mnożnik amplitudy:
        /// małe wartości = prawie płaska równina, duże = wyraźne pagórki. Zależy od seeda.
        public static float Relief(int x, int z, int seed)
        {
            float ox = (seed * 15485863) & 1023;
            float oz = (seed * 32452843) & 1023;
            float m = Mathf.PerlinNoise(x * 0.05f + ox + 0.5f, z * 0.05f + oz + 0.5f);   // 0..1, zmienia się powoli
            float t = Mathf.InverseLerp(0.35f, 0.65f, m);                                // rozciągamy typowy zakres do 0..1
            return Mathf.Lerp(0.1f, 1.2f, t);                                            // mnożnik amplitudy
        }
    }
}