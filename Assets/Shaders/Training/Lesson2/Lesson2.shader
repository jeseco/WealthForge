Shader "Bootcamp/Lesson2"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "White" {}
		_DetailTex ("Details texture", 2D) = "Red" {}
		_DetailStrength ("Details Strength", Float) = 1
		_Color ("Tint", Color) = (1,1,1,1)
		_ScrollX ("Scroll X", Float) = 0
		_ScrollY ("Scroll Y", Float) = 0
		_Rotation ("Rotation (deg)", Float) = 0
		_Brightness ("Brightness", Float) = 1
		_ScrollSpeed ("Scroll Speed", Float) = 5
	}

	SubShader
	{
		Tags
		{
			"RenderType" = "Opaque"
			"Queue" = "Geometry"
		}

		Pass
		{
			Name "Unlit"
			Tags 
			{
				"LightMode" = "UniversalForward"
			}

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			// Properties
			TEXTURE2D(_MainTex);
			SAMPLER(sampler_MainTex);
			TEXTURE2D(_DetailTex);
			SAMPLER(sampler_DetailTex);
			float _DetailStrength;
			float4 _MainTex_ST;
			float4 _Color;
			float _ScrollX;
			float _ScrollY;
			float _Rotation;
			float _Brightness;
			float _ScrollSpeed;

			struct Attributes 
			{
				float4 positionOS : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Varyings 
			{
				float4 positionHCS : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			Varyings vert (Attributes v)
			{
				Varyings o;
				o.positionHCS = TransformObjectToHClip(v.positionOS);

				float2 uv = v.uv; 

				float ang = radians(_Rotation);
				float s = sin(ang);
				float c = cos(ang);
				float2x2 rot = float2x2(c, -s, s, c);

				uv = mul(rot, uv - 0.5) + 0.5;

				uv += float2(_ScrollX, _ScrollY) * _ScrollSpeed * _Time.y;

				uv = uv * _MainTex_ST.xy + _MainTex_ST.zw;

				o.uv = uv;
				return o;
			}

			float4 frag (Varyings i) : SV_Target
			{
				float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
				float4 detail = SAMPLE_TEXTURE2D(_DetailTex, sampler_DetailTex, i.uv * 3);
				return lerp(tex, tex * detail, _DetailStrength);
			}
			ENDHLSL
		}
	}
}