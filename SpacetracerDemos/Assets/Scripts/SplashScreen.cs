using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    private InputAction startAction;

    private void Start()
    {
        startAction = new InputAction(binding: "<Keyboard>/space");
        startAction.Enable();
    }

    private void OnDestroy()
    {
        startAction.Disable();
        startAction.Dispose();
    }
    
    private void Update()
    {
        if(startAction.triggered)
        {
            SceneManager.LoadScene("GYA6");
        }
    }
}