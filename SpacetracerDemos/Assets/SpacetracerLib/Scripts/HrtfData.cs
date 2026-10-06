using UnityEngine;

public class HrtfData : ScriptableObject
{
    [SerializeField]
    int sampleRate;
    [SerializeField]
    string databaseName;
    [SerializeField]
    string listenerName;
    [SerializeField]
    string title;

    [SerializeField]
    HrtfMeasurement[] measurements;

    public void Initialize(int sampleRate, string databaseName, string listenerName, string title, HrtfMeasurement[] measurements)
    {
        this.sampleRate = sampleRate;
        this.databaseName = databaseName;
        this.listenerName = listenerName;
        this.title = title;
        this.measurements = measurements;
    }
}

[System.Serializable]
public class HrtfMeasurement
{
    [SerializeField]
    float[] irLeft;
    [SerializeField]
    float[] irRight;
    [SerializeField]
    float[] delayLeft;
    [SerializeField]
    float[] delayRight;
    [SerializeField]
    float distance;
    [SerializeField]
    Vector3 direction;

    public HrtfMeasurement(float[] irLeft, float[] irRight, float[] delayLeft, float[] delayRight, float distance, Vector3 direction)
    {
        this.irLeft = irLeft;
        this.irRight = irRight;
        this.delayLeft = delayLeft;
        this.delayRight = delayRight;
        this.distance = distance;
        this.direction = direction;
    }
}