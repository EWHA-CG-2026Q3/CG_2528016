// [기말] ⑤ 조명 2: 3색 띠 툰 + 또렷한 하이라이트
// 바탕: 수업의 S20_MyToon (확산광을 floor로 끊기)과 S20_PhongStep10_BlinnPhong
// 수업과 다른 점 (보고서 3. 기법 상세에 옮겨 적을 것)
//   1) 수업은 밝기만 끊어 Base Color에 곱함 -> 여기서는 끊은 값(band, 0~1을 _ToonSteps 등분)으로
//      그늘색 -> 중간색 -> 밝은색을 고르는 "색 띠"를 만듦 (띠마다 다른 색)
//   2) 띠의 수가 달라도 마지막 띠가 정확히 1이 되도록 (steps-1)로 나눔 (수업은 steps로 나눠 가장 밝은 띠가 1이 못 됨)
//   3) 반사광을 step(_SpecThreshold, specular)로 끊어 경계가 또렷한 점으로
Shader "CG/Final_ToonTwoTone"
{
    Properties
    {
        _ShadowColor ("Shadow Color", Color) = (0.35, 0.25, 0.55, 1)
        _MidColor ("Mid Color", Color) = (0.9, 0.6, 0.8, 1)
        _LitColor ("Lit Color", Color) = (1, 0.93, 0.95, 1)
        _ToonSteps ("Toon Steps", Range(2, 6)) = 3
        _LightInfluence ("Light Color Influence", Range(0, 1)) = 0.5
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 1024)) = 128
        _SpecThreshold ("Specular Threshold", Range(0.1, 0.95)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _ShadowColor;
            float4 _MidColor;
            float4 _LitColor;
            float _ToonSteps;
            float _LightInfluence;
            float4 _SpecularColor;
            float _Shininess;
            float _SpecThreshold;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;
                float3 V = normalize(GetCameraPositionWS() - input.positionWS);
                float3 H = normalize(L + V);

                // 확산광의 밝기를 _ToonSteps개의 띠로 끊고, 0~1 사이 값(band)으로 되돌림
                float diffuse = max(0, dot(N, L));
                float stepIndex = min(floor(diffuse * _ToonSteps), _ToonSteps - 1);
                float band = stepIndex / (_ToonSteps - 1);

                // 띠 값으로 그늘색 -> 중간색 -> 밝은색을 고름
                float3 low = lerp(_ShadowColor.rgb, _MidColor.rgb, saturate(band * 2));
                float3 surface = lerp(low, _LitColor.rgb, saturate(band * 2 - 1));

                // 빛의 색을 조금만 섞음
                float3 lightTint = lerp(float3(1, 1, 1), mainLight.color, _LightInfluence);
                float3 color = surface * lightTint;

                // 경계가 또렷한 하이라이트
                float specular = pow(max(0, dot(N, H)), _Shininess);
                color += _SpecularColor.rgb * step(_SpecThreshold, specular);

                return float4(color, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
    }
}
