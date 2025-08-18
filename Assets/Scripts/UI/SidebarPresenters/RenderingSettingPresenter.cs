using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RenderingSettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CA3DRaytracing m_CA3DRaytracing;
    // View
    [SerializeField] private Slider m_RenderTextureDownScalerSlider;
    [SerializeField] private TextMeshProUGUI m_RenderTextureDownScalerText;

    void Start()
    {
        m_RenderTextureDownScalerSlider.value = m_CA3DRaytracing.RenderTextureDownScaler;
        m_RenderTextureDownScalerText.text = m_CA3DRaytracing.RenderTextureDownScaler.ToString("f");
        
        m_RenderTextureDownScalerSlider.onValueChanged.AddListener(
            v => {
                m_CA3DRaytracing.SetRenderTextureDownScaler(v);
                m_RenderTextureDownScalerText.text = m_CA3DRaytracing.RenderTextureDownScaler.ToString("f");
            }
        );
    }
}
