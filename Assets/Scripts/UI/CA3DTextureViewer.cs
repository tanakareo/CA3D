using UnityEngine;
using UnityEngine.UI;

public class CA3DTextureViewer : MonoBehaviour
{
    [SerializeField] private Material m_CA3DViewerMaterial;
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private Slider m_DepthSlider;

    void Update()
    {
        m_CA3DViewerMaterial.SetFloat("_NormalizedTimeSinceLastStep", m_CA3D.NormalizedTimeSinceLastStep);
        m_CA3DViewerMaterial.SetTexture("_CellStatesTexture", m_CA3D.CellStatesTexture);
        m_CA3DViewerMaterial.SetTexture("_PreviousCellStatesTexture", m_CA3D.PreviousCellStatesTexture);
        m_CA3DViewerMaterial.SetInt("_GridSize", m_CA3D.GridSize.CurrentValue);
        int depth = Mathf.CeilToInt(m_DepthSlider.normalizedValue * (m_CA3D.GridSize.CurrentValue-1));
        m_CA3DViewerMaterial.SetInt("_Depth", depth);
    }
}
