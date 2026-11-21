using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(SphereCollider))]
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private float interactDistance = 2f;
    [SerializeField] private UnityEvent onInteract;

    private Canvas canvas;
    private bool isPlayerInRange;

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;

        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = interactDistance / transform.lossyScale.x;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        isPlayerInRange = true;
        canvas.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        isPlayerInRange = false;
        canvas.enabled = false;
    }

    private void Update()
    {
        if(isPlayerInRange && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            onInteract.Invoke();
        }
    }

    private void LateUpdate()
    {
        Camera activeCamera = Camera.main;
        if(activeCamera == null) return;
        transform.rotation = activeCamera.transform.rotation;
    }
}
