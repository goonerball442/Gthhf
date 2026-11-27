Shader "Custom/Matrix2" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,0)
		_Grid ("Grid", Range(1, 50)) = 30
		_SpeedMax ("Speed Max", Range(0, 30)) = 20
		_SpeedMin ("Speed Min", Range(0, 10)) = 2
		_Density ("Density", Range(0, 30)) = 5
		_RandomnessSeed ("Randomness Seed", Range(0, 30)) = 5
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Standard
#pragma target 3.0

		fixed4 _Color;
		struct Input
		{
			float2 uv_MainTex;
		};
		
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			o.Albedo = _Color.rgb;
			o.Alpha = _Color.a;
		}
		ENDCG
	}
}