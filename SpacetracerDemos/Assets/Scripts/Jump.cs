using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

// https://discussions.unity.com/t/can-someone-help-me-make-a-simple-jump-script/145307
[RequireComponent(typeof(Rigidbody))]
public class Jump : MonoBehaviour {
    public Vector3 jumpForce = new Vector3(0, 2, 0);
    private InputAction jumpAction;
    private bool isGrounded;

    Rigidbody rb;
    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionStay()
    {
        isGrounded = true;
    }

    void Update()
    {
        if(jumpAction.triggered && isGrounded)
        {
            rb.AddForce(jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }
}