using UnityEngine;

public class CAProgressBar : MonoBehaviour
{
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private RectTransform m_RectTransform;

    private bool m_IsUpdateRequired = false;

    public void RequireUpdate()
    {
        m_IsUpdateRequired = true;
    }

    void Update()
    {
        m_IsUpdateRequired |= m_CA3D.IsPlaying;

        if(m_IsUpdateRequired)
        {
            m_RectTransform.SetAnchorXMax(m_CA3D.NormalizedTimeSinceLastStep);
            m_IsUpdateRequired = false;
        }
    }
}
