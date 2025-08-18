using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CA3DEditBrushSettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CA3DEditBrush m_CA3DEditBrush;
    
    // View
    [SerializeField] private Slider m_BrushRadiusSlider;
    [SerializeField] private TextMeshProUGUI m_BrushRadiusText;
    [SerializeField] private Toggle m_BrushStateValueToggle;

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        m_BrushRadiusSlider.value = m_CA3DEditBrush.Radius;
        m_BrushStateValueToggle.isOn = m_CA3DEditBrush.StateValue != 0;
        m_BrushRadiusText.text = m_CA3DEditBrush.Radius.ToString();

        m_BrushRadiusSlider.onValueChanged.AddListener(
            v => {
                m_CA3DEditBrush.SetRadius((int)v);
                m_BrushRadiusText.text = m_CA3DEditBrush.Radius.ToString();
            }
        );

        m_BrushStateValueToggle.onValueChanged.AddListener(
            v => {
                m_CA3DEditBrush.SetStateValue(v ? 1 : 0);
            }
        );
    }
}
