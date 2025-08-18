using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CARuleSettingView : MonoBehaviour
{
    [SerializeField] private TMP_InputField m_RuleIDInputField;
    [SerializeField] private TMP_InputField m_RuleNameInputField;
    [SerializeField] private TMP_Dropdown m_RuleIDListDropdown;
    [SerializeField] private Outline m_RuleIDInputFieldOutline;
    [SerializeField] private GameObject m_InvalidRuleIDWarning;
    [SerializeField] private Button m_AddNewRuleButton;

    public string RuleIDText => m_RuleIDInputField.text;
    public string RuleNameText => m_RuleNameInputField.text;
    public TMP_InputField.OnChangeEvent OnRuleIDInputFieldChanged => m_RuleIDInputField.onValueChanged;
    public TMP_InputField.OnChangeEvent OnRuleNameInputFieldChanged => m_RuleNameInputField.onValueChanged;
    public TMP_Dropdown.DropdownEvent OnRuleIDListDropdownValueChanged => m_RuleIDListDropdown.onValueChanged;
    public Button.ButtonClickedEvent OnAddNewRuleButtonClicked => m_AddNewRuleButton.onClick;

    public void SetRuleInfoWithoutNotify(NamedCARuleID namedCARuleID)
    {
        m_RuleNameInputField.SetTextWithoutNotify(namedCARuleID.Name);
        m_RuleIDInputField.SetTextWithoutNotify(namedCARuleID.RuleID);
    }

    public void SetDropdownOptions(IReadOnlyList<TMP_Dropdown.OptionData> options)
    {
        m_RuleIDListDropdown.options = (List<TMP_Dropdown.OptionData>)options;
    }

    public void SetDropdownValue(int index)
    {
        m_RuleIDListDropdown.value = index;
    }

    public void SetRuleIDValidityView(bool isValid)
    {
        if(isValid)
        {
            SetValidView();
        }
        else
        {
            SetInvalidView();
        }
    }

    private void SetValidView()
    {
        m_InvalidRuleIDWarning.SetActive(false);
        m_RuleIDInputFieldOutline.effectColor = Color.black;
    }

    private void SetInvalidView()
    {
        m_InvalidRuleIDWarning.SetActive(true);
        m_RuleIDInputFieldOutline.effectColor = Color.red;
    }

    public void SetAddNewRuleButtonState(bool isInteractable)
    {
        m_AddNewRuleButton.interactable = isInteractable;
    }
}
