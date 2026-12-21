// Unlit HDR colour or picture. Screens, bulbs, photos, voids.
Shader "WDI/Glow"
{
    Properties { [HDR]_Color("Colour", Color)=(1,1,1,1) [NoScaleOffset]_Tex("Picture", 2D)="white" {} _ST("Tile/Offset", Vector)=(1,1,0,0) _Glow("Hover glow", Range(0,1))=0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _Color; float4 _ST; half _Glow; CBUFFER_END
        TEXTURE2D(_Tex); SAMPLER(sampler_Tex);
        struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
        struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; };
        V vert(A i) { V o; o.cs = TransformObjectToHClip(i.p.xyz); o.uv = i.uv * _ST.xy + _ST.zw; return o; }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V i) : SV_Target { half4 t = SAMPLE_TEXTURE2D(_Tex, sampler_Tex, i.uv); return half4(t.rgb * _Color.rgb + _Glow * half3(0.25,0.18,0.06), 1); }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half frag(V i) : SV_Target { return i.cs.z; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V i) : SV_Target { return half4(0,1,0,0); }
            ENDHLSL
        }
    }
}
