// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

// Simplified VertexLit shader. Differences from regular VertexLit one:
// - no per-material color
// - no specular
// - no emission

Shader "N3DS/Simple Alpha" {
Properties {
    _MainTex ("Base (RGBA)", 2D) = "white" {}
}

SubShader {
    Tags { "Queue"="Transparent" "RenderType"="Transparent" }
    LOD 80
    
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"

        struct appdata_t {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 texcoord : TEXCOORD0;
            float2 texcoord1 : TEXCOORD1;
        };

        struct v2f {
            float4 pos : POSITION;
            float2 uv : TEXCOORD0;
            float2 uv1 : TEXCOORD1;
        };

        sampler2D _MainTex;
        // sampler2D unity_Lightmap;
        float4 _MainTex_ST;

        v2f vert (appdata_t v) {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.uv1 = v.texcoord1;
            return o;
        }

        half4 frag (v2f i) : SV_Target {
            half4 mainTex = tex2D(_MainTex, i.uv);
            half4 lightmap = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uv1);
            return mainTex * lightmap;
        }
        ENDCG
    }
}
}