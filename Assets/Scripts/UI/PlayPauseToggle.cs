using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Button))]
public class PlayPauseToggle : MonoBehaviour
{
    [SerializeField] private Sprite m_PlayIcon;
    [SerializeField] private Sprite m_PauseIcon;
    [SerializeField] private Image m_IconImage;
    private bool m_IsPlayViewSet = false;
    
    public bool IsPlaying { get; private set; }
    [field:SerializeField] public UnityEvent<bool> OnClick { get; private set; }

    public void Initialize(CA3D ca3D)
    {
        IsPlaying = ca3D.IsPlaying;
        m_IsPlayViewSet = !IsPlaying;
        UpdateViewState();

        OnClick.AddListener(
            isPlaying => {
                IsPlaying = isPlaying;
                m_IsPlayViewSet = !IsPlaying;
                UpdateViewState();

                if(isPlaying) ca3D.Play();
                else ca3D.Pause();
            }
        );

        Button button = GetComponent<Button>();
        button.onClick.AddListener(() => OnClick.Invoke(!IsPlaying));
    }

    public void UpdateViewState()
    {
        if(m_IsPlayViewSet) SetPlayView();
        else SetPauseView();
    }

    public void SetPlayView()
    {
        m_IsPlayViewSet = true;
        m_IconImage.sprite = m_PlayIcon;
    }

    public void SetPauseView()
    {
        m_IsPlayViewSet = false;
        m_IconImage.sprite = m_PauseIcon;
    }
}
