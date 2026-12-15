Shader "Game/FireFlowerYellow"
{
 Properties { [PerRendererData] _MainTex("Sprite",2D)="white"{} }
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
   struct A{float4 positionOS:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct V{float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   V vert(A v){V o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.uv=v.uv;o.color=v.color;return o;}
   half4 frag(V v):SV_Target{half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,v.uv)*v.color;half mask=saturate((c.r-max(c.g,c.b))*5);c.rgb=lerp(c.rgb,half3(c.r,c.r*.85,c.r*.08),mask);return c;}
   ENDHLSL
  }
 }
}
