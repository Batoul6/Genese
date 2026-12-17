using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Indigolay.StylizedFPSUI.Lite;

public class GestionUI : MonoBehaviour
{

    [Header("Références")]
    [SerializeField] ProgressionJoueur progressionJoueur;

    [Header("UI MenuPrincipal")]
    [SerializeField] GameObject panneauMenuPrincipal;

    [Header("UI Options")]
    [SerializeField] GameObject panneauOptions;

    [Header("UI Progression")]
    [SerializeField] GameObject panneauProgression;
    [SerializeField] TMP_Text texteXpTotale;
    [SerializeField] TMP_Text texteXpForce;
    [SerializeField] TMP_Text texteXpVitalite;
    [SerializeField] TMP_Text texteXpVitesse;
    [SerializeField] TMP_Text texteStade;

    [Header("UI Vie")]
    [SerializeField] VieJoueur vieJoueur;
    [SerializeField] HUDHealth barreVie;
    [SerializeField] CanvasGroup groupeVie;
    [SerializeField] Image vignette;
    [SerializeField, Range(0.5f, 5f)] float dureeAffichageVie = 3f;

    float ratioVie = 1f;
    float finAffichageVie;
    float alphaVignette;

    [Header("Scènes")]
    [SerializeField] string nomSceneJeu = "SceneJeu";



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ecouter la vie du joueur
        if (vieJoueur != null) vieJoueur.quandVieChange.AddListener(AfficherVie);
    }

    // Update is called once per frame
    void Update()
    {
        // barre visible quelques secondes apres un degat, ou tout le temps si la vie est basse
        if (groupeVie != null)
        {
            float cible = (Time.time < finAffichageVie || ratioVie <= 0.3f) ? 1f : 0f;
            groupeVie.alpha = Mathf.MoveTowards(groupeVie.alpha, cible, Time.deltaTime * 3f);
        }

        // vignette : flash au degat + pulse quand la vie est basse
        if (vignette != null)
        {
            alphaVignette = Mathf.MoveTowards(alphaVignette, 0f, Time.deltaTime * 1.5f);
            float pulse = ratioVie <= 0.3f ? 0.6f + Mathf.Sin(Time.time * 5f) * 0.2f : 0f;
            Color couleur = vignette.color;
            couleur.a = Mathf.Max(alphaVignette, pulse);
            vignette.color = couleur;
        }
    }

    public void Jouer()
    {
        SceneManager.LoadScene(nomSceneJeu);
    }

    public void ToggleOptions()
    {
        if (panneauOptions == null) return;
        panneauOptions.SetActive(!panneauOptions.activeSelf);
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void AfficherVie(float ratio)
    {
        if (barreVie != null && vieJoueur != null) barreVie.SetHealth(vieJoueur.PV, vieJoueur.PVMax);

        // on a pris un degat
        if (ratio < ratioVie)
        {
            finAffichageVie = Time.time + dureeAffichageVie;
            alphaVignette = 0.8f;
        }
        ratioVie = ratio;
    }

}
