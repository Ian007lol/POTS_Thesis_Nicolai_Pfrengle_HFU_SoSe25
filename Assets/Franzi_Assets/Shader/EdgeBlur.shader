Shader "Custom/EdgeBlur"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _EdgeThreshold ("Edge Threshold", Float) = 0.1
        _BlurStrength ("Blur Strength", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "EdgeBlurPass"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            TEXTURE2D(_CameraDepthTexture);
            SAMPLER(sampler_CameraDepthTexture);

            float _EdgeThreshold;
            float _BlurStrength;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = TransformObjectToHClip(v.vertex);
                o.uv = v.uv;
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            float DepthDifference(float2 uv)
            {
                float depthCenter = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv);
                float depthRight = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv + float2(0.002, 0));
                float depthLeft = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv + float2(-0.002, 0));
                float depthUp = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv + float2(0, 0.002));
                float depthDown = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv + float2(0, -0.002));

                float diff = abs(depthCenter - depthRight) + abs(depthCenter - depthLeft) +
                             abs(depthCenter - depthUp) + abs(depthCenter - depthDown);

                // Amplify depth difference for more prominent edge detection
                return diff * 10.0;
            }

            float4 BlurEdges(float2 uv, float edge)
            {
                // Wider sampling offsets for a stronger blur
                float2 offsets[8] = {
                    float2(0.003, 0),
                    float2(-0.003, 0),
                    float2(0, 0.003),
                    float2(0, -0.003),
                    float2(0.004, 0.004),
                    float2(-0.004, 0.004),
                    float2(0.004, -0.004),
                    float2(-0.004, -0.004)
                };

                float4 colorSum = float4(0, 0, 0, 0);
                for (int i = 0; i < 8; i++)
                {
                    colorSum += tex2D(_MainTex, uv + offsets[i]);
                }

                float4 blurredColor = colorSum / 8.0;
                // Use smoothstep for a soft transition based on edge
                return lerp(tex2D(_MainTex, uv), blurredColor, smoothstep(0.0, 1.0, edge * _BlurStrength));
            }

            float4 frag (v2f i) : SV_Target
            {
                float edge = saturate(DepthDifference(i.screenPos.xy / i.screenPos.w) - _EdgeThreshold);
                return BlurEdges(i.uv, edge);
            }
            ENDHLSL
        }
    }
}
