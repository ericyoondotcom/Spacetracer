using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GhostHealth : MonoBehaviour
{
    [SerializeField]
    Transform visuals;
    [SerializeField]
    float centerHeight = 0.7f;
    [SerializeField]
    AudioSource hitSource;
    [SerializeField]
    AudioClip hitClip;
    [SerializeField]
    int hitsToKill = 10;
    [SerializeField]
    float hitInterval = 0.3f;
    [SerializeField]
    float comboResetTime = 0.5f;
    [SerializeField]
    float pitchStepSemitones = 1f;
    [SerializeField]
    float hitPunchScale = 0.25f;
    [SerializeField]
    float hitPunchDuration = 0.6f;
    [SerializeField]
    int damagePerHit = 20;
    [SerializeField]
    float damageNumberSize = 3f;
    [SerializeField]
    AudioClip deathClip;
    [SerializeField]
    float deathDuration = 1.2f;
    [SerializeField]
    float deathSpinSpeed = 1440f;

    public event Action<GhostHealth> Died;

    private Ghost ghost;
    private GhostVoice voice;
    private NavMeshAgent agent;
    private Vector3 visualsRestScale;
    private int hitCount;
    private int combo;
    private float lastHitTime = float.NegativeInfinity;
    private float nextHitTime;
    private bool dead;

    private void Awake()
    {
        ghost = GetComponent<Ghost>();
        voice = GetComponent<GhostVoice>();
        visualsRestScale = visuals.localScale;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (dead) return;

        float punchProgress = Mathf.Clamp01((Time.time - lastHitTime) / hitPunchDuration);
        visuals.localScale = visualsRestScale * (1f + hitPunchScale * Mathf.Pow(1f - punchProgress, 3f));

        Vector3 center = visuals.TransformPoint(Vector3.up * centerHeight);
        if (Time.time < nextHitTime) return;
        if (Flashlight.Active == null || !Flashlight.Active.IsIlluminating(center)) return;

        Hit(center);
    }

    private void Hit(Vector3 center)
    {
        if (Time.time - lastHitTime > comboResetTime) combo = 0;

        hitSource.pitch = Mathf.Pow(2f, combo * pitchStepSemitones / 12f);
        hitSource.PlayOneShot(hitClip);
        combo++;
        hitCount++;
        lastHitTime = Time.time;
        nextHitTime = Time.time + hitInterval;

        Vector3 towardViewer = (Camera.main.transform.position - center).normalized;
        Vector3 numberPosition = center + towardViewer * 0.9f + UnityEngine.Random.insideUnitSphere * 0.25f;
        DamageNumber.Spawn(numberPosition, damagePerHit, damageNumberSize);

        if (hitCount >= hitsToKill) StartCoroutine(Die());
    }

    private IEnumerator Die()
    {
        dead = true;
        ghost.enabled = false;
        agent.isStopped = true;
        float deathSoundDuration = voice.SpeakFinal(deathClip);

        Vector3 startScale = visuals.localScale;
        float startTime = Time.time;
        float progress = 0f;
        while (progress < 1f)
        {
            progress = Mathf.Clamp01((Time.time - startTime) / deathDuration);
            visuals.Rotate(0f, deathSpinSpeed * progress * Time.deltaTime, 0f, Space.Self);
            visuals.localScale = startScale * (1f - progress * progress);
            yield return null;
        }

        Died?.Invoke(this);
        yield return new WaitForSeconds(Mathf.Max(0f, deathSoundDuration - deathDuration));
        Destroy(gameObject);
    }
}
