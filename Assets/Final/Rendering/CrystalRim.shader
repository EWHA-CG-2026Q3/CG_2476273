Shader "CrystalSanctuary/CrystalRim" {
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
 half4 frag(V i):SV_Target { float3 n=normalize(i.normalWS); float3 v=GetWorldSpaceNormalizeViewDir(i.positionWS); Light light=GetMainLight(); float3 l=normalize(light.direction); float4 surface=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*_BaseColor; float d=saturate(dot(n,l)); float spec=pow(saturate(dot(n,normalize(l+v))),48); float rim=pow(1-saturate(dot(n,v)),3); float3 col=surface.rgb*(0.42+d*0.58)*light.color + spec*light.color*0.8 + _Glow.rgb*(0.65+rim*1.7); return half4(col,1); }
 ENDHLSL
 } } }
