using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class CARuleIDDatabase : MonoBehaviour
{
    [SerializeField] private List<NamedCARuleID> m_CARuleIDs = new ();
    public IReadOnlyList<NamedCARuleID> CARuleIDs => m_CARuleIDs;
    public int RuleCount => m_CARuleIDs.Count;
    private static readonly string s_CARulesJsonFilePath = $"{Application.dataPath}/CARules.json";

    void Awake()
    {
        if(!File.Exists(s_CARulesJsonFilePath)) Save();
        Load();
    }

    void OnDestroy()
    {
        Save();
    }

    private void Save()
    {
        string json = JsonConvert.SerializeObject(m_CARuleIDs);
        StreamWriter streamWriter = new (s_CARulesJsonFilePath, false);
        streamWriter.WriteLine(json);
        streamWriter.Close();
    }

    private void Load()
    {
        StreamReader streamReader = new (s_CARulesJsonFilePath); 
        string json = streamReader.ReadToEnd(); 
        streamReader.Close();
        m_CARuleIDs = JsonConvert.DeserializeObject<List<NamedCARuleID>>(json);
    } 

    public void Add(string name, string ruleID)
    {
        if(ExitsRule(name, ruleID)) return;
        NamedCARuleID newRuleID = new NamedCARuleID(name, ruleID);
        m_CARuleIDs.Add(newRuleID);
    }

    private bool ExitsName(string name)
    {
        bool result = false;
        for(int i=0; i < m_CARuleIDs.Count; ++i)
        {
            if(m_CARuleIDs[i].Name == name)
            {
                result = true;
                break;
            }
        }
        return result;
    }

    private bool ExitsRuleID(string ruleID)
    {
        bool result = false;
        for(int i=0; i < m_CARuleIDs.Count; ++i)
        {
            if(m_CARuleIDs[i].RuleID == ruleID)
            {
                result = true;
                break;
            }
        }
        return result;
    }

    public bool ExitsRule(string name, string ruleID)
    {
        return ExitsName(name) || ExitsRuleID(ruleID);
    }

    public bool CanAdd(string name, string ruleID)
    {
        bool exitsRule = ExitsRule(name, ruleID);
        bool isValidCARule = CARuleParser.IsValidCARule(ruleID);
        bool result = !exitsRule && isValidCARule;
        return result;
    }
}
