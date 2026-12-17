using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonNage : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float volumeMax = 0.6f;
    [SerializeField, Range(0.01f, 1f)] float seuilDeplacement = 0.05f;
    [SerializeField, Range(1f, 30f)] float seuilRotation = 5f;
    [SerializeField, Range(0.5f, 10f)] float vitesseFondu = 4f;

    AudioSource source;
    Vector3 dernierePosition;
    Quaternion derniereRotation;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.volume = 0f;
        source.Play();
        dernierePosition = transform.position;
        derniereRotation = transform.rotation;
    }

    // son seulement quand on nage ou tourne
    void Update()
    {
        if (Time.deltaTime <= 0f) return;

        float deplacement = (transform.position - dernierePosition).magnitude / Time.deltaTime;
        float rotation = Quaternion.Angle(transform.rotation, derniereRotation) / Time.deltaTime;
        bool bouge = deplacement > seuilDeplacement || rotation > seuilRotation;

        source.volume = Mathf.MoveTowards(source.volume, bouge ? volumeMax : 0f, vitesseFondu * Time.deltaTime);

        dernierePosition = transform.position;
        derniereRotation = transform.rotation;
    }
}