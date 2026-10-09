using UnityEngine;

public class ActivateSpatialization : MonoBehaviour
{
    [SerializeField]
    SpacetracerListener spacetracerListener;

    public void SetSpatializationActive(bool active)
    {
        spacetracerListener.useHrtf = active;
    }
}
