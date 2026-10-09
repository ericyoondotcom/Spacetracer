using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DistanceActivatedAudio : MonoBehaviour
{
    [SerializeField]
    float triggerDistance;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        if(listener == null) return;

        float distance = Vector3.Distance(listener.transform.position, transform.position);
        if(distance <= triggerDistance)
        {
            if(!audioSource.isPlaying) audioSource.Play();
        }
        else
        {
            if(audioSource.isPlaying) audioSource.Stop();
        }
    }
}
