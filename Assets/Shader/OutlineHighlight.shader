// Outline Highlight: an add-on material that draws a constant-width outline
// around any mesh, whatever its main material. Add it as an extra material
// slot on the renderer (or from code) to highlight a selection, a hovered
// object or a pickup. URP 17 (Unity 6). Scripts For Unity, MIT licensed.
Shader "Scripts For Unity/Outline Highlight"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (1, 0.75, 0.2, 1)
        _OutlineWidth ("Width (pixels)", Range(0, 12)) = 3
        _PulseSpeed ("Pulse Speed", Range(0, 6)) = 0
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.5
    }

    SubShader
    {
        // Drawn with the transparent objects, after every opaque surface has
        // written depth, so only the part outside the silhouette shows
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
                float _PulseSpeed;
                float _PulseAmount;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            float SfuPulse()
            {
                return (sin(_Time.y * _PulseSpeed * TWO_PI) * 0.5 + 0.5) * _PulseAmount * step(0.0001, _PulseSpeed);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                float4 positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float2 normalCS = TransformWorldToHClipDir(normalWS).xy;
                float2 direction = normalize(normalCS + float2(0.00001, 0.00001));

                // Push out by a fixed number of screen pixels at any distance
                float width = _OutlineWidth * (1.0 + SfuPulse());
                positionCS.xy += direction * width * 2.0 / _ScreenParams.xy * positionCS.w;
                output.positionCS = positionCS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(_OutlineColor.rgb, _OutlineColor.a * (1.0 - SfuPulse() * 0.5));
            }
            ENDHLSL
        }
    }

    FallBack Off
}
