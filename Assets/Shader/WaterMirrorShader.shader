Shader "Custom/Water Mirror Full"
{
    Properties
    {
        _MainTex("Water Texture", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump" {}
        _NormalScale("Normal Strength", Range(0, 1)) = 0.2
        _WaveSpeed("Wave Speed", Float) = 1.0
        _WaveAmount("Wave Amount", Range(0, 0.1)) = 0.02
        _WaterColor("Water Color", Color) = (0.0, 0.5, 1.0, 0.5)
        _WaterDepth("Water Depth", Range(0, 1)) = 0.5
        _Opacity("Opacity", Range(0, 1)) = 0.8
        _ReflectionStrength("Reflection Strength", Range(0, 1)) = 1.0
        _FlowSpeed("Flow Speed", Float) = 0.1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS  : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
                float2 uv2          : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _NormalMap_ST;
                float _NormalScale;
                float _WaveSpeed;
                float _WaveAmount;
                float4 _WaterColor;
                float _WaterDepth;
                float _Opacity;
                float _ReflectionStrength;
                float _FlowSpeed;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.uv2 = TRANSFORM_TEX(IN.uv, _NormalMap);
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float time = _Time.y;
                
                // 法线扰动
                half4 normal1 = SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, 
                    IN.uv2 + float2(time * _FlowSpeed, 0));
                half4 normal2 = SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, 
                    IN.uv2 - float2(0, time * _FlowSpeed * 0.5));
                
                // 直接混合法线（代替BlendNormal函数）
                half3 normal = (normal1.rgb + normal2.rgb) * 0.5;
                normal = normalize(normal * 2.0 - 1.0);
                
                // 计算UV扭曲
                float2 uvDistortion = normal.xy * _WaveAmount * _NormalScale;
                
                // 应用扭曲并翻转UV的Y轴
                float2 uv = IN.uv + uvDistortion;
                uv.y = 1.0 - uv.y; // 在Shader内部翻转
                
                // 采样反射纹理
                half4 reflection = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                
                // 混合颜色
                half4 waterColor = lerp(_WaterColor, reflection, _ReflectionStrength);
                float depth = length(uvDistortion) * _WaterDepth;
                waterColor.rgb = lerp(waterColor.rgb, _WaterColor.rgb, depth);
                
                waterColor.a = _Opacity * IN.color.a;
                
                #ifdef UNITY_UI_ALPHACLIP
                clip(waterColor.a - 0.01);
                #endif
                
                return waterColor;
            }
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}