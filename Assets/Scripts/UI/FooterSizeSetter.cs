using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class FooterSizeSetter : MonoBehaviour
{
    [SerializeField] private RectTransform m_CanvasRectTransform;
    [SerializeField] private RectTransform m_SidebarRectTransform;
    private RectTransform m_RectTransform;

    void Awake()
    {
        m_RectTransform = transform as RectTransform;
    }

    void Update()
    {
        Vector2 newSideDelta = new Vector2(m_CanvasRectTransform.rect.width - m_SidebarRectTransform.rect.width * m_SidebarRectTransform.pivot.x, 
                                            m_RectTransform.sizeDelta.y);
        m_RectTransform.sizeDelta = newSideDelta;
    }
}
