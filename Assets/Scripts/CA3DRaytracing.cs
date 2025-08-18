using UnityEngine;
using R3;

// [ExecuteInEditMode, ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
public class CA3DRaytracing : MonoBehaviour
{
    [SerializeField] private ComputeShader m_CA3DRaytracingComputeShader;
    [SerializeField] private Light m_DirectionalLight;
    [SerializeField] private CA3D m_CA3D;
    [SerializeField] private Transform m_CA3DTransform;

    [SerializeField] private RectTransform m_CanvasRectTransform;
    [SerializeField] private RectTransform m_RenderTextureRawImageRectTransform;
    [SerializeField] private RenderTexture m_Target;
    [SerializeField, Range(0.01f, 1)] private float m_RenderTextureDownScaler = 0.1f;
    [SerializeField] private SerializableReactiveProperty<float> m_CA3DScale = new (1.0f);

    public ReadOnlyReactiveProperty<float> CA3DScale => m_CA3DScale;
    private Vector2Int m_RenderTextureSize;
    public float RenderTextureDownScaler => m_RenderTextureDownScaler;
    public void SetRenderTextureDownScaler(float value) { m_RenderTextureDownScaler = Mathf.Clamp(value, 0.01f, 1.0f); }
    private Camera m_Camera;

    private static class CSParameters
    {
        private static readonly string s_KernelCSMain = "CSMain";
        public static string KernelCSMain => s_KernelCSMain;

        private static readonly int s_CellStatesTexture = Shader.PropertyToID("_CellStatesTexture");
        public static int CellStatesTexture => s_CellStatesTexture;

        private static readonly int s_PreviousCellStatesTexture = Shader.PropertyToID("_PreviousCellStatesTexture");
        public static int PreviousCellStatesTexture => s_PreviousCellStatesTexture;

        private static readonly int s_ResultTexture = Shader.PropertyToID("Result");
        public static int ResultTexture => s_ResultTexture;

        private static readonly int s_CameraToWorld = Shader.PropertyToID("_CameraToWorld");
        public static int CameraToWorld => s_CameraToWorld;
        
        private static readonly int s_CameraInverseProjection = Shader.PropertyToID("_CameraInverseProjection");
        public static int CameraInverseProjection => s_CameraInverseProjection;

        private static readonly int s_CA3DWorldToLocal = Shader.PropertyToID("_CA3DWorldToLocal");
        public static int CA3DWorldToLocal => s_CA3DWorldToLocal;

        private static readonly int s_DirectionalLight = Shader.PropertyToID("_DirectionalLight");
        public static int DirectionalLight => s_DirectionalLight;

        private static readonly int s_GridSize = Shader.PropertyToID("_GridSize");
        public static int GridSize => s_GridSize;

        private static readonly int s_CellSize = Shader.PropertyToID("_CellSize");
        public static int CellSize => s_CellSize;

        private static readonly int s_NormalizedTimeSinceLastStep = Shader.PropertyToID("_NormalizedTimeSinceLastStep");
        public static int NormalizedTimeSinceLastStep => s_NormalizedTimeSinceLastStep;
    }

    private void Init()
    {
        m_Camera = Camera.main;
    }

    void Start()
    {
        Init();
        UpdateCameraRect();
    }

    void Update()
    {
        UpdateRenderTextureSize();
        SetShaderParameters();
        Render();
    }

    void SetShaderParameters()
    {
        m_CA3DRaytracingComputeShader.SetMatrix(CSParameters.CameraToWorld, m_Camera.cameraToWorldMatrix);
        m_CA3DRaytracingComputeShader.SetMatrix(CSParameters.CameraInverseProjection, m_Camera.projectionMatrix.inverse);
        m_CA3DRaytracingComputeShader.SetMatrix(CSParameters.CA3DWorldToLocal, m_CA3DTransform.worldToLocalMatrix);
        Vector3 l = m_DirectionalLight.transform.forward;
        m_CA3DRaytracingComputeShader.SetVector(CSParameters.DirectionalLight, new Vector4(l.x, l.y, l.z, m_DirectionalLight.intensity));
        m_CA3DRaytracingComputeShader.SetInt(CSParameters.GridSize, m_CA3D.GridSize.CurrentValue);
        float cellSize = m_CA3DScale.Value / m_CA3D.GridSize.CurrentValue;
        m_CA3DRaytracingComputeShader.SetFloat(CSParameters.CellSize, cellSize);
        m_CA3DRaytracingComputeShader.SetFloat(CSParameters.NormalizedTimeSinceLastStep, m_CA3D.NormalizedTimeSinceLastStep);
        int kernelIndex = m_CA3DRaytracingComputeShader.FindKernel(CSParameters.KernelCSMain);
        m_CA3DRaytracingComputeShader.SetTexture(kernelIndex, CSParameters.CellStatesTexture, m_CA3D.CellStatesTexture);
        m_CA3DRaytracingComputeShader.SetTexture(kernelIndex, CSParameters.PreviousCellStatesTexture, m_CA3D.PreviousCellStatesTexture);
    }

    private void Render()
    {
        if(m_Target == null)
        {
            CreateRenderTexture();
        }
        else if(IsRenderTextureSizeChanged())
        {
            ResizeRenderTexture();
            UpdateCameraRect();
        }
        int kernelIndex = m_CA3DRaytracingComputeShader.FindKernel(CSParameters.KernelCSMain);
        m_CA3DRaytracingComputeShader.SetTexture(kernelIndex, CSParameters.ResultTexture, m_Target);
        Dispatch(kernelIndex, new Vector3(m_Target.width, m_Target.height, 1));
    }

    private void Dispatch(int kernel, Vector3 threadNum)
    {
        m_CA3DRaytracingComputeShader.GetKernelThreadGroupSizes(kernel, out var x, out var y, out var z);
        m_CA3DRaytracingComputeShader.Dispatch
        (
            kernel,
            Mathf.CeilToInt(threadNum.x / x),
            Mathf.CeilToInt(threadNum.y / y),
            Mathf.CeilToInt(threadNum.z / z)
        );
    }

    private void UpdateRenderTextureSize()
    {
        m_RenderTextureSize = new Vector2Int((int)(m_RenderTextureRawImageRectTransform.rect.width  * m_CanvasRectTransform.localScale.x * m_RenderTextureDownScaler), 
                                             (int)(m_RenderTextureRawImageRectTransform.rect.height * m_CanvasRectTransform.localScale.y * m_RenderTextureDownScaler));
    }

    private void UpdateCameraRect()
    {
        float width = 1.0f / Screen.width * m_Target.width / m_RenderTextureDownScaler;
        float height = 1.0f / Screen.height * m_Target.height / m_RenderTextureDownScaler;
        Rect newRect = new Rect(0.0f, 1.0f - height, width, height);
        m_Camera.rect = newRect;
    }

    private void CreateRenderTexture()
    {
        m_Target = new RenderTexture(m_RenderTextureSize.x, m_RenderTextureSize.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
        {
            enableRandomWrite = true
        };
        m_Target.Create();
    }

    private void ResizeRenderTexture()
    {
        m_Target?.Release();
        m_Target.width = m_RenderTextureSize.x;
        m_Target.height = m_RenderTextureSize.y;
        m_Target.Create();
    }

    private bool IsRenderTextureSizeChanged()
    {
        bool result =  m_Target.width != m_RenderTextureSize.x || m_Target.height != m_RenderTextureSize.y;
        return result;
    }
}
