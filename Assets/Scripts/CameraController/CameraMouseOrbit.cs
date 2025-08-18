using UnityUtility;
using UnityEngine;

public class CameraMouseOrbit : MonoBehaviour
{
    [Header("Transform")]
    [SerializeField] private Transform m_TargetCameraTransform;
    [SerializeField] private Transform m_LookTarget;

    [Header("Rotation")]
    [SerializeField] private Vector2 m_XAngleRange = new Vector2(-85.0f, 85.0f);
    [SerializeField] private float m_RotationSensitivity = 12.0f;
    [SerializeField] private float m_AutoRotationSpeed = 30.0f;
    public float AutoRotationSpeed => m_AutoRotationSpeed;
    public bool AutoRotate { get; set; }
    public void SetAutoRotationSpeed(float newSpeed) { m_AutoRotationSpeed = newSpeed; }

    [Header("Distance")]
    [SerializeField] private float m_CurrentDistance = 20.0f;
    [SerializeField] private Vector2 m_DistanceRange = new Vector2(2.0f, 10.0f);
    [SerializeField] private float m_DistanceSensitivity = 12.0f;

    // Rotation
    private Vector2 m_DesiredRotation = Vector3.zero;
    private Vector2 m_CurrentRotation = Vector3.zero;

    // Distance
    private float m_DesiredDistance = 0.0f;


    void Awake()
    {
        SetCurrentTransform();
        m_DesiredRotation = m_CurrentRotation;
        m_DesiredDistance = m_CurrentDistance;
    }

    void Update()
    {
        if(AutoRotate)
        {
            Vector2 deltaRotation = new Vector2(0.0f, m_AutoRotationSpeed * Time.deltaTime);
            if(Input.GetMouseButton(2))
            {
                deltaRotation.x = -Input.GetAxis("Mouse Y") * m_RotationSensitivity;
            }
            m_DesiredRotation += deltaRotation;
            m_DesiredRotation.x = Mathf.Clamp(m_DesiredRotation.x, m_XAngleRange.x, m_XAngleRange.y);
        }
        else if(Input.GetMouseButton(2))
        {
            Vector2 deltaRotation = new Vector2(-Input.GetAxis("Mouse Y"), Input.GetAxis("Mouse X")) * m_RotationSensitivity;
            m_DesiredRotation += deltaRotation;
            m_DesiredRotation.x = Mathf.Clamp(m_DesiredRotation.x, m_XAngleRange.x, m_XAngleRange.y);
        }

        m_DesiredDistance -= Input.mouseScrollDelta.y * m_DistanceSensitivity;
        m_DesiredDistance = Mathf.Clamp(m_DesiredDistance, m_DistanceRange.x, m_DistanceRange.y);


        m_CurrentDistance = FixedLerpSmoothing(m_CurrentDistance, m_DesiredDistance, 0.95f);
        m_CurrentRotation = FixedLerpSmoothing(m_CurrentRotation, m_DesiredRotation, 0.95f);

        Vector3 targetOffset = Quaternion.Euler(m_CurrentRotation) * -Vector3.forward * m_CurrentDistance;
        m_TargetCameraTransform.position = m_LookTarget.position + targetOffset;
        m_TargetCameraTransform.LookAt(m_LookTarget.position);
    }

    // Reference https://www.youtube.com/watch?v=LSNQuFEDOyQ
    private float FixedLerpSmoothing(float a, float b, float F)
    {
        float f1 = (1 - F) * a + F * b;
        float r = float.MaxValue;
        if(a != b) r = (f1 - b) / (a - b);
        return Mathf.Lerp(a, b, 1 - Mathf.Pow(r, Time.deltaTime));
    }

    private Vector2 FixedLerpSmoothing(Vector2 a, Vector2 b, float F)
    {
        return new Vector2(FixedLerpSmoothing(a.x, b.x, F), FixedLerpSmoothing(a.y, b.y, F));
    }

    public void SetCurrentTransform()
    {
        m_DesiredRotation = new Vector2(m_DesiredRotation.x, 
                                        Angle.FromDegree(m_DesiredRotation.y).PositiveNormalizedDegree);
        m_CurrentRotation = new Vector2(Angle.FromDegree(m_TargetCameraTransform.eulerAngles.x).NormalizedDegree,
                                        m_TargetCameraTransform.eulerAngles.y);
        m_CurrentDistance = Vector3.Magnitude(m_TargetCameraTransform.position - m_LookTarget.position);
    }
}
