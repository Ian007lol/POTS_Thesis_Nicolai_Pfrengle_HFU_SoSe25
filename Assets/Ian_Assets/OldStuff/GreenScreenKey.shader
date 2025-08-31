Shader "Custom/GreenToWhiteGradientKeyWithMask"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "black" { }
        _KeyColor ("Key Color", Color) = (0,1,0,1)  // Default green color
        _Threshold ("Threshold", Range(0, 1)) = 0.3  // Controls how strict the green is for masking
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5 // Controls how smoothly transparency applies
    }

    SubShader
    {
        Tags { "Queue" = "Overlay+1000" "RenderType" = "Transparent" } // Always on top
        Pass
        {
            ZWrite Off // Don't write to depth buffer to allow overlay to stay in front
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _KeyColor;
            float _Threshold;
            float _Smoothness;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 color = tex2D(_MainTex, i.uv);

                // Calculate distance from green to white
                half3 white = half3(1.0, 1.0, 1.0);
                half diffGreen = distance(color.rgb, _KeyColor.rgb);  // How much green is present
                half diffWhite = distance(color.rgb, white);  // How close the pixel is to white

                // Calculate transparency based on the distance to green
                float alpha = saturate((diffGreen - _Threshold) / _Smoothness);

                // Gradually reduce the transparency as the color gets closer to white
                // The closer to white, the less transparent it becomes
                alpha *= saturate(1.0 - diffWhite);

                // Remove the green component (this helps to remove the green tint in semi-transparent areas)
                color.g *= alpha;

                // Apply the transparency to the alpha channel
                color.a = alpha;

                return color;
            }
            ENDCG
        }
    }
}
