using UnityEngine;
using UnityEngine.Events;

public class CARuleService : MonoBehaviour
{
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private CARuleIDDatabase m_Database;
    
    public UnityEvent<bool> OnRuleValidated = new();
    public UnityEvent<NamedCARuleID> OnRuleSetFromDatabase = new();

    void Start()
    {
        SetRuleFromDatabase(0);
    }

    public bool TrySetRule(string ruleID)
    {
        if (!IsValidCARule(ruleID)) return false;

        CARule rule = CARuleParser.CreateCARule(ruleID);
        m_CA3D.SetCARule(rule);

        return true;
    }

    public void SetRuleFromDatabase(int index)
    {
        if (index < 0 || index >= m_Database.CARuleIDs.Count) return;

        var namedCARuleID = m_Database.CARuleIDs[index];
        TrySetRule(namedCARuleID.RuleID);
        OnRuleSetFromDatabase?.Invoke(namedCARuleID);
    }

    private bool IsValidCARule(string ruleID)
    {
        bool isValidCARule = CARuleParser.IsValidCARule(ruleID);
        OnRuleValidated?.Invoke(isValidCARule);
        return isValidCARule;
    }
}
