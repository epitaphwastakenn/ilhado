Shader "Hidden/Ilhado/VultoEye"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        HLSLINCLUDE
        #pragma target 5.0
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "../ShadersFx/VultoBones.hlsl"

        #define SEEN_LIMIT 40

        RWStructuredBuffer<uint> _VultoSeen : register(u1);
        float4 _VultoPoses[SEEN_LIMIT];
        float4 _VultoLeans[SEEN_LIMIT];
        float _VultoMargin;
        int _VultoSlot;

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            nointerpolation uint slot : TEXCOORD0;
        };

        float3 Turned(float3 way, float3 axis, float angle)
        {
            float s;
            float c;
            sincos(angle, s, c);
            return way * c + cross(axis, way) * s + axis * dot(axis, way) * (1.0 - c);
        }

        Varyings HullVert(float3 positionOS : POSITION, float3 normalOS : NORMAL, float2 part : TEXCOORD0, uint id : SV_InstanceID)
        {
            Varyings o;
            float4 pose = _VultoPoses[id];
            float4 lean = _VultoLeans[id];
            float3 local = positionOS;
            float3 normal = normalOS;
            if (part.x > 0.5)
            {
                float3 pivot = float3(0.0, 1.33, 0.0);
                float3 axis = float3(-lean.y, 0.0, lean.x);
                local = pivot + Turned(local - pivot, axis, lean.z);
                normal = Turned(normal, axis, lean.z);
            }
            local += normal * _VultoMargin;
            o.positionCS = TransformWorldToHClip(pose.xyz + local * pose.w);
            o.slot = id;
            return o;
        }

        Varyings ShapeVert(float3 positionOS : POSITION, float3 normalOS : NORMAL, float4 joints : TEXCOORD2, float4 shares : TEXCOORD3)
        {
            Varyings o;
            VultoBend(positionOS, normalOS, joints, shares);
            float3 world = TransformObjectToWorld(positionOS) + TransformObjectToWorldNormal(normalOS) * _VultoMargin;
            o.positionCS = TransformWorldToHClip(world);
            o.slot = (uint)_VultoSlot;
            return o;
        }

        [earlydepthstencil]
        half4 SeenFrag(Varyings i) : SV_Target
        {
            InterlockedAdd(_VultoSeen[i.slot * 2], 1);
            return 0;
        }

        half4 WholeFrag(Varyings i) : SV_Target
        {
            InterlockedAdd(_VultoSeen[i.slot * 2 + 1], 1);
            return 0;
        }
        ENDHLSL

        Pass
        {
            Name "HullSeen"
            ZTest LEqual
            ZWrite Off
            Cull Back
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex HullVert
            #pragma fragment SeenFrag
            ENDHLSL
        }
        Pass
        {
            Name "HullWhole"
            ZTest Always
            ZWrite Off
            Cull Back
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex HullVert
            #pragma fragment WholeFrag
            ENDHLSL
        }
        Pass
        {
            Name "ShapeSeen"
            ZTest LEqual
            ZWrite Off
            Cull Back
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShapeVert
            #pragma fragment SeenFrag
            ENDHLSL
        }
        Pass
        {
            Name "ShapeWhole"
            ZTest Always
            ZWrite Off
            Cull Back
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShapeVert
            #pragma fragment WholeFrag
            ENDHLSL
        }
    }
}
