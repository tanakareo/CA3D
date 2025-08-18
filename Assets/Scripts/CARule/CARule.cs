public class CARule
{
    private int m_SurviveRule;
    public int SurviveRule => m_SurviveRule;

    private int m_BornRule;
    public int BornRule => m_BornRule;

    private int m_StateCounts;
    public int StateCounts => m_StateCounts;

    private bool m_IsMooreNeighborhood;
    public bool IsMooreNeighborhood => m_IsMooreNeighborhood;

    public CARule(int surviveRule, int bornRule, int stateCounts, bool isMooreNeighborhood)
    {
        m_SurviveRule = surviveRule;
        m_BornRule = bornRule;
        m_StateCounts = stateCounts;
        m_IsMooreNeighborhood = isMooreNeighborhood;
    }
}
