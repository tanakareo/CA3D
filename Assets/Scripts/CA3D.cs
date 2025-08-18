using UnityEngine;
using R3;

public class CA3D : MonoBehaviour
{
    public enum InitialStateShapeType { Sphere, Cube };

    [SerializeField] private ComputeShader m_CA3DComputeShader;
    [SerializeField] private SerializableReactiveProperty<int> m_GridSize = new (8);
    public ReadOnlyReactiveProperty<int> GridSize => m_GridSize;
    [SerializeField] private CA3DEditBrush m_CA3DEditBrush;
    [SerializeField] private bool m_IsWrapped = true;

    // InitialState
    private InitialStateShapeType m_InitialStateShape = InitialStateShapeType.Cube;
    public InitialStateShapeType InitialStateShape => m_InitialStateShape;
    public void SetInitialStateShapeType(InitialStateShapeType newType)
    {
        m_InitialStateShape = newType;
        InitializeCellStates();
    }
    private int m_InitialStateShapeSize = 1;
    public int InitialStateShapeSize => m_InitialStateShapeSize;
    public void SetInitialStateShapeSize(int size)
    {
        m_InitialStateShapeSize = size;
        InitializeCellStates();
    }
    private float m_InitialStateShapeDensity = 1.0f;
    public float InitialStateShapeDensity => m_InitialStateShapeDensity;
    public void SetInitialStateShapeDensity(float density)
    { 
        m_InitialStateShapeDensity = Mathf.Clamp01(density); 
        InitializeCellStates();
    }

    private RenderTexture m_CellStatesTexture;
    public RenderTexture CellStatesTexture => m_CellStatesTexture;
    private RenderTexture m_PreviousCellStatesTexture;
    public RenderTexture PreviousCellStatesTexture => m_PreviousCellStatesTexture;

    private CARule m_CARule = new CARule(1, 1, 2, false);

    public bool IsPlaying { get; private set; } = true;

    private float m_TimeSinceLastStep = 0.0f;
    private readonly ReactiveProperty<float> m_StepInterval = new (0.15f);
    public ReadOnlyReactiveProperty<float> StepInterval => m_StepInterval;
    public float NormalizedTimeSinceLastStep => StepInterval.CurrentValue <= 0 ? 1 : m_TimeSinceLastStep / StepInterval.CurrentValue;

    private static class CSParameters
    {
        private static readonly string s_KernelInitializeCellStates = "InitializeCellStates";
        public static string KernelInitializeCellStates => s_KernelInitializeCellStates;

        private static readonly string s_KernelStep = "Step";
        public static string KernelStep => s_KernelStep;

        private static readonly string s_KernelEditCellStates = "EditCellStates";
        public static string KernelEditCellStates => s_KernelEditCellStates;

        private static readonly int s_CellStatesTexture = Shader.PropertyToID("_CellStatesTexture");
        public static int CellStatesTexture => s_CellStatesTexture;

        private static readonly int s_PreviousCellStatesTexture = Shader.PropertyToID("_PreviousCellStatesTexture");
        public static int PreviousCellStatesTexture => s_PreviousCellStatesTexture;

        private static readonly int s_GridSize = Shader.PropertyToID("_GridSize");
        public static int GridSize => s_GridSize;

        private static readonly int s_SurviveRule = Shader.PropertyToID("_SurviveRule");
        public static int SurviveRule => s_SurviveRule;
        
        private static readonly int s_BornRule = Shader.PropertyToID("_BornRule");
        public static int BornRule => s_BornRule;

        private static readonly int s_StateCounts = Shader.PropertyToID("_StateCounts");
        public static int StateCounts => s_StateCounts;

        private static readonly int s_IsMooreNeighborhood = Shader.PropertyToID("_IsMooreNeighborhood");
        public static int IsMooreNeighborhood => s_IsMooreNeighborhood;

        private static readonly int s_Frame = Shader.PropertyToID("_Frame");
        public static int Frame => s_Frame;

