using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    private InputAction startAction;

    private void OnEnable()
    {
        startAction = InputSystem.actions.FindAction("StartGame");
        startAction.performed += OnStartPerformed;
        startAction.Enable();
    }

    private void OnDisable()
    {
        startAction.performed -= OnStartPerformed;
    }

    private void OnStartPerformed(InputAction.CallbackContext context)
    {
        SceneManager.LoadScene("GYA6");
    }
}
