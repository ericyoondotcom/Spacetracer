using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    private const float Lifetime = 0.8f;
    private const float RiseDistance = 0.5f;
    private static readonly Color TextColor = new Color(1f, 0.9f, 0.2f);

    private TextMeshPro label;
    private Transform viewer;
    private Vector3 startPosition;
    private float spawnTime;

    public static void Spawn(Vector3 position, int amount, float fontSize)
    {
        var numberObject = new GameObject("Damage Number");
        numberObject.transform.position = position;

        var label = numberObject.AddComponent<TextMeshPro>();
        label.text = amount.ToString();
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = TextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;

        numberObject.AddComponent<DamageNumber>();
    }

    private void Awake()
    {
        label = GetComponent<TextMeshPro>();
        viewer = Camera.main.transform;
        startPosition = transform.position;
        spawnTime = Time.time;
    }

    private void Update()
    {
        float progress = (Time.time - spawnTime) / Lifetime;
        if (progress >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        float eased = 1f - Mathf.Pow(1f - progress, 3f);
        transform.position = startPosition + Vector3.up * RiseDistance * eased;
        transform.rotation = Quaternion.LookRotation(transform.position - viewer.position);
        label.alpha = 1f - progress * progress;
    }
}
