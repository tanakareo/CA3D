using UnityEngine;
using System.Text.RegularExpressions;

public static class CARuleParser
{
    private static readonly Regex s_ValidCARuleRegex = new (@"^\s*(?:(?:\d+\s*-\s*\d+|\d+)(?:\s*,\s*(?:\d+\s*-\s*\d+|\d+))*)?\s*/\s*(?:(?:\d+\s*-\s*\d+|\d+)(?:\s*,\s*(?:\d+\s*-\s*\d+|\d+))*)?\s*/\s*\d+\s*/\s*(?i:(m|vn|n))\s*$");
    private static readonly Regex s_CARuleRegex = new (@"^\s*(?:(?:(?:(?<s_min>\d+)\s*-\s*(?<s_max>\d+)|(?<s_num>\d+)))(?:\s*,\s*(?:(?<s_min>\d+)\s*-\s*(?<s_max>\d+)|(?<s_num>\d+)))*)?\s*/\s*(?:(?:(?:(?<b_min>\d+)\s*-\s*(?<b_max>\d+)|(?<b_num>\d+)))(?:\s*,\s*(?:(?<b_min>\d+)\s*-\s*(?<b_max>\d+)|(?<b_num>\d+)))*)?\s*/\s*(?<stateCounts>\d+)\s*/\s*(?<isMooreNeighborhood>(?i:m|vn|n))\s*$");
    private static readonly string s_SurviveRuleMinGroup = "s_min";
    private static readonly string s_SurviveRuleMaxGroup = "s_max";
    private static readonly string s_SurviveRuleNumGroup = "s_num";
    private static readonly string s_BornRuleMinGroup = "b_min";
    private static readonly string s_BornRuleMaxGroup = "b_max";
    private static readonly string s_BornRuleNumGroup = "b_num";
    private static readonly string s_StateCountsGroup = "stateCounts";
    private static readonly string s_IsMooreNeighborhoodGroup = "isMooreNeighborhood";


    public static bool IsValidCARule(string ruleID)
    {
        bool isValid = s_ValidCARuleRegex.IsMatch(ruleID);
        return isValid;
    }

    public static CARule CreateCARule(string ruleID)
    {
        Match match = s_CARuleRegex.Matches(ruleID)[0];

        int surviveRule = 0, bornRule = 0, stateCounts = 0;
        bool isMooreNeighborhood;

        foreach (Capture c in match.Groups[s_SurviveRuleNumGroup].Captures)
        {
            if (int.TryParse(c.Value, out int num))
            {
                surviveRule |= 1 << num;
            }
            else
            {
                Debug.LogWarning($"{s_SurviveRuleNumGroup} could not be parsed.");
            }
        }

        for (int i=0; i<match.Groups[s_SurviveRuleMinGroup].Captures.Count; ++i)
        {
            string minString = match.Groups[s_SurviveRuleMinGroup].Captures[i].Value;
            string maxString = match.Groups[s_SurviveRuleMaxGroup].Captures[i].Value;

            if(int.TryParse(minString, out int min) && int.TryParse(maxString, out int max))
            {
                for(int j=min; j<=max; j++)
                {
                    surviveRule |= 1 << j;
                }
            }
            else
            {
                Debug.LogWarning($"{s_SurviveRuleMinGroup} could not be parsed.");
                Debug.LogWarning($"{s_SurviveRuleMaxGroup} could not be parsed.");
            }
        }

        foreach(Capture c in match.Groups[s_BornRuleNumGroup].Captures)
        {
            if(int.TryParse(c.Value, out int num))
            {
                bornRule |= 1 << num;
            }
            else
            {
                Debug.LogWarning($"{s_BornRuleNumGroup} could not be parsed.");
            }
        }

        for(int i=0; i<match.Groups[s_BornRuleMinGroup].Captures.Count; ++i)
        {
            string minString = match.Groups[s_BornRuleMinGroup].Captures[i].Value;
            string maxString = match.Groups[s_BornRuleMaxGroup].Captures[i].Value;

            if(int.TryParse(minString, out int min) && int.TryParse(maxString, out int max))
            {
                for(int j=min; j<=max; j++)
                {
                    bornRule |= 1 << j;
                }
            }
            else
            {
                Debug.LogWarning($"{s_BornRuleMinGroup} could not be parsed.");
                Debug.LogWarning($"{s_BornRuleMaxGroup} could not be parsed.");
            }
        }

        if(int.TryParse(match.Groups[s_StateCountsGroup].Value, out int sc))
        {
            stateCounts = sc;
        }
        else
        {
            Debug.LogWarning($"{s_StateCountsGroup} could not be parsed.");
        }

        if (match.Groups[s_IsMooreNeighborhoodGroup].Value == "M" || match.Groups[s_IsMooreNeighborhoodGroup].Value == "m")
        {
            isMooreNeighborhood = true;
        }
        else
        {
            isMooreNeighborhood = false;
        }

        Debug.Log($"{surviveRule} / {bornRule} / {stateCounts} / {isMooreNeighborhood}");

        CARule caRule = new (surviveRule, bornRule, stateCounts, isMooreNeighborhood);
        return caRule;
    }
}