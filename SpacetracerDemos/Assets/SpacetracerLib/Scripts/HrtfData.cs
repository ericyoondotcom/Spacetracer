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
    
    [field: SerializeField]
    public int MaxIrLength { get; private set; }
    [field: SerializeField]
    public float MaxDelay { get; private set; }

    public void Initialize(int sampleRate, string databaseName, string listenerName, string title, HrtfMeasurement[] measurements)
    {
        this.sampleRate = sampleRate;
        this.databaseName = databaseName;
        this.listenerName = listenerName;
        this.title = title;
        this.measurements = measurements;

        for(int i = 0; i < measurements.Length; i++)
        {
            MaxIrLength = Mathf.Max(MaxIrLength, measurements[i].IrLength);
            MaxDelay = Mathf.Max(MaxDelay, measurements[i].MaxDelay);
        }
    }

    public HrtfMeasurement GetMeasurementForDirection(Vector3 direction)
    {
        // Brute force nearest neighbor search
        HrtfMeasurement nearest = null;
        float maxDot = float.MinValue;
        foreach(HrtfMeasurement i in measurements)
        {
            float angle = Vector3.Dot(direction, i.Direction);
            if(angle > maxDot)
            {
                maxDot = angle;
                nearest = i;
            }
        }
        return nearest;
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
    float delayLeft;
    [SerializeField]
    float delayRight;
    [SerializeField]
    float distance;
    [SerializeField]
    Vector3 direction;

    public HrtfMeasurement(float[] irLeft, float[] irRight, float delayLeft, float delayRight, float distance, Vector3 direction)
    {
        this.irLeft = irLeft;
        this.irRight = irRight;
        this.delayLeft = delayLeft;
        this.delayRight = delayRight;
        this.distance = distance;
        this.direction = direction;
    }

    public float[] ConvolveLeft(float[] input) => AudioUtils.Convolve(input, irLeft);
    public float[] ConvolveRight(float[] input) => AudioUtils.Convolve(input, irRight);
    public int IrLength => Mathf.Max(irLeft.Length, irRight.Length);
    public float MaxDelay => Mathf.Max(delayLeft, delayRight);
    public float DelayLeft => delayLeft;
    public float DelayRight => delayRight;

    public Vector3 Direction => direction;
}