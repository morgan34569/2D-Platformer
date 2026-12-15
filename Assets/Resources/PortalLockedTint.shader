Shader "Game/PortalLockedTint"
{
 Properties { [PerRendererData] _MainTex("Sprite",2D)="white"{} _Locked("Locked",Range(0,1))=0 }
 SubShader
 {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
   struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
    float _Locked;
   CBUFFER_END
   Varyings vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.uv=v.uv;o.color=v.color;return o;}
   half4 frag(Varyings v):SV_Target
   {
    half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,v.uv)*v.color;
    // Select blue/cyan portal energy; stone, foliage and the white core keep their colours.
    half mask=saturate((c.b-c.r)*5)*step(c.g*.85,c.b)*step(c.r*1.1,c.g);
    half light=max(c.r,max(c.g,c.b));
    half3 red=half3(light,light*.12,light*.08);
    c.rgb=lerp(c.rgb,red,mask*_Locked);return c;
   }
   ENDHLSL
  }
 }
}
