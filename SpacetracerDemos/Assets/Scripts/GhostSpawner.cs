using System.Collections;
using UnityEngine;

public class GhostSpawner : MonoBehaviour
{
    [SerializeField]
    Ghost ghostPrefab;
    [SerializeField]
    int ghostCount = 5;
    [SerializeField]
    float spawnRadius = 15f;
    [SerializeField]
    float minDistanceFromPlayer = 7f;
    [SerializeField]
    float respawnDelay = 5f;

    private void Start()
    {
        for (int i = 0; i < ghostCount; i++)
        {
            if (!TrySpawnGhost())
            {
                Debug.LogWarning("GhostSpawner could not place a ghost. Is the NavMesh baked?", this);
                return;
            }
        }
    }

    private bool TrySpawnGhost()
    {
        Vector3 playerPosition = Camera.main.transform.position;
        for (int attempt = 0; attempt < 100; attempt++)
        {
            if (!Ghost.TryFindNavMeshPoint(transform.position, spawnRadius, out Vector3 point)) continue;

            Vector3 offset = point - playerPosition;
            offset.y = 0f;
            if (offset.magnitude <= minDistanceFromPlayer) continue;

            Ghost ghost = Instantiate(ghostPrefab, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            ghost.GetComponent<GhostHealth>().Died += OnGhostDied;
            return true;
        }
        return false;
    }

    private void OnGhostDied(GhostHealth ghost)
    {
        StartCoroutine(RespawnAfterDelay());
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        if (!TrySpawnGhost())
        {
            Debug.LogWarning("GhostSpawner could not respawn a ghost.", this);
        }
    }
}
