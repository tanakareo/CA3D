using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SidebarDisplayToggle : MonoBehaviour
{
    [SerializeField] private SidebarDisplaySetter m_SidebarDisplaySetter;
    [SerializeField] private TextMeshProUGUI m_ToggleText;
    [SerializeField] private Button m_ToggleButton;

    void Start()
    {
        m_ToggleButton.onClick.AddListener(() => 
            {
                if(m_SidebarDisplaySetter.Display)
                {
                    m_SidebarDisplaySetter.Hide();
                    m_ToggleText.text = "<";
                }
                else
                {
                    m_SidebarDisplaySetter.Show();
                    m_ToggleText.text = ">";
                }
            }
        );
    }
}
