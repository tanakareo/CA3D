using UnityEngine;
using R3;

public class CA3DScaler : MonoBehaviour
{
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private Transform m_CA3DTransform;
    [SerializeField] private CA3DRaytracing m_CA3DRaytracing;

    void Start()
    {
        UpdateCA3DScale();
        m_CA3D.GridSize.Subscribe( v =>
            {
                UpdateCA3DScale();
            }
        ).AddTo(this);

        m_CA3DRaytracing.CA3DScale.Subscribe( v =>
            {
                UpdateCA3DScale();
            }
        ).AddTo(this);
    }

    private void UpdateCA3DScale()
    {
        m_CA3DTransform.localScale = Vector3.one * m_CA3DRaytracing.CA3DScale.CurrentValue / m_CA3D.GridSize.CurrentValue;
    }
}
