Shader "Containment/AnomalyLiquid"
{
    Properties
    {
        [HideInInspector]
        _Field ("Field", 2D) = "black" {}

        [HDR] _InfectedColor ("Infected", Color) =
            (0.37, 0.04, 1.0, 1)

        [HDR] _CriticalColor ("Critical", Color) =
            (1.0, 0.22, 0.02, 1)

        [HDR] _SpawningColor ("Spawning", Color) =
            (1.0, 0.012, 0.075, 1)

        _FlowSpeed ("Flow Speed", Float) = 1.2
        _Distortion ("Distortion", Range(0, 2)) = 1
        _Glow ("Glow", Range(0, 5)) = 2.5
        _Veins ("Veins", Range(0, 2)) = 0.4
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent-10"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            TEXTURE2D(_Field);
            SAMPLER(sampler_Field);

            CBUFFER_START(UnityPerMaterial)

                float4 _Grid;

                float4 _InfectedColor;
                float4 _CriticalColor;
                float4 _SpawningColor;

                float _FlowSpeed;
                float _Distortion;
                float _Glow;
                float _Veins;

            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionCS =
                    TransformWorldToHClip(output.positionWS);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.positionWS.xz;

                float t = _Time.y * _FlowSpeed;

                float2 distortion;

                distortion.x =
                    0.075 * sin(3.2 * p.y + t) +
                    0.035 * sin(7 * p.x + 4 * p.y - t);

                distortion.y =
                    0.075 * sin(3.2 * p.x - t) +
                    0.035 * sin(7 * p.y - 4 * p.x + t);

                float2 q = p + distortion * _Distortion;

                float2 gridPosition =
                    q - _Grid.xy + 0.5;

                float2 cell = floor(gridPosition);

                float2 fraction = smoothstep(
                    0.0,
                    1.0,
                    frac(gridPosition));

                float2 uv =
                    (cell + fraction + 0.5) * _Grid.zw;

                float3 field =
                    SAMPLE_TEXTURE2D(
                        _Field,
                        sampler_Field,
                        uv).rgb;

                float density =
                    field.r + field.g + field.b;

                float alpha =
                    smoothstep(0.51, 0.61, density);

                float edge =
                    1.0 - smoothstep(0.55, 0.85, density);

                float3 baseColor =
                    field.r * _InfectedColor.rgb +
                    field.g * _CriticalColor.rgb +
                    field.b * _SpawningColor.rgb;

                baseColor /= max(density, 0.001);

                float wave = sin(
                    5 * q.x +
                    3 * q.y +
                    1.6 * t +
                    2.2 * sin(
                        3 * q.y -
                        t +
                        sin(4 * q.x - t)));

                float veins =
                    pow(saturate(1.0 - abs(wave)), 5.0);

                float brightness =
                    0.26 +
                    0.1 * wave +
                    _Veins * veins +
                    edge * _Glow;

                float3 color = baseColor * brightness;

                color +=
                    edge * edge * edge * 0.25;

                color +=
                    veins * veins * veins * 0.035;

                return half4(color, alpha);
            }

            ENDHLSL
        }
    }
}