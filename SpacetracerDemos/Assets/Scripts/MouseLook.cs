using UnityEngine;
using UnityEngine.InputSystem;

// https://www.reddit.com/r/Unity3D/comments/1iy5scl/whats_the_proper_way_to_code_an_fps_mouse_look/
public class MouseLook : MonoBehaviour
{
    public float speed = 0.1f;
    private float pitch, yaw;
    private InputAction mouseLookAction;

    private void Start()
    {
        mouseLookAction = InputSystem.actions.FindAction("Look");
    }
    
    private void Update()
    {
        var mouseDelta = mouseLookAction.ReadValue<Vector2>();
        pitch += mouseDelta.y * speed;
        yaw += mouseDelta.x * speed;

        // Clamp pitch to avoid issues and sign flips at +/- 90
        pitch = Mathf.Clamp(pitch, -89, 89);

        var phi = pitch * Mathf.Deg2Rad;
        var theta = yaw * Mathf.Deg2Rad;

        var sinTheta = Mathf.Sin(theta);
        var cosTheta = Mathf.Cos(theta);
        var sinPhi = Mathf.Sin(phi);
        var cosPhi = Mathf.Cos(phi);

        // Alternatively, if you want pitch to be able to exceed 90/-90 without freaking out, remove the above transform.forward call and calculate the spherical up vector directly
        var fwd = new Vector3(cosPhi * sinTheta, sinPhi, cosPhi * cosTheta);
        var up = new Vector3(-sinPhi * sinTheta, cosPhi, -sinPhi * cosTheta);
        transform.rotation = Quaternion.LookRotation(fwd, up);
    }
}