using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridSettingPresenter : MonoBehaviour
{
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private Slider m_GridSizeSlider;
    [SerializeField] private TextMeshProUGUI m_GridSizeText;

    void Start()
    {
        m_GridSizeSlider.value = m_CA3D.GridSize.CurrentValue;
        m_GridSizeText.text = m_CA3D.GridSize.CurrentValue.ToString();
        
        m_GridSizeSlider.OnValueChangedAsObservable().Subscribe(
            (value) => 
            {
                int newGridSize = (int)value;
                m_CA3D.Resize(newGridSize);
                m_CA3D.InitializeCellStates();
                m_GridSizeText.text = value.ToString();
            }
        );
    }


}
