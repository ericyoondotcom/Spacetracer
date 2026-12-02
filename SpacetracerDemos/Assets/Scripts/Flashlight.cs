using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [SerializeField]
    Light spotLight;
    [SerializeField]
    InputAction holdAction;
    [SerializeField]
    AudioSource clickSource;
    [SerializeField]
    AudioClip clickClip;
    [SerializeField]
    AudioClip powerDownClip;
    [SerializeField]
    AudioSource humSource;
    [SerializeField]
    float drainPerSecond = 0.1f;
    [SerializeField]
    float rechargePerSecond = 0.025f;
    [SerializeField]
    float flickerThreshold = 0.3f;

    public static Flashlight Active { get; private set; }

    public float Battery { get; private set; } = 1f;

    private bool depleted;
    private bool flickeredOff;
    private float nextFlickerTime;

    private void Awake()
    {
        spotLight.enabled = false;
    }

    private void Start()
    {
        humSource.Play();
        humSource.Pause();
    }

    private void OnEnable()
    {
        holdAction.Enable();
        Active = this;
    }

    private void OnDisable()
    {
        holdAction.Disable();
        if (Active == this) Active = null;
    }

    public bool IsIlluminating(Vector3 point)
    {
        if (!spotLight.enabled) return false;

        Vector3 origin = spotLight.transform.position;
        Vector3 toPoint = point - origin;
        if (toPoint.magnitude > spotLight.range) return false;
        if (Vector3.Angle(spotLight.transform.forward, toPoint) > spotLight.spotAngle * 0.5f) return false;
        return !Physics.Linecast(origin, point, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private void Update()
    {
        bool held = holdAction.IsPressed();
        if (!held) depleted = false;

        bool switchedOn = held && !depleted;
        if (switchedOn)
        {
            Battery = Mathf.Max(0f, Battery - drainPerSecond * Time.deltaTime);
            if (Battery <= 0f)
            {
                depleted = true;
                clickSource.PlayOneShot(powerDownClip);
            }
        }
        else
        {
            Battery = Mathf.Min(1f, Battery + rechargePerSecond * Time.deltaTime);
        }

        UpdateFlicker(switchedOn && !depleted);
        SetLit(switchedOn && !depleted && !flickeredOff);
    }

    private void UpdateFlicker(bool switchedOn)
    {
        if (!switchedOn || Battery >= flickerThreshold)
        {
            flickeredOff = false;
            nextFlickerTime = Time.time + Random.Range(0.1f, 0.6f);
            return;
        }
        if (Time.time < nextFlickerTime) return;

        float weakness = 1f - Battery / flickerThreshold;
        flickeredOff = !flickeredOff;
        nextFlickerTime = Time.time + (flickeredOff
            ? Random.Range(0.03f, 0.08f + 0.3f * weakness)
            : Random.Range(0.05f, 0.05f + 1.2f * (1f - weakness)));
    }

    private void SetLit(bool lit)
    {
        if (spotLight.enabled == lit) return;

        spotLight.enabled = lit;
        clickSource.PlayOneShot(clickClip);
        if (lit)
        {
            humSource.UnPause();
        }
        else
        {
            humSource.Pause();
        }
    }
}
