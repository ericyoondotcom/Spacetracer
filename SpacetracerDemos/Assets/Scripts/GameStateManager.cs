using UnityEngine;
using UnityEngine.InputSystem;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [SerializeField] private bool isSpacetracerEnabled = true;

    public bool IsSpacetracerEnabled => isSpacetracerEnabled;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ApplySpacetracerState();
    }

    private void Update()
    {
        if(Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            isSpacetracerEnabled = !isSpacetracerEnabled;
            ApplySpacetracerState();
        }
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
