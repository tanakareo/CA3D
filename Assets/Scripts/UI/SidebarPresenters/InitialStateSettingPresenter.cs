using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InitialStateSettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CA3D m_CA3D;

    // View
    [SerializeField] private TMP_Dropdown m_InitialStateShapeTypeDropdown;
    [SerializeField] private Slider m_InitialStateShapeSizeSlider;
    [SerializeField] private TextMeshProUGUI m_InitialStateShapeSizeText;
    [SerializeField] private Slider m_InitialStateShapeDensitySlider;
    [SerializeField] private TextMeshProUGUI m_InitialStateShapeDensityText;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        m_InitialStateShapeTypeDropdown.options = GetInitialStateShapeListDropdownOptions();
        m_InitialStateShapeTypeDropdown.value = (int)m_CA3D.InitialStateShape;
        m_InitialStateShapeSizeSlider.value = m_CA3D.InitialStateShapeSize;
        m_InitialStateShapeSizeText.text = m_CA3D.InitialStateShapeSize.ToString();
        m_InitialStateShapeDensitySlider.value = m_CA3D.InitialStateShapeDensity;
        m_InitialStateShapeDensityText.text = m_CA3D.InitialStateShapeDensity.ToString("f");

        m_InitialStateShapeTypeDropdown.onValueChanged.AddListener(
            v => {
                m_CA3D.SetInitialStateShapeType((CA3D.InitialStateShapeType)v);
            }
        );

        m_InitialStateShapeSizeSlider.onValueChanged.AddListener(
            v => {
                m_CA3D.SetInitialStateShapeSize((int)v);
                m_InitialStateShapeSizeText.text = m_CA3D.InitialStateShapeSize.ToString();
            }
        );

        m_InitialStateShapeDensitySlider.onValueChanged.AddListener(
            v => {
                m_CA3D.SetInitialStateShapeDensity(v);
                m_InitialStateShapeDensityText.text = m_CA3D.InitialStateShapeDensity.ToString("f");
            }
        );
    }

    private List<TMP_Dropdown.OptionData> m_DropdownOptions = new (30);
    private List<TMP_Dropdown.OptionData> GetInitialStateShapeListDropdownOptions()
    {
        m_DropdownOptions.Clear();
        
        int shapeTypeCount = Enum.GetValues(typeof(CA3D.InitialStateShapeType)).Length;
        for(int i = 0; i < shapeTypeCount; ++i)
        {
            string name = Enum.GetName(typeof(CA3D.InitialStateShapeType), i);
            TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData(name);
            m_DropdownOptions.Add(optionData);
        }

        return m_DropdownOptions;
    }
}
