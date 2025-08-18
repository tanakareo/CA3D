using UnityEngine;

public class CA3DCameraSwitcher : MonoBehaviour
{
    [SerializeField] private FlyNavigationCamera m_FlyNavigationCamera;
    [SerializeField] private CameraMouseOrbit m_CameraMouseOrbit;
    [SerializeField] private KeyCode m_CameraSwitchKey;
    private bool m_IsFlyNavigationCamera = false;

    void Start()
    {
        m_FlyNavigationCamera.enabled = m_IsFlyNavigationCamera;
        m_CameraMouseOrbit.enabled = !m_IsFlyNavigationCamera;
    }

    void Update()
    {
        if(Input.GetKeyDown(m_CameraSwitchKey))
        {
            SwitchCamera();
        }
    }

    private void SwitchCamera()
    {
        m_IsFlyNavigationCamera = !m_IsFlyNavigationCamera;
        m_FlyNavigationCamera.enabled = m_IsFlyNavigationCamera;
        m_CameraMouseOrbit.enabled = !m_IsFlyNavigationCamera;
        if(m_IsFlyNavigationCamera == false)
        {
            m_CameraMouseOrbit.SetCurrentTransform();
        }
    }
}
