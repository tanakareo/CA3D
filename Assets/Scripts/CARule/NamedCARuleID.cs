using System;
using Newtonsoft.Json;

[Serializable]
public class NamedCARuleID
{
    private readonly string m_Name;
    [JsonProperty("Name")] public string Name => m_Name;
    private readonly string m_RuleID;
    [JsonProperty("RuleID")] public string RuleID => m_RuleID;

    public NamedCARuleID(string name, string ruleID)
    {
        m_Name = name;
        m_RuleID = ruleID;
    }
}
