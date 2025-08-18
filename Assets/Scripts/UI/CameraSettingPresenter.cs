using UnityEngine;
using UnityEngine.UI;
using R3;

public class CameraSettingPresenter : MonoBehaviour
{
    // Model
    [SerializeField] private CameraMouseOrbit m_CameraMouseOrbit;

    // View
    [SerializeField] private Toggle m_AutoRotateToggle;
    [SerializeField] private Slider m_AutoRotationSpeedSlider;

    void Awake()
    {
        SetInitialValues();
        SetEvents();
    }    

    private void SetInitialValues()
    {
        m_AutoRotateToggle.isOn = m_CameraMouseOrbit.AutoRotate;
        m_AutoRotationSpeedSlider.value = m_CameraMouseOrbit.AutoRotationSpeed;
    }

    private void SetEvents()
    {
        m_AutoRotateToggle.onValueChanged.AddListener(
            v => {
                m_CameraMouseOrbit.AutoRotate = v;
            }
        );
        m_AutoRotationSpeedSlider.OnValueChangedAsObservable()
        .Subscribe(value => 
            {
                m_CameraMouseOrbit.SetAutoRotationSpeed(value);
            }
        ).AddTo(this);
    }
}
