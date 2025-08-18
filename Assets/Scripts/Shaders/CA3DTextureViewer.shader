Shader "Unlit/CA3DViewer"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Depth ("Depth", Float) = 0
    }
    CGINCLUDE

    #include "UnityCG.cginc"

    Texture3D<int> _CellStatesTexture;
    Texture3D<int> _PreviousCellStatesTexture;
    float _NormalizedTimeSinceLastStep;
    int _Depth;
    int _GridSize;

    fixed4 frag (v2f_img i) : SV_Target
    {
        fixed3 col;
        if(i.uv.y > 0.5)
        {
            if(i.uv.x<0.5)
            {
                i.uv.xy = frac(i.uv.xy * 2);
                uint3 indexPos = uint3(i.uv.xy * _GridSize, _Depth);
                float a = _PreviousCellStatesTexture[indexPos.xyz] == 1 ? 1 : 0.1;
                col = fixed3(a, a, a);
            }
            else
            {
                i.uv.xy = frac(i.uv.xy * 2);
                uint3 indexPos = uint3(i.uv.xy * _GridSize, _Depth);
                float a = _CellStatesTexture[indexPos.xyz] == 1 ? 1 : 0;
                col = fixed3(a, a, a);
            }
        }
        else
        {
            if(i.uv.x<0.5)
            {
                i.uv.xy = frac(i.uv.xy * 2);
                uint3 indexPos = uint3(i.uv.xy * _GridSize, _Depth);
                float a = lerp(_PreviousCellStatesTexture[indexPos.xyz], _CellStatesTexture[indexPos.xyz], _NormalizedTimeSinceLastStep);
                col = fixed3(a, a, a);
            }
            else
            {
                col = _NormalizedTimeSinceLastStep;
            }
        }
        return fixed4(col, 1);
    }
    ENDCG

    SubShader
    {
        Tags{ "RenderType" = "Opaque" }
        LOD 100
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert_img
            #pragma fragment frag
            ENDCG
        }
    }
}
