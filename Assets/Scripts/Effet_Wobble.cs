
using UnityEngine;

public class Effet_Wobble : MonoBehaviour
{
    public float amplitude = 5f;
    public float frequency = 1f;

    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        float wobble = Mathf.Sin(Time.time * frequency) * amplitude;

        transform.localRotation = startRotation *
            Quaternion.Euler(0, 0, wobble);
    }
}
