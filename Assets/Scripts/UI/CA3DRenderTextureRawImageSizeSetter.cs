using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CA3DRenderTextureRawImageSizeSetter : MonoBehaviour
{
    [SerializeField] private RectTransform m_CanvasRectTransform;
    [SerializeField] private RectTransform m_SidebarRectTransform;

    private RectTransform m_RawImageRectTransform;
    
    void Awake()
    {
        m_RawImageRectTransform = transform as RectTransform;
    }
    
    void Update()
    {
        Vector2 newSideDelta = new Vector2(m_CanvasRectTransform.rect.width - m_SidebarRectTransform.rect.width * m_SidebarRectTransform.pivot.x, 
                                            m_RawImageRectTransform.sizeDelta.y);
        m_RawImageRectTransform.sizeDelta = newSideDelta;
    }
}
