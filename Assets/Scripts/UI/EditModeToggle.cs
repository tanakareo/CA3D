using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public class EditModeToggle : MonoBehaviour
{
    [SerializeField] private Color m_OnBgColor;
    [SerializeField] private Color m_OffBgColor;

    private UnityEvent<bool> onClick = new UnityEvent<bool>();
    public UnityEvent<bool> OnClick => onClick;
    
    private Image m_Image;

    private bool m_IsEditMode = false;

    void Awake()
    {
        Button button = GetComponent<Button>();
        m_Image = GetComponent<Image>();

        onClick.AddListener(
            (bool isEditMode) => {
                m_IsEditMode = isEditMode;
                if(isEditMode) m_Image.color = m_OnBgColor;
                else m_Image.color = m_OffBgColor;
            }
        );
        button.onClick.AddListener(() => onClick.Invoke(!m_IsEditMode));
    }

    public void Initialize(bool isEditMode)
    {
        m_IsEditMode = isEditMode;
        if(isEditMode) m_Image.color = m_OnBgColor;
        else m_Image.color = m_OffBgColor;
    }
}
