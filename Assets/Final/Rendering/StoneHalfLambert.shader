Shader "CrystalSanctuary/StoneHalfLambert" {
 Properties { _BaseMap("Base Map",2D)="white" {} _BaseColor("Base Color",Color)=(1,1,1,1) [HDR]_Glow("Glow",Color)=(0,0.7,1,1) }
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
 Pass { Tags { "LightMode"="UniversalForward" } Cull Back ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseMap_ST; float4 _BaseColor; float4 _Glow;
 CBUFFER_END
 struct A {float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0;};
 struct V {float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; float3 normalWS:TEXCOORD1; float2 uv:TEXCOORD2;};
 V vert(A a){ V o; o.positionWS=TransformObjectToWorld(a.positionOS.xyz); o.positionCS=TransformWorldToHClip(o.positionWS); o.normalWS=TransformObjectToWorldNormal(a.normalOS); o.uv=TRANSFORM_TEX(a.uv,_BaseMap); return o; }
 half4 frag(V i):SV_Target { float3 n=normalize(i.normalWS); float3 v=GetWorldSpaceNormalizeViewDir(i.positionWS); Light light=GetMainLight(); float3 l=normalize(light.direction); float4 surface=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*_BaseColor; float d=dot(n,l)*0.5+0.5; d=d*d; float3 col=surface.rgb*(0.32+0.68*d)*light.color + surface.rgb*float3(0.10,0.16,0.23)*(1-d); return half4(col,1); }
 ENDHLSL
 } } }
