
using UnityEngine;

public class Effet_Plante_Flottante : MonoBehaviour
{
    [Header("Vertical Movement")]
    public float amplitude = 0.15f;
    public float frequency = 0.8f;

    [Header("Random Rotation")]
    public float rotationAmount = 5f;
    public float rotationSpeed = 0.5f;

    [Header("Randomness")]
    public float randomVariation = 0.3f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private float phase;
    private float randomAmplitude;
    private float randomFrequency;
    private float randomRotation;
    private float randomRotationSpeed;

    void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;

        // Random starting phase
        phase = Random.Range(0f, 100f);

        // Individual variations
        randomAmplitude = Random.Range(
            1f - randomVariation,
            1f + randomVariation
        );

        randomFrequency = Random.Range(
            1f - randomVariation,
            1f + randomVariation
        );

        randomRotation = Random.Range(
            1f - randomVariation,
            1f + randomVariation
        );

        randomRotationSpeed = Random.Range(
            1f - randomVariation,
            1f + randomVariation
        );
    }

    void Update()
    {
        float time = Time.time;

        // Vertical movement only
        float vertical = Mathf.Sin(
            time * frequency * randomFrequency + phase
        ) * amplitude * randomAmplitude;

        transform.localPosition = startPosition +
            Vector3.up * vertical;

        // Gentle random rotation
        float rotX = Mathf.Sin(time * rotationSpeed + phase)
            * rotationAmount * randomRotation;

        float rotY = Mathf.Sin(time * rotationSpeed * 0.7f + phase * 2f)
            * rotationAmount * randomRotation;

        float rotZ = Mathf.Sin(time * rotationSpeed * 0.5f + phase * 3f)
            * rotationAmount * randomRotation;

        transform.localRotation = startRotation *
            Quaternion.Euler(rotX, rotY, rotZ);
    }
}
