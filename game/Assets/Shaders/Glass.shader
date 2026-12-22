Shader "WDI/Glass"
{
    Properties { _Color("Colour (a = body)", Color) = (0.8,0.95,1,0.12) [HDR]_Emit("Emission", Color)=(0,0,0,1) _Glow("Hover glow", Range(0,1))=0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Color; half4 _Emit; half _Glow; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 n:TEXCOORD0; float3 ws:TEXCOORD1; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target
            {
                half3 n = normalize(i.n), v = GetWorldSpaceNormalizeViewDir(i.ws);
                half f = pow(1 - saturate(dot(n, v)), 3);
                half3 r = GlossyEnvironmentReflection(reflect(-v, n), 0.08, 1);
                Light l = GetMainLight();
                half spec = pow(saturate(dot(n, normalize(l.direction + v))), 120) * 1.5;
                half a = saturate(_Color.a + f * 0.35);
                half3 c = _Color.rgb * (SampleSH(n) + 0.15) * _Color.a + r * (0.08 + f * 0.7) + spec * l.color + _Emit.rgb;
                c += _Glow * half3(1,0.78,0.35) * (0.05 + f * 0.6);
                return half4(c, a);
            }
            ENDHLSL
        }
    }
}
