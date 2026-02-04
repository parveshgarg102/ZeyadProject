Shader "Custom/URP/Hologram"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0, 1, 1, 1)
        _MainTex ("Texture", 2D) = "white" {}
        _ScanSpeed ("Scan Speed", Float) = 2
        _ScanIntensity ("Scan Intensity", Float) = 0.4
        _FresnelPower ("Fresnel Power", Float) = 3
        _GlowIntensity ("Glow Intensity", Float) = 1.5
        _Alpha ("Alpha", Range(0,1)) = 0.6
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
            "Queue"="Transparent"
        }

        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS    : TEXCOORD0;
                float3 viewDirWS   : TEXCOORD1;
                float2 uv          : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _BaseColor;
            float _ScanSpeed;
            float _ScanIntensity;
            float _FresnelPower;
            float _GlowIntensity;
            float _Alpha;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = normalize(_WorldSpaceCameraPos - TransformObjectToWorld(IN.positionOS.xyz));
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float fresnel = pow(1 - saturate(dot(IN.normalWS, IN.viewDirWS)), _FresnelPower);

                float scan = sin((IN.positionHCS.y * 0.1 + _Time.y * _ScanSpeed) * 20);
                scan = saturate(scan) * _ScanIntensity;

                float4 tex = tex2D(_MainTex, IN.uv);
                float glow = fresnel * _GlowIntensity;

                float alpha = saturate(_Alpha + fresnel + scan);

                return float4(_BaseColor.rgb * (tex.rgb + glow), alpha);
            }
            ENDHLSL
        }
    }
}
