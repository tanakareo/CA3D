using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;

public class PlaySettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CA3D m_CA3D;

    // View
    [SerializeField] private PlayPauseToggle m_PlayPauseToggle;
    [SerializeField] private Button m_InitializeButton;
    [SerializeField] private Button m_StepButton;
    [SerializeField] private TextMeshProUGUI m_StepIntervalSliderText;
    [SerializeField] private Slider m_StepIntervalSlider;
    [SerializeField] private CAProgressBar m_CAProgressBar;

    void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        m_PlayPauseToggle.Initialize(m_CA3D);

        m_CA3D.StepInterval.Subscribe(v =>
            {
                m_StepIntervalSlider.value = v;
            }
        ).AddTo(this);

        m_StepIntervalSlider.OnValueChangedAsObservable()
        .Subscribe(v =>
            {
                m_CA3D.SetStepInterval(v);
                m_StepIntervalSliderText.text = v.ToString("f");
                m_CAProgressBar.RequireUpdate();
            }
        ).AddTo(this);

        m_InitializeButton.onClick.AddListener(() => m_CA3D.InitializeCellStates());
        m_StepButton.onClick.AddListener(
            () => {
                m_CA3D.Step();
                m_CAProgressBar.RequireUpdate();
            }
        );
    }
}
