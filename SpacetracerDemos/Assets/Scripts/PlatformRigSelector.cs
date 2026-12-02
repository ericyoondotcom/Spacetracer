using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class PlatformRigSelector : MonoBehaviour
{
    [SerializeField] private GameObject desktopRig;
    [SerializeField] private GameObject xrRig;

    private void Awake()
    {
        desktopRig.SetActive(!XRPlatform.IsVR);
        xrRig.SetActive(XRPlatform.IsVR);
    }
}
