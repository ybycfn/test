Shader "Custom/IceTrail"
{
    Properties
    {
        _MainTex ("Ice Texture", 2D) = "white" {}
        _NoiseTex ("Dissolve Noise", 2D) = "white" {}

        _ScrollSpeed ("UV Scroll Speed", Float) = 0.2
        _Dissolve ("Dissolve Amount", Range(0,1)) = 0.3
        _EdgeColor ("Edge Color", Color) = (0.3,0.6,1,1)
        _EdgeWidth ("Edge Width", Range(0,1)) = 0.2

        _EmissionColor ("Emission Color", Color) = (0.3,0.7,1,1)
        _EmissionPower ("Emission Power", Float) = 2.0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        CGPROGRAM
        #pragma surface surf Standard alpha:fade

        sampler2D _MainTex;
        sampler2D _NoiseTex;
        float _ScrollSpeed;
        float _Dissolve;
        float4 _EdgeColor;
        float _EdgeWidth;

        float4 _EmissionColor;
        float _EmissionPower;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_NoiseTex;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // UV 运动
            float2 uv = IN.uv_MainTex;
            uv.x += _Time.y * _ScrollSpeed;

            fixed4 col = tex2D(_MainTex, uv);

            // Dissolve 计算
            float noise = tex2D(_NoiseTex, IN.uv_NoiseTex).r;
            float dissolveMask = step(_Dissolve, noise); // 0 or 1

            // 边缘宽度
            float edge = smoothstep(_Dissolve, _Dissolve + _EdgeWidth, noise);

            // 基础颜色 + 边缘蓝光
            fixed4 finalColor = col;
            finalColor.rgb = lerp(_EdgeColor.rgb, col.rgb, edge);

            // 应用 mask
            finalColor.a *= dissolveMask;

            // ======= ★ Emission 计算（核心）★ =======
            // 边缘越亮 → 发光越强
            float edgeGlow = 1 - edge;  // 边缘处1，中间0
            float3 emission = _EmissionColor.rgb * edgeGlow * _EmissionPower;

            o.Albedo = finalColor.rgb;
            o.Emission = emission; // HDR emission → Bloom 生效！
            o.Alpha = finalColor.a;
        }
        ENDCG
    }
}
