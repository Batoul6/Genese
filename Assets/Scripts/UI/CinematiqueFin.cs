
using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class CinematiqueFin : MonoBehaviour
{
    [Header("Progression")]
    [SerializeField] ProgressionJoueur progressionJoueur;
    [SerializeField] int stadeFinal = 5;

    [Header("Cinématique de fin")]
    [SerializeField] VideoPlayer videoFin;
    [SerializeField] GameObject fenetreVideoFin;
    [SerializeField] VideoClip clipFin;

    bool dejaLancee = false;

    void Start()
    {
        // Cacher la fenêtre au démarrage
        fenetreVideoFin.SetActive(false);

        videoFin.playOnAwake = false;
        videoFin.isLooping = false;

        // Écouter les évolutions du joueur
        progressionJoueur.quandEvolution.AddListener(VerifierFin);
    }

    void OnDestroy()
    {
        if (progressionJoueur != null)
            progressionJoueur.quandEvolution.RemoveListener(VerifierFin);
    }

    void VerifierFin(int nouveauStade)
    {
        if (nouveauStade >= stadeFinal)
        {
            LancerCinematiqueFin();
        }
    }

    public void LancerCinematiqueFin()
    {
        if (dejaLancee) return;
        dejaLancee = true;

        fenetreVideoFin.SetActive(true);

        videoFin.clip = clipFin;
        videoFin.loopPointReached += FinVideo;

        StartCoroutine(PreparerVideo());
    }

    IEnumerator PreparerVideo()
    {
        videoFin.Prepare();

        while (!videoFin.isPrepared)
            yield return null;

        videoFin.Play();
    }

    void FinVideo(VideoPlayer player)
    {
        videoFin.loopPointReached -= FinVideo;
        fenetreVideoFin.SetActive(false);
    }
}
