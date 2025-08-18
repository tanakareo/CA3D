using UnityEngine;

public class CA3DEditBrush : MonoBehaviour
{
    private float m_Radius = 1;
    public float Radius => m_Radius;
    public void SetRadius(int radius)
    {
        m_Radius = radius;
    }
    private Vector3Int m_Position;
    public Vector3Int Position => m_Position;
    private int m_StateValue = 1;
    public int StateValue => m_StateValue;
    public void SetStateValue(int stateValue)
    {
        m_StateValue = stateValue;
    }

    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private Camera m_Camera;
    [SerializeField] private Transform m_CA3DTransform;
    [SerializeField] private float m_RayLength = 400.0f;

    public void UpdateBrushPosition()
    {
        Vector2 viewportMousePosition = m_Camera.ScreenToViewportPoint(Input.mousePosition);

        if(viewportMousePosition.x > 1.0f || viewportMousePosition.x < 0.0f || viewportMousePosition.y > 1.0f || viewportMousePosition.y < 0.0f) return;
        Ray ray = m_Camera.ViewportPointToRay(viewportMousePosition);
        Matrix4x4 ca3DWorldToLocalMatrix = m_CA3DTransform.worldToLocalMatrix;
        ray.origin = ca3DWorldToLocalMatrix * new Vector4(ray.origin.x, ray.origin.y, ray.origin.z, 1.0f);
        ray.direction = ray.direction.normalized;
        ray.direction = ca3DWorldToLocalMatrix * new Vector4(ray.direction.x, ray.direction.y, ray.direction.z, 0.0f);
        ray.origin += 0.5f * m_CA3D.GridSize.CurrentValue * Vector3.one;
        float cellSize = m_CA3DTransform.localScale.x;
        Vector3 point = ray.GetPoint(m_RayLength * cellSize);
        m_Position = new Vector3Int((int)point.x, (int)point.y, (int)point.z);
    }
}
