using UnityEngine;
using UnityEngine.InputSystem;

public class Walk : MonoBehaviour
{
    [SerializeField]
    float movementSpeed = 5f;
    [SerializeField]
    AnimationCurve bobCurve;
    [SerializeField]
    float bobCurveDuration = 1.0f;
    [SerializeField]
    Transform cameraTransform;

    private Rigidbody rb;
    private float startingCameraY;
    private InputAction moveAction;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody>();
        startingCameraY = cameraTransform.localPosition.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var moveInput = moveAction.ReadValue<Vector2>();
        Vector3 moveDir = cameraTransform.forward * moveInput.y + cameraTransform.right * moveInput.x;
        rb.linearVelocity = new Vector3(
            moveDir.x * movementSpeed,
            rb.linearVelocity.y,
            moveDir.z * movementSpeed
        );

        bool isMoving = moveInput != Vector2.zero;
        if (isMoving)
        {
            float bobAmount = bobCurve.Evaluate(Time.time % bobCurveDuration / bobCurveDuration);
            cameraTransform.localPosition = new Vector3(cameraTransform.localPosition.x, startingCameraY + bobAmount, cameraTransform.localPosition.z);
        }
    }
}
