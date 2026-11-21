using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] private Vector3 start;
    [SerializeField] private Vector3 end;
    [SerializeField] private float speed = 15f;
    [SerializeField] private GameObject carBody;
    [SerializeField] private List<Material> materials;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float fadeOutDistance = 5f;

    private float progress;
    private float startVolume;

    void Start()
    {
        transform.position = start;
        startVolume = audioSource.volume;
        audioSource.timeSamples = Random.Range(0, audioSource.clip.samples);
        carBody.GetComponent<Renderer>().material = materials[Random.Range(0, materials.Count)];
    }

    void Update()
    {
        progress += speed * Time.deltaTime / Vector3.Distance(start, end);
        transform.position = Vector3.Lerp(start, end, progress);

        float distanceToEnd = (1f - progress) * Vector3.Distance(start, end);
        audioSource.volume = startVolume * Mathf.Clamp01(distanceToEnd / fadeOutDistance);

        if (progress >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
