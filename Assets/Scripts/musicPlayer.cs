using UnityEngine;

public class musicPlayer : MonoBehaviour
{
    public AudioClip [] music;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
    }

    private AudioClip GetRandomMusic()
    {
        return music[Random.Range(0, music.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.clip = GetRandomMusic();
            audioSource.Play();
        }
    }
}
