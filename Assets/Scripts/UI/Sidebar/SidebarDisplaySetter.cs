using UnityEngine;

public class SidebarDisplaySetter : MonoBehaviour
{
    [SerializeField] private RectTransform m_SidebarRectTransform;
    private bool m_Display = false;
    public bool Display => m_Display;

    void Awake()
    {
        if(m_Display) Show();    
        else Hide();    
    }

    public void Show()
    {
        m_Display = true;
        Vector2 newPivot = new Vector2(1.0f, m_SidebarRectTransform.pivot.y);
        m_SidebarRectTransform.pivot = newPivot;
    }

    public void Hide()
    {
        m_Display = false;
        Vector2 newPivot = new Vector2(0.0f, m_SidebarRectTransform.pivot.y);
        m_SidebarRectTransform.pivot = newPivot;
    }
}
