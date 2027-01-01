Shader "Stack and Slide/Board Tile"
{
    Properties
    {
        [MainColor] _Color ("Tile color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct Interpolators
            {
                float4 position : SV_POSITION;
                fixed shade : TEXCOORD0;
            };

            Interpolators vert(appdata_base v)
            {
                Interpolators output;
                output.position = UnityObjectToClipPos(v.vertex);
                // Preserve a visible corner between the planes even without ambient light.
                float3 axis = abs(UnityObjectToWorldNormal(v.normal));
                output.shade = dot(axis * axis, float3(0.90, 1.0, 0.80));
                return output;
            }

            fixed4 frag(Interpolators input) : SV_Target
            {
                return fixed4(_Color.rgb * input.shade, 1);
            }
            ENDCG
        }
    }
}
