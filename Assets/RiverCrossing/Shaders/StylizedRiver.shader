Shader "RiverCrossing/StylizedRiver"
{
    Properties
    {
        _BaseColor("Water", Color) = (0.06,0.57,0.73,1)
        _LightColor("Ripples", Color) = (0.42,0.88,0.92,1)
        _FlowTime("Flow clock", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "River"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float fog : TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor, _LightColor;
            float _FlowTime;
            CBUFFER_END
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.world);
                o.fog = ComputeFogFactor(o.positionCS.z); return o;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            half4 frag(Varyings i) : SV_Target
            {
                float2 uv = i.world.xz;
                uv.y += _FlowTime * .32;
                float2 cells = uv * 1.15;
                float facetSide = step(frac(cells.x), frac(cells.y));
                float facet = hash(floor(cells) + facetSide * 17);
                half3 color = lerp(_BaseColor.rgb * .95, _BaseColor.rgb * 1.06, facet);
                float warp = sin(uv.x * 1.3 + sin(uv.y * .8)) * .5;
                float wave = abs(sin(uv.y * 3.1 + warp + sin(uv.x * 2.2) * .36));
                float foam = (1 - smoothstep(.02, .11, wave)) * smoothstep(.36,.75,sin(uv.x * 1.6 + uv.y * .3));
                color = lerp(color, _LightColor.rgb, foam * .65);
                float glint = pow(saturate(sin(uv.x * 1.7) * sin(uv.y * 2.3 + _FlowTime)), 80);
                color += glint * .16;
                return half4(MixFog(color, i.fog),1);
            }
            ENDHLSL
        }
    }
}
