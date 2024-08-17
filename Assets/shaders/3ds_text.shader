Shader "N3DS/GUI/Text Shader" {
       Properties {
              _MainTex ("Font Texture", 2D) = "white" {}
              _Color ("Text Color", Color) = (1,1,1,1)
       }
       SubShader {
              Tags{ "QUEUE" = "Transparent" "IGNOREPROJECTOR" = "true" "RenderType" = "Transparent" }

              ZWrite Off
              Lighting Off
              Fog { Mode Off }

              Blend SrcAlpha OneMinusSrcAlpha

              Pass {
                     // Use the alpha channel of the texture to mask the color
                     SetTexture[_MainTex]{
                           constantColor[_Color]
                           Combine texture alpha * constant
                     }
              }
       }
       Fallback "GUI/Text Shader"
}