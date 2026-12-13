Shader "Custom/MalusFilter"
{
    Properties
    {
        [Enum(Normal,0,NoirEtBlanc,1,Sepia,2,Sobel,3)] _FilterMode ("Mode du filtre", Float) = 0
        _Intensity ("Intensité", Range(0, 1)) = 1.0
        _SobelThickness ("Épaisseur Sobel", Range(0.5, 4.0)) = 1.2
        _SobelStrength ("Force Sobel", Range(0.5, 5.0)) = 2.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 100
        ZWrite Off
        Cull Off
        ZTest Always

        Pass
        {
            Name "MalusFilterPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _FilterMode;
            float _Intensity;
            float _SobelThickness;
            float _SobelStrength;

            float GetLuminance(float3 color)
            {
                return dot(color, float3(0.299, 0.587, 0.114));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;

                half4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                int mode = (int)round(_FilterMode);

                if (mode == 0 || _Intensity <= 0.001)
                    return col;

                float3 result = col.rgb;

                if (mode == 1)
                {
                    float color = (col.r + col.b + col.b) / 3;
                    result = float3(color, color, color);
                }
                else if (mode == 2)
                {
                    result.r = saturate(dot(col.rgb, float3(0.393, 0.769, 0.189)));
                    result.g = saturate(dot(col.rgb, float3(0.349, 0.686, 0.168)));
                    result.b = saturate(dot(col.rgb, float3(0.272, 0.534, 0.131)));
                }
                else if (mode == 3)
                {
                    float2 texel = _SobelThickness / _ScreenParams.xy;

                    float tl = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-1,  1)).rgb);
                    float t  = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2( 0,  1)).rgb);
                    float tr = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2( 1,  1)).rgb);
                    float l  = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-1,  0)).rgb);
                    float r  = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2( 1,  0)).rgb);
                    float bl = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-1, -1)).rgb);
                    float b  = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2( 0, -1)).rgb);
                    float br = GetLuminance(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2( 1, -1)).rgb);

                    float gx = -tl - 2.0 * l - bl + tr + 2.0 * r + br;
                    float gy = -tl - 2.0 * t - tr + bl + 2.0 * b + br;
                    float edge = saturate(sqrt(gx * gx + gy * gy) * _SobelStrength);

                    result = lerp(float3(0.05, 0.05, 0.08), float3(1.0, 0.95, 0.85), edge);
                }

                return half4(lerp(col.rgb, result, _Intensity), col.a);
            }
            ENDHLSL
        }
    }
}