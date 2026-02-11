Shader "Bootcamp/UnlitColor"
{
	Properties 
	{
		_Color1 ("Color1", Color) = (1, 0.5, 0, 1)
		_Color2 ("Color2", Color) = (0.5, 1, 0, 1)
		_Transparency ("Transparency", float) = 0.5
	}
	SubShader
	{
		Tags
		{
			"RenderType" = "Transparent"
			"Queue" = "Transparent"
		}

		Pass
		{
			Name "Unlit"
			Tags { "LightMode" = "UniversalForward" }

			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			float4 _Color1;
			float4 _Color2;
			float _Transparency;

			struct Attributes 
			{
				float4 positionOS : POSITION;
			};

			struct Varyings 
			{
				float4 positionHCS : SV_POSITION;
			};

			Varyings vert (Attributes v)
			{
				Varyings o;
				float wave = sin(_Time.y + v.positionOS.x * 2.0) * 0.2;
				float4 pos = v.positionOS;
				pos.y += wave;
				o.positionHCS = TransformObjectToHClip(pos);
				return o;
			}

			float4 frag (Varyings i) : SV_Target
			{
				float t = sin(_Time.y) * 0.5 + 0.5;
				return lerp(_Color1, _Color2, t);
			}
			ENDHLSL
		}
	}
}