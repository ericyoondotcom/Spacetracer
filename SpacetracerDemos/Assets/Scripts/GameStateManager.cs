using UnityEngine;
using UnityEngine.InputSystem;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [SerializeField] private bool isSpacetracerEnabled = true;

    public bool IsSpacetracerEnabled => isSpacetracerEnabled;

    private InputAction toggleAction;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        toggleAction = InputSystem.actions.FindAction("ToggleSpacetracer");
        toggleAction.performed += OnTogglePerformed;
        toggleAction.Enable();
    }

    private void OnDisable()
    {
        toggleAction.performed -= OnTogglePerformed;
    }

    private void Start()
    {
        ApplySpacetracerState();
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        isSpacetracerEnabled = !isSpacetracerEnabled;
        ApplySpacetracerState();
    }

    private void ApplySpacetracerState()
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        if(listener == null) return;

        listener.useDelay = isSpacetracerEnabled;
        listener.useHrtf = isSpacetracerEnabled;
        listener.doRaytracing = isSpacetracerEnabled;
    }
}
