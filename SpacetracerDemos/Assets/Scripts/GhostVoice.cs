using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GhostVoice : MonoBehaviour
{
    [SerializeField]
    AudioClip[] clips;
    [SerializeField]
    float minPause = 1f;
    [SerializeField]
    float maxPause = 4f;
    [SerializeField]
    float maxInitialDelay = 10f;
    [SerializeField]
    Vector2 pitchRange = new Vector2(0.85f, 1.15f);

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
    }

    private IEnumerator Start()
    {
        int clipIndex = -1;
        yield return new WaitForSeconds(Random.Range(0f, maxInitialDelay));

        while (true)
        {
            clipIndex = PickNextClip(clipIndex);
            audioSource.clip = clips[clipIndex];
            audioSource.Play();
            yield return new WaitForSeconds(audioSource.clip.length / audioSource.pitch + Random.Range(minPause, maxPause));
        }
    }

    public float SpeakFinal(AudioClip clip)
    {
        StopAllCoroutines();
        audioSource.clip = clip;
        audioSource.Play();
        return clip.length / audioSource.pitch;
    }

    private int PickNextClip(int previousIndex)
    {
        if (clips.Length < 2) return 0;
        int next = Random.Range(0, clips.Length - 1);
        return next >= previousIndex && previousIndex >= 0 ? next + 1 : next;
    }
}
