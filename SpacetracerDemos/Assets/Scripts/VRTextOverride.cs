using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class VRTextOverride : MonoBehaviour
{
    [SerializeField] private string vrText;

    private void Awake()
    {
        if(!XRPlatform.IsVR) return;
        GetComponent<TMP_Text>().text = vrText;
    }
}
