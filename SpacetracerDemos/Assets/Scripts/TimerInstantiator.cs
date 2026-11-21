using UnityEngine;

public class TimerInstantiator : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float interval = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;
            Instantiate(prefab, transform.position, transform.rotation);
        }
    }
}
