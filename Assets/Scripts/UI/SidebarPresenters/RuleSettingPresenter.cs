using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CARuleSettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CARuleIDDatabase m_CARuleIDDatabase;
    [SerializeField] private CARuleService m_CARuleService;

    // View
    [SerializeField] private CARuleSettingView m_CARuleSettingView;

    private bool IsAddNewRuleButtonStateUpdateRequired = false;

    void Awake()
    {
        m_CARuleService.OnRuleValidated.AddListener(m_CARuleSettingView.SetRuleIDValidityView);
        m_CARuleService.OnRuleSetFromDatabase.AddListener(OnRuleSetFromDatabase);
    }

    void Start()
    {
        Initialize();
    }

    void Update()
    {
        if(IsAddNewRuleButtonStateUpdateRequired)
        {
            UpdateAddNewRuleButtonState();
        }
    }

    private void Initialize()
    {
        m_CARuleSettingView.SetDropdownOptions(CreateRuleIDListDropdownOptions());

        m_CARuleSettingView.OnRuleIDInputFieldChanged.AddListener
        (
            OnRuleIDInputFieldChanged
        );

        m_CARuleSettingView.OnRuleNameInputFieldChanged.AddListener
        (
            OnRuleNameInputFieldChanged
        );

        m_CARuleSettingView.OnRuleIDListDropdownValueChanged.AddListener
        (
            m_CARuleService.SetRuleFromDatabase
        );

        m_CARuleSettingView.OnAddNewRuleButtonClicked.AddListener
        (
            OnAddNewRuleButtonClicked
        );
    }

    private void OnRuleIDInputFieldChanged(string ruleID)
    {
        IsAddNewRuleButtonStateUpdateRequired = true;
        m_CARuleService.TrySetRule(ruleID);
    }

    private void OnRuleNameInputFieldChanged(string ruleName)
    {
        IsAddNewRuleButtonStateUpdateRequired = true;
    }

    private void OnRuleSetFromDatabase(NamedCARuleID namedCARuleID)
    {
        m_CARuleSettingView.SetRuleInfoWithoutNotify(namedCARuleID);
        m_CARuleSettingView.SetAddNewRuleButtonState(false);
    }

    private void UpdateAddNewRuleButtonState()
    {
        bool canAddToDatabase = m_CARuleIDDatabase.CanAdd(m_CARuleSettingView.RuleNameText, m_CARuleSettingView.RuleIDText);
        m_CARuleSettingView.SetAddNewRuleButtonState(canAddToDatabase);
        IsAddNewRuleButtonStateUpdateRequired = false;
    }

    private void OnAddNewRuleButtonClicked()
    {
        m_CARuleIDDatabase.Add(m_CARuleSettingView.RuleNameText, m_CARuleSettingView.RuleIDText);
        var newDropdownOptions = CreateRuleIDListDropdownOptions();
        m_CARuleSettingView.SetDropdownOptions(newDropdownOptions);
        m_CARuleSettingView.SetDropdownValue(m_CARuleIDDatabase.RuleCount - 1);
        m_CARuleSettingView.SetAddNewRuleButtonState(false);
    }

    private List<TMP_Dropdown.OptionData> m_TempDropdownOptions = new (30);
    private IReadOnlyList<TMP_Dropdown.OptionData> CreateRuleIDListDropdownOptions()
    {
        m_TempDropdownOptions.Clear();
        
        for(int i = 0; i < m_CARuleIDDatabase.CARuleIDs.Count; ++i)
        {
            string name = m_CARuleIDDatabase.CARuleIDs[i].Name;
            string ruleID = m_CARuleIDDatabase.CARuleIDs[i].RuleID;
            TMP_Dropdown.OptionData optionData = new ($"{name} : {ruleID}");
            m_TempDropdownOptions.Add(optionData);
        }

        return m_TempDropdownOptions;
    }
}
