// [기말] ⑤ 조명 1: Half Lambert + 그늘색 + 림이 합쳐진 Blinn-Phong
// 바탕: 수업의 S20_PhongStep10_BlinnPhong (확산광, 주변광, Blinn-Phong 반사광, 림은 S20 실습 3)
// 수업과 다른 점 (보고서 3. 기법 상세에 옮겨 적을 것)
//   1) 확산광: max(0, N·L) -> pow(N·L * 0.5 + 0.5, _HalfPower)  (Half Lambert: 빛을 등진 면도 완전히 까맣지 않고 부드럽게 이어짐)
//   2) 표면색: 하나의 Base Color -> 그늘색(_ShadowTint)과 밝은색(_BaseColor)을 확산광의 밝기로 섞음 (밝은 면과 어두운 면에 다른 색)
//   3) 림: 빛과 무관하던 림에 _RimColor를 더하되 HDR 값이라 Bloom으로 번짐
Shader "CG/Final_HalfLambertRim"
{
    Properties
    {
        _BaseColor ("Base Color (밝은 면)", Color) = (1, 0.88, 0.93, 1)
        _ShadowTint ("Shadow Tint (어두운 면)", Color) = (0.72, 0.55, 0.85, 1)
        _Ambient ("Ambient", Range(0, 1)) = 0.15
        _HalfPower ("Half Lambert Power", Range(1, 4)) = 2
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 1024)) = 128
        [HDR] _RimColor ("Rim Color", Color) = (1, 0.6, 0.85, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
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

            float4 _BaseColor;
            float4 _ShadowTint;
            float _Ambient;
            float _HalfPower;
            float4 _SpecularColor;
            float _Shininess;
            float4 _RimColor;
            float _RimPower;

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

                // 확산광의 밝기: Half Lambert (0~1로 펴서 등진 면도 부드럽게)
                float diffuse = pow(dot(N, L) * 0.5 + 0.5, _HalfPower);

                // 어두운 면과 밝은 면에 다른 색
                float3 surface = lerp(_ShadowTint.rgb, _BaseColor.rgb, diffuse);
                float3 color = surface * (_Ambient + diffuse * mainLight.color);

                // Blinn-Phong 반사광
                float specular = pow(max(0, dot(N, H)), _Shininess);
                color += _SpecularColor.rgb * specular * mainLight.color;

                // 림: 윤곽일수록 1
                float rim = pow(saturate(1 - dot(N, V)), _RimPower);
                color += _RimColor.rgb * rim;

                return float4(color, 1);
            }
            ENDHLSL
        }

        // 그림자 드리우기: Lit 셰이더의 Pass를 빌려 옴 (S20)
        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
    }
}
