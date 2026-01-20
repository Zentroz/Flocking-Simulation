Shader "Custom/BoidShader"
{
  Properties
  {
    _BaseColor("Base Color", Color) = (1, 1, 1, 1)
  }

  SubShader
  {
    Tags
    {
      "RenderPipeline" = "UniversalPipeline"
      "RenderType" = "Opaque"
    }

    Pass 
    {
      Name "UnlitPass"

      CULL off
      
      HLSLPROGRAM

      #pragma vertex Vertex
      #pragma fragment Fragment

      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

      StructuredBuffer<float2> _BoidPositions;
      StructuredBuffer<float> _BoidRotations;

      float4 _BaseColor;

      struct Attributes
      {
        float3 positionLS : POSITION;
        float2 uv : TEXCOORD0;
        uint instanceID : SV_InstanceID;
      };

      struct Varyings
      {
        float4 positionHCS : SV_POSITION;
        float2 uv : TEXCOORD0;
      };
      
      float2 Rotate2D(float2 p, float angle)
      {
          float s = sin(angle);
          float c = cos(angle);
          return float2(p.x * c - p.y * s, p.x * s + p.y * c);
      }

      Varyings Vertex(Attributes a) 
      {
          Varyings OUT;

          float2 boidPos = _BoidPositions[a.instanceID];
          float boidRot = _BoidRotations[a.instanceID];

          float2 rotated = Rotate2D(a.positionLS.xy, boidRot);
          float4 worldPosition = float4(boidPos + rotated, 0, 1);

          OUT.positionHCS = TransformWorldToHClip(worldPosition);
          OUT.uv = a.uv;

          return OUT;
      }

      half4 Fragment(Varyings v) : SV_Target
      {
        return _BaseColor;
      } 

      ENDHLSL
    }
  }
}