        private static readonly int s_IsWrapped = Shader.PropertyToID("_IsWrapped");
        public static int IsWrapped => s_IsWrapped;

        private static readonly int s_BrushRadius = Shader.PropertyToID("_BrushRadius");
        public static int BrushRadius => s_BrushRadius;

        private static readonly int s_BrushPosition = Shader.PropertyToID("_BrushPosition");
        public static int BrushPosition => s_BrushPosition;

        private static readonly int s_BrushStateValue = Shader.PropertyToID("_BrushStateValue");
        public static int BrushStateValue => s_BrushStateValue;

        private static readonly int s_InitialStateShape = Shader.PropertyToID("_InitialStateShape");
        public static int InitialStateShape => s_InitialStateShape;

        private static readonly int s_InitialStateShapeDensity = Shader.PropertyToID("_InitialStateShapeDensity");
        public static int InitialStateShapeDensity => s_InitialStateShapeDensity;

        private static readonly int s_InitialStateShapeSize = Shader.PropertyToID("_InitialStateShapeSize");
        public static int InitialStateShapeSize => s_InitialStateShapeSize;
    }

    void OnEnable()
    {
        m_CA3DComputeShader.SetInt(CSParameters.GridSize, m_GridSize.Value);
        InitCellStatesTextures();
        InitializeCellStates();
    }

    private void Update()
    {
        if(Input.GetMouseButton(0))
        {
            m_CA3DEditBrush.UpdateBrushPosition();
            EditCellStates();
        }

        if(IsPlaying == false) return;
        Step();
    }

    private void FixedUpdate()
    {
        m_CA3DComputeShader.SetInt(CSParameters.GridSize, m_GridSize.Value);
        m_CA3DComputeShader.SetInt(CSParameters.SurviveRule, m_CARule.SurviveRule);
        m_CA3DComputeShader.SetInt(CSParameters.BornRule, m_CARule.BornRule);
        m_CA3DComputeShader.SetInt(CSParameters.StateCounts, m_CARule.StateCounts);
        m_CA3DComputeShader.SetBool(CSParameters.IsMooreNeighborhood, m_CARule.IsMooreNeighborhood);
        m_CA3DComputeShader.SetInt(CSParameters.Frame, Time.frameCount);
        m_CA3DComputeShader.SetBool(CSParameters.IsWrapped, m_IsWrapped);
    }

    private void OnDestroy()
    {
        ReleaseCellStatesTextures();
    }

    public void Resize(int newGridSize)
    {
        m_GridSize.Value = newGridSize;

        m_CellStatesTexture.Release();
        m_CellStatesTexture.width = m_GridSize.Value;
        m_CellStatesTexture.height = m_GridSize.Value;
        m_CellStatesTexture.volumeDepth = m_GridSize.Value;
        
        m_PreviousCellStatesTexture.Release();
        m_PreviousCellStatesTexture.width = m_GridSize.Value;
        m_PreviousCellStatesTexture.height = m_GridSize.Value;
        m_PreviousCellStatesTexture.volumeDepth = m_GridSize.Value;

        m_CA3DComputeShader.SetInt(CSParameters.GridSize, m_GridSize.Value);
    }

    public void InitializeCellStates()
    {
        m_TimeSinceLastStep = 0;
        SetCellStatesTextures(CSParameters.KernelInitializeCellStates);

        m_CA3DComputeShader.SetInt(CSParameters.InitialStateShape, (int)m_InitialStateShape);
        m_CA3DComputeShader.SetFloat(CSParameters.InitialStateShapeDensity, m_InitialStateShapeDensity);
        m_CA3DComputeShader.SetInt(CSParameters.InitialStateShapeSize, m_InitialStateShapeSize);
        
        Dispatch(CSParameters.KernelInitializeCellStates, Vector3.one * m_GridSize.Value);
        Graphics.CopyTexture(m_CellStatesTexture, m_PreviousCellStatesTexture);
        SetCellStatesTextures(CSParameters.KernelStep);
    }

