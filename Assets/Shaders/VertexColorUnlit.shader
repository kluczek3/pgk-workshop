// Prosty shader bez tekstur i oświetlenia:
//  - kolor z wierzchołków + ciemniejsza obwódka każdej ściany,
//  - tryb siatki (_Wire = 1): zostają same krawędzie trójkątów.
Shader "Workshop/VertexColorUnlit"
{
    Properties
    {
        _Grass ("Pasek trawy", Color) = (0.40, 0.63, 0.27, 1)
        _Wire ("Siatka trójkątów (0 lub 1)", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            fixed4 _Grass;
            float _Wire;

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f     { float4 pos : SV_POSITION; fixed4 color : COLOR0; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
            #if !defined(UNITY_COLORSPACE_GAMMA)
                o.color.rgb = GammaToLinearSpace(v.color.rgb);
            #endif
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // odległość od najbliższej krawędzi ściany oraz od jej przekątnej
                float e = min(min(i.uv.x, 1 - i.uv.x), min(i.uv.y, 1 - i.uv.y));
                float d = abs(i.uv.x - i.uv.y) * 0.7071;

                if (_Wire > 0.5)
                {
                    float2 fw = fwidth(i.uv);
                    float px = max(fw.x, fw.y) * 1.5;      // grubość linii ok. 1,5 piksela
                    clip(px - min(e, d));                  // poza linią odrzucamy piksel
                    return fixed4(lerp(i.color.rgb, fixed3(1, 1, 1), 0.4), 1);
                }

                fixed3 col = i.color.rgb;
                if (i.color.a < 0.99 && i.uv.y > 0.75)
                    col = _Grass.rgb * i.color.a;          // pasek trawy; alfa niesie cieniowanie ściany

                col *= lerp(0.55, 1.0, smoothstep(0.03, 0.07, e));   // obwódka = ciemniejsza wersja koloru
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}