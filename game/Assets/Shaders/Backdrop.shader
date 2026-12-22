// Everything beyond the walls: gradient, drifting blobs, stars, aurora.
Shader "WDI/Backdrop"
{
    Properties { _Top("Top", Color)=(0.1,0.1,0.3,1) _Bottom("Bottom", Color)=(0.8,0.5,0.4,1) _Accent("Accent", Color)=(1,1,1,1) _Stars("Stars", Range(0,1))=0 _Aurora("Aurora", Range(0,1))=0 _Cloud("Clouds", Range(0,1))=0 _Speed("Speed", Float)=0.02 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+400" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Top,_Bottom,_Accent; half _Stars,_Aurora,_Cloud; float _Speed; CBUFFER_END
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.ws = TransformObjectToWorld(p.xyz); o.cs = TransformWorldToHClip(o.ws); return o; }
            float h21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            // noise that repeats every per units across, so the sky meets itself behind you
            float ns(float2 p, float per) { float2 i = floor(p), f = frac(p); f = f*f*(3-2*f); i.x -= per * floor(i.x / per); float r = i.x + 1 >= per ? 0 : i.x + 1; return lerp(lerp(h21(i),h21(float2(r,i.y)),f.x), lerp(h21(i+float2(0,1)),h21(float2(r,i.y+1)),f.x), f.y); }
            float fbm(float2 p, float per) { return ns(p, per)*0.5 + ns(p*2+7, per*2)*0.3 + ns(p*4+3, per*4)*0.2; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.ws - _WorldSpaceCameraPos);
                float t = saturate(d.y * 0.7 + 0.45);
                half3 c = lerp(_Bottom.rgb, _Top.rgb, smoothstep(0,1,t));
                float2 uv = float2(atan2(d.x, d.z) * 1.5915494, d.y * 2.2);
                float cl = smoothstep(0.45, 0.8, fbm(uv * 1.6 + float2(_Time.y * _Speed, 0), 16));
                c = lerp(c, _Accent.rgb, cl * _Cloud);
                float2 su = uv * 26; float r = h21(floor(su));
                float tw = 0.6 + 0.4 * sin(_Time.y * 2 + r * 40);
                c += _Stars * step(0.94, r) * smoothstep(0.28, 0.0, length(frac(su) - 0.5)) * tw * (r - 0.9) * 18;
                float a = fbm(float2(uv.x * 2.2 + _Time.y * 0.05, _Time.y * 0.07), 22);
                float band = exp(-abs(d.y - 0.18 - a * 0.35) * 7) * (0.5 + 0.5 * ns(float2(uv.x * 14, _Time.y * 0.5), 140));
                c += _Aurora * band * lerp(half3(0.1,1,0.6), half3(0.6,0.3,1), saturate(d.y * 2)) * 1.3;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
