using UnityEngine;

// le joueur grossit a chaque evolution
public class CroissanceJoueur : MonoBehaviour
{
    [SerializeField] ProgressionJoueur progression;
    [SerializeField] float[] echelleParStade = { 1f, 1.5f, 2.2f, 3f, 4f };
    [SerializeField, Range(0.5f, 5f)] float vitesseCroissance = 2f;
    [SerializeField] AudioClip sonEvolution;
    [SerializeField, Range(0f, 1f)] float volumeEvolution = 0.8f;

    float echelleCible = 1f;

    void Start()
    {
        echelleCible = transform.localScale.x;
        if (progression != null) progression.quandEvolution.AddListener(Evoluer);
    }

    void Evoluer(int stade)
    {
        int index = Mathf.Clamp(stade - 1, 0, echelleParStade.Length - 1);
        echelleCible = echelleParStade[index];
        if (sonEvolution != null) AudioSource.PlayClipAtPoint(sonEvolution, Camera.main.transform.position, volumeEvolution);
        Debug.Log($"Evolution : stade {stade}, echelle {echelleCible}");
    }

    // croissance douce vers la nouvelle taille
    void Update()
    {
        float actuelle = transform.localScale.x;
        if (Mathf.Approximately(actuelle, echelleCible)) return;

        float nouvelle = Mathf.Lerp(actuelle, echelleCible, Time.deltaTime * vitesseCroissance);
        if (Mathf.Abs(nouvelle - echelleCible) < 0.001f) nouvelle = echelleCible;
        transform.localScale = Vector3.one * nouvelle;
    }
}