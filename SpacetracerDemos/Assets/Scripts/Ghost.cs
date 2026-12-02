using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Ghost : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField]
    Transform visuals;
    [SerializeField]
    Transform body;
    [SerializeField]
    Color[] palette =
    {
        new Color(0f, 1f, 1f),
        new Color(1f, 0.6f, 0.1f),
        new Color(1f, 0.1f, 0.1f),
        new Color(1f, 0.55f, 0.8f),
    };
    [SerializeField]
    float wanderRadius = 10f;
    [SerializeField]
    float bobAmplitude = 0.15f;
    [SerializeField]
    float bobFrequency = 0.5f;

    private NavMeshAgent agent;
    private Vector3 visualsRestPosition;
    private float bobPhase;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        visualsRestPosition = visuals.localPosition;
        bobPhase = Random.value * Mathf.PI * 2f;

        var block = new MaterialPropertyBlock();
        block.SetColor(BaseColorId, palette[Random.Range(0, palette.Length)]);
        body.GetComponentInChildren<Renderer>().SetPropertyBlock(block);
    }

    private void Update()
    {
        float bob = Mathf.Sin(Time.time * bobFrequency * Mathf.PI * 2f + bobPhase) * bobAmplitude;
        visuals.localPosition = visualsRestPosition + Vector3.up * bob;

        if (!agent.isOnNavMesh) return;

        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f;
        if (arrived || agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            if (TryFindNavMeshPoint(transform.position, wanderRadius, out Vector3 destination))
            {
                agent.SetDestination(destination);
            }
        }
    }

    public static bool TryFindNavMeshPoint(Vector3 origin, float radius, out Vector3 point)
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        Vector3 candidate = origin + new Vector3(offset.x, 0f, offset.y);
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            point = hit.position;
            return true;
        }
        point = origin;
        return false;
    }
}
