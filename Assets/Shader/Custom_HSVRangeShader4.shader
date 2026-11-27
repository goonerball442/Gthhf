Shader "Custom/HSVRangeShader4" {
	Properties {
		_MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Alpha Color Key", Vector) = (0,0,0,1)
		_HSVRangeMin ("HSV Affect Range Min", Range(0, 1)) = 0
		_HSVRangeMax ("HSV Affect Range Max", Range(0, 1)) = 1
		_HSVAAdjust ("HSVA Adjust", Vector) = (0,0,0,0)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		_Speed ("Speed", Float) = 1
		_Scale ("Scale", Float) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Standard
#pragma target 3.0

		sampler2D _MainTex;
		fixed4 _Color;
		struct Input
		{
			float2 uv_MainTex;
		};
		
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
}