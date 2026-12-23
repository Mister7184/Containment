Shader "Containment/AnomalyRelief"
{
    Properties
    {
        [HideInInspector] _Field("Field", 2D) = "black" {}
        [HideInInspector] _Grid("Grid", Vector) = (0,0,1,1)
        _Height("Height", Range(0,2)) = 0.16
        _Rim("Edge intensity", Range(0,3)) = 1.05
        [HDR] _Infected("Infected", Color) = (0.63,0.22,1,1)
        [HDR] _Critical("Critical", Color) = (1,0.47,0.1,1)
        [HDR] _Spawning("Spawning", Color) = (1,0.08,0.32,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Field);
            SAMPLER(sampler_Field);
            CBUFFER_START(UnityPerMaterial)
                float4 _Grid;
                float4 _Infected;
                float4 _Critical;
                float4 _Spawning;
                float _Height;
                float _Rim;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            float3 FieldAt(float2 p, float t)
            {
                float2 q = p + 0.06 * sin(3.2 * p.yx + float2(t, -t))
                             + 0.025 * sin(7.0 * p.xy + 4.0 * p.yx - t);
                float2 g = q - _Grid.xy + 0.5;
                float2 f = frac(g);
                float2 uv = (floor(g) + f * f * (3.0 - 2.0 * f) + 0.5) * _Grid.zw;
                return SAMPLE_TEXTURE2D_LOD(_Field, sampler_Field, uv, 0).rgb;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS);
                float t = _Time.y;
                float3 field = FieldAt(world.xz, t);
                float d = field.r + field.g + field.b;
                float wave = 0.86 + 0.08 * sin(world.x * 4.0 + t * 1.7)
                                  + 0.06 * cos(world.z * 5.0 - t);
                float bulge = 0.56 + 0.21 * field.g + 0.44 * field.b;
                world.y += _Height * smoothstep(0.54, 0.97, d) * bulge * wave;
                o.positionWS = world;
                o.positionCS = TransformWorldToHClip(world);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.positionWS.xz;
                float t = _Time.y;
                float3 field = FieldAt(p, t);
                float d = field.r + field.g + field.b;
                float3 n = normalize(cross(ddy(i.positionWS), ddx(i.positionWS)));
                n *= n.y < 0.0 ? -1.0 : 1.0;
                clip(d - 0.51);

                float3 color = (_Infected.rgb * field.r + _Critical.rgb * field.g
                              + _Spawning.rgb * field.b) / max(0.001, d);
                float rim = 1.0 - smoothstep(0.52, 0.83, d);
                float phase = p.x * 4.0 + p.y * 3.0 + t + 2.0 * sin(p.y * 3.0 - t);
                float vein = pow(saturate(1.0 - abs(sin(phase))), 5.0);
                float3 eye = normalize(_WorldSpaceCameraPos.xyz - i.positionWS);
                float edge = pow(1.0 - saturate(dot(n, eye)), 3.0);
                float pulse = field.b * (0.5 + 0.5 * sin(7.0 * t));
                float glow = 0.26 + vein * 0.18 + rim * _Rim + pulse * 0.18;
                return half4(color * glow + (0.10 * rim * rim + 0.18 * edge), 1.0);
            }
            ENDHLSL
        }
    }
}