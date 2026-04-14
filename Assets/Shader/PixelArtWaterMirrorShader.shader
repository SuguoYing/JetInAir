Shader "Custom/Pixel Art Water Mirror"
{
    Properties
    {
        _MainTex ("Reflection Texture", 2D) = "white" {}
        _DistortionTex ("Distortion Texture", 2D) = "white" {}
        _PixelSize ("Pixel Size", Range(1, 20)) = 4
        _DistortionStrength ("Distortion Strength", Range(0, 0.1)) = 0.02
        _WaveSpeed ("Wave Speed", Range(0, 2)) = 0.5
        _ColorCount ("Color Count", Range(2, 16)) = 8
        _ReflectionIntensity ("Reflection Intensity", Range(0, 1)) = 0.7
        _WaterColor ("Water Color", Color) = (0.2, 0.4, 0.8, 1)
        _HighlightColor ("Highlight Color", Color) = (0.8, 0.9, 1.0, 1)
        _DitherPattern ("Dither Pattern", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "PixelArtWater"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 distortionUV : TEXCOORD1;
                float4 color : COLOR;
                float3 worldPos : TEXCOORD2;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_DistortionTex);
            SAMPLER(sampler_DistortionTex);
            TEXTURE2D(_DitherPattern);
            SAMPLER(sampler_DitherPattern);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _DistortionTex_ST;
                float4 _DitherPattern_ST;
                float _PixelSize;
                float _DistortionStrength;
                float _WaveSpeed;
                float _ColorCount;
                float _ReflectionIntensity;
                float4 _WaterColor;
                float4 _HighlightColor;
            CBUFFER_END

            // 像素化函数
            float2 PixelateUV(float2 uv, float pixelSize)
            {
                float2 pixelatedUV = uv;
                float2 resolution = float2(_ScreenParams.x / pixelSize, _ScreenParams.y / pixelSize);
                
                pixelatedUV *= resolution;
                pixelatedUV = floor(pixelatedUV);
                pixelatedUV /= resolution;
                
                return pixelatedUV;
            }

            // 颜色量化函数 - 将颜色限制在有限的调色板中
            float3 QuantizeColor(float3 color, float colorCount)
            {
                color = saturate(color);
                color = floor(color * colorCount) / colorCount;
                return color;
            }

            // 有序抖动函数 - 用于在有限的颜色中创建平滑过渡的错觉
            float OrderedDither(float2 uv, float brightness)
            {
                float2 ditherUV = uv * _DitherPattern_ST.xy;
                float ditherValue = SAMPLE_TEXTURE2D(_DitherPattern, sampler_DitherPattern, ditherUV).r;
                return step(ditherValue, brightness);
            }

            // 波浪函数 - 为像素艺术风格简化的波浪
            float PixelWave(float2 position, float time)
            {
                // 简化的波浪计算，适合像素风格
                float wave = sin(position.x * 4.0 + time * _WaveSpeed) * 0.1;
                wave += sin(position.y * 3.0 + time * _WaveSpeed * 1.3) * 0.05;
                return wave * 0.5 + 0.5; // 归一化到0-1范围
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                // 应用简化的波浪效果到顶点
                float3 positionOS = input.positionOS.xyz;
                float time = _Time.y;
                
                // 为像素风格使用简化的波浪
                positionOS.y += PixelWave(positionOS.xz, time) * 0.1;
                
                VertexPositionInputs vertexInput = GetVertexPositionInputs(positionOS);
                output.positionHCS = vertexInput.positionCS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.distortionUV = TRANSFORM_TEX(input.uv, _DistortionTex);
                output.color = input.color;
                output.worldPos = vertexInput.positionWS;
                
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float time = _Time.y;
                
                // 像素化UV
                float2 pixelUV = PixelateUV(input.uv, _PixelSize);
                float2 pixelDistortionUV = PixelateUV(input.distortionUV, _PixelSize * 2.0); // 使用更大的像素大小用于扭曲
                
                // 采样扭曲纹理 - 为像素风格简化
                float2 distortion = SAMPLE_TEXTURE2D(_DistortionTex, sampler_DistortionTex, 
                    pixelDistortionUV + float2(time * 0.2, 0)).rg * 2.0 - 1.0;
                
                // 简化的扭曲效果
                float2 totalDistortion = distortion * _DistortionStrength;
                
                // 翻转UV实现镜像效果
                float2 reflectionUV = pixelUV;
                reflectionUV.y = 1.0 - reflectionUV.y;
                
                // 应用扭曲
                reflectionUV += totalDistortion;
                
                // 采样反射纹理
                half4 reflection = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, reflectionUV);
                
                // 像素波浪效果
                float wavePattern = PixelWave(input.worldPos.xz, time);
                
                // 计算像素化的水色
                float3 baseWaterColor = _WaterColor.rgb;
                float3 quantizedWater = QuantizeColor(baseWaterColor, _ColorCount);
                
                // 添加波浪高光
                float highlight = step(0.7, wavePattern);
                float3 waterColor = lerp(quantizedWater, _HighlightColor.rgb, highlight * 0.3);
                
                // 使用有序抖动创建颜色过渡
                float dither = OrderedDither(pixelUV, wavePattern);
                waterColor = lerp(waterColor * 0.8, waterColor, dither);
                
                // 混合反射和水色
                float reflectionStrength = _ReflectionIntensity * (1.0 - wavePattern * 0.5);
                half4 finalColor = half4(lerp(waterColor, reflection.rgb, reflectionStrength), _WaterColor.a);
                
                // 添加像素风格的水面轮廓
                float pixelOutline = step(0.95, frac(pixelUV.x * _ScreenParams.x / _PixelSize)) + 
                                   step(0.95, frac(pixelUV.y * _ScreenParams.y / _PixelSize));
                finalColor.rgb = lerp(finalColor.rgb, finalColor.rgb * 0.7, pixelOutline * 0.3);
                
                return finalColor * input.color;
            }
            ENDHLSL
        }
    }

    // 回退Shader，用于不支持某些功能的平台
    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _PixelSize;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // 简化的像素化版本
                float2 pixelUV = floor(i.uv * _PixelSize) / _PixelSize;
                fixed4 col = tex2D(_MainTex, float2(pixelUV.x, 1.0 - pixelUV.y));
                return col;
            }
            ENDCG
        }
    }
}