    public void Step()
    {
        m_TimeSinceLastStep += Time.deltaTime;
        if(m_TimeSinceLastStep > m_StepInterval.Value)
        {
            Graphics.CopyTexture(m_CellStatesTexture, m_PreviousCellStatesTexture);
            SetCellStatesTextures(CSParameters.KernelStep);
            Dispatch(CSParameters.KernelStep, Vector3.one * m_GridSize.Value);
            m_TimeSinceLastStep = 0.0f;
        }
    }

    private void EditCellStates()
    {
        m_CA3DComputeShader.SetFloat(CSParameters.BrushRadius, m_CA3DEditBrush.Radius);
        m_CA3DComputeShader.SetVector(CSParameters.BrushPosition, new Vector4(m_CA3DEditBrush.Position.x, m_CA3DEditBrush.Position.y, m_CA3DEditBrush.Position.z, 0.0f));
        m_CA3DComputeShader.SetInt(CSParameters.BrushStateValue, m_CA3DEditBrush.StateValue);
        SetCellStatesTextures(CSParameters.KernelEditCellStates);
        Dispatch(CSParameters.KernelEditCellStates, Vector3.one * m_GridSize.Value);
        SetCellStatesTextures(CSParameters.KernelStep);
    }

    private void SetCellStatesTextures(string kernelName)
    {
        int kernelIndex = m_CA3DComputeShader.FindKernel(kernelName);
        m_CA3DComputeShader.SetTexture(kernelIndex, CSParameters.CellStatesTexture, m_CellStatesTexture);
        m_CA3DComputeShader.SetTexture(kernelIndex, CSParameters.PreviousCellStatesTexture, m_PreviousCellStatesTexture);
    }

    private void InitCellStatesTextures()
    {
        if (m_CellStatesTexture == null || 
            m_CellStatesTexture.width != m_GridSize.Value || 
            m_CellStatesTexture.height != m_GridSize.Value || 
            m_CellStatesTexture.volumeDepth != m_GridSize.Value)
        {
            ReleaseCellStatesTextures();
            m_CellStatesTexture = new RenderTexture(m_GridSize.Value, m_GridSize.Value, 0, RenderTextureFormat.RInt, RenderTextureReadWrite.Linear)
            {
                dimension = UnityEngine.Rendering.TextureDimension.Tex3D,
                volumeDepth = m_GridSize.Value,
                enableRandomWrite = true,
            };
            m_PreviousCellStatesTexture = new RenderTexture(m_GridSize.Value, m_GridSize.Value, 0, RenderTextureFormat.RInt, RenderTextureReadWrite.Linear)
            {
                dimension = UnityEngine.Rendering.TextureDimension.Tex3D,
                volumeDepth = m_GridSize.Value,
                enableRandomWrite = true,
            };
            m_CellStatesTexture.Create();
            m_PreviousCellStatesTexture.Create();
        }
    }

    private void ReleaseCellStatesTextures()
    {
        m_CellStatesTexture?.Release();
        m_PreviousCellStatesTexture?.Release();
    }

    private void Dispatch(string kernelName, Vector3 threadNum)
    {
        int kernelIndex = m_CA3DComputeShader.FindKernel(kernelName);
        m_CA3DComputeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var z);
        m_CA3DComputeShader.Dispatch
        (
            kernelIndex,
            Mathf.CeilToInt(threadNum.x / x),
            Mathf.CeilToInt(threadNum.y / y),
            Mathf.CeilToInt(threadNum.z / z)
        );
    }

    public void Play()
    {
        IsPlaying = true;
    }

    public void Pause()
    {
        IsPlaying = false;
    }

    public void SetStepInterval(float newStepInterval)
    {
        m_StepInterval.Value = newStepInterval;
    }

    public void SetCARule(CARule newCARule)
    {
        m_CARule = newCARule;
    }
}