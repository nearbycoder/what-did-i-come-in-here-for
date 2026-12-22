// The one shader nearly everything in the game uses: PBR lighting, one packed detail
// texture (R albedo, GB normal, A gloss), vertex-colour AO baked in Angelo, hover glow.
Shader "WDI/Toy"
{
    Properties
    {
        _Color("Colour", Color) = (1,1,1,1)
        _Color2("Pattern Colour", Color) = (0,0,0,1)
        [NoScaleOffset] _Tex("Packed (R albedo, GB normal, A gloss)", 2D) = "grey" {}
        _Tile("Tiles per metre", Float) = 1
        _TexAmt("Texture strength", Range(0,1)) = 1
        _Bump("Bump", Range(0,3)) = 1
        _Pattern("Use pattern colour", Range(0,1)) = 0
        _Smooth("Smoothness", Range(0,1)) = 0.4
        _Metal("Metallic", Range(0,1)) = 0
        [HDR] _Emit("Emission", Color) = (0,0,0,1)
        _Glow("Hover glow", Range(0,1)) = 0
        _Rim("Rim light", Range(0,1)) = 0.12
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Color; half4 _Color2; half4 _Emit;
            float _Tile; half _TexAmt; half _Bump; half _Pattern;
            half _Smooth; half _Metal; half _Glow; half _Rim; float _Cull;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            TEXTURE2D(_Tex); SAMPLER(sampler_Tex);

            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; float3 ws:TEXCOORD1; float3 n:TEXCOORD2; half ao:TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO };

            V vert(A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.ws = TransformObjectToWorld(i.p.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.uv = i.uv * _Tile;
                o.ao = i.c.r;
                return o;
            }

            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_Tex, sampler_Tex, i.uv);
                half3 n = normalize(i.n) * (front ? 1 : -1);
                // derivative tangent frame, so nothing needs authored tangents
                float3 dp1 = ddx(i.ws), dp2 = ddy(i.ws);
                float2 d1 = ddx(i.uv), d2 = ddy(i.uv);
                float3 p2 = cross(dp2, n), p1 = cross(n, dp1);
                float3 T = p2 * d1.x + p1 * d2.x, B = p2 * d1.y + p1 * d2.y;
                float inv = rsqrt(max(max(dot(T,T), dot(B,B)), 1e-12));
                half2 nxy = (t.gb * 2 - 1) * _Bump * _TexAmt;
                n = normalize(n + (T * nxy.x + B * nxy.y) * inv);

                half m = lerp(1, t.r * 2, _TexAmt * (1 - _Pattern));
                half3 base = lerp(_Color.rgb, _Color2.rgb, _Pattern * saturate(1 - t.r) ) * m;

                half ao = lerp(1, i.ao, 0.85);
                SurfaceData s = (SurfaceData)0;
                s.albedo = saturate(base) * lerp(0.75, 1, i.ao);
                s.metallic = _Metal;
                s.smoothness = saturate(_Smooth * lerp(1, t.a * 2, _TexAmt));
                s.occlusion = ao;
                s.alpha = 1;
                InputData d = (InputData)0;
                d.positionWS = i.ws; d.positionCS = i.cs; d.normalWS = n; d.geometricNormalWS = i.n;
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                d.shadowCoord = TransformWorldToShadowCoord(i.ws);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                d.shadowMask = half4(1,1,1,1);
                d.bakedGI = SampleSH(n);
                d.preExposureMultiplier = 1;
                half4 c = UniversalFragmentPBR(d, s, false, true, false, false, true, false, true);
                half f = pow(1 - saturate(dot(n, d.viewDirectionWS)), 3);
                c.rgb += f * _Rim * ao * (d.bakedGI + 0.05) * 2 * lerp(half3(1,1,1), saturate(base * 1.8), 0.8);
                c.rgb += _Emit.rgb * lerp(1, m, 0.5);
                half pulse = 0.55 + 0.45 * sin(_Time.y * 5);
                c.rgb *= 1 + _Glow * pulse * 0.45; c.rgb += _Glow * pulse * half3(1, 0.78, 0.35) * (0.012 + f * 0.5);
                c.rgb = BlendDistanceFogColor(c.rgb, i.cs, unity_FogColor.rgb);
                return half4(c.rgb, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            float4 vert(A i) : SV_POSITION
            {
                float3 w = TransformObjectToWorld(i.p.xyz); float3 n = TransformObjectToWorldNormal(i.n);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - w);
                #else
                float3 l = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, n, l)));
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p:POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half frag(float4 p:SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 n:TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
