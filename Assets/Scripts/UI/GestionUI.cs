using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Indigolay.StylizedFPSUI.Lite;
using UnityEngine.InputSystem;
using UnityEngine.Video;
using System.Collections;

public class GestionUI : MonoBehaviour
{

    [Header("Références")]
    [SerializeField] ProgressionJoueur progressionJoueur;

    [Header("UI MenuPrincipal")]
    [SerializeField] GameObject panneauMenuPrincipal;

    [Header("UI Options")]
    [SerializeField] GameObject panneauOptions;

    [Header("UI Pause")]
    [SerializeField] GameObject panneauPause;
    [SerializeField] Transform cameraJoueur;
    [SerializeField, Range(0.5f, 4f)] float distancePanneau = 2f;

    InputAction actionPause;
    bool enPause;

    [Header("UI Progression")]
    [SerializeField] GameObject panneauProgression;
    [SerializeField] TMP_Text texteXpTotale;
    [SerializeField] TMP_Text texteXpForce;
    [SerializeField] TMP_Text texteXpVitalite;
    [SerializeField] TMP_Text texteXpVitesse;
    [SerializeField] TMP_Text texteStade;

    [Header("UI Arbre")]
    [SerializeField] HUDHealth jaugeXP;
    [SerializeField] Image[] iconesForce;
    [SerializeField] Image[] iconesVitalite;
    [SerializeField] Image[] iconesVitesse;
    [SerializeField] int[] seuilsCompetences = { 5, 15, 30 };
    [SerializeField] Color couleurBloquee = new Color(1f, 1f, 1f, 0.25f);
    [SerializeField] HUDHealth jaugeForce;
    [SerializeField] HUDHealth jaugeVitalite;
    [SerializeField] HUDHealth jaugeVitesse;
    [SerializeField] Color couleurBuff = new Color(0.2f, 1f, 0.9f);
    public int[] SeuilsCompetences => seuilsCompetences;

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

    [Header("Cinématique introduction")]
    [SerializeField] VideoPlayer videoIntroduction;
    [SerializeField] GameObject fenetreVideo;
    [SerializeField] VideoClip clipIntroduction;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ecouter la vie du joueur
        if (vieJoueur != null)
        {
            vieJoueur.quandVieChange.AddListener(AfficherVie);
            if (barreVie != null)
            {
                barreVie.SetHealth(vieJoueur.PVMax, vieJoueur.PVMax);
                barreVie.SnapHealthDisplay();
            }
        }

        // jauges a zero au depart, puis mises a jour quand on gagne de l'XP
        if (progressionJoueur != null)
        {
            AfficherProgression(true);
            progressionJoueur.quandXPChange.AddListener(_ => AfficherProgression());
        }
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
    if (videoIntroduction == null || clipIntroduction == null)
    {
        SceneManager.LoadScene(nomSceneJeu);
        return;
    }

    panneauMenuPrincipal.SetActive(false);
    fenetreVideo.SetActive(true);

    videoIntroduction.clip = clipIntroduction;
    videoIntroduction.isLooping = false;
    videoIntroduction.loopPointReached += FinIntroduction;

    StartCoroutine(PreparerIntroduction());
    }

    IEnumerator PreparerIntroduction()
    {
        videoIntroduction.Prepare();

        while (!videoIntroduction.isPrepared)
            yield return null;

        videoIntroduction.Play();
    }

    void FinIntroduction(VideoPlayer player)
    {
        videoIntroduction.loopPointReached -= FinIntroduction;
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

    // bouton menu de la manette gauche, P dans l'editeur
    void OnEnable()
    {
        actionPause = new InputAction("Pause", binding: "<XRController>{LeftHand}/{MenuButton}");
        actionPause.AddBinding("<Keyboard>/p");
        actionPause.performed += _ => BasculerPause();
        actionPause.Enable();
    }

    void OnDisable()
    {
        actionPause.Disable();
        actionPause.Dispose();
    }

    public void BasculerPause()
    {
        if (panneauPause == null) return;
        enPause = !enPause;
        panneauPause.SetActive(enPause);
        Time.timeScale = enPause ? 0f : 1f;

        if (enPause)
        {
            PlacerPanneau();
            AfficherProgression();
        }
    }

    public void Recommencer()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // le panneau apparait devant le joueur, a l'horizontale
    void PlacerPanneau()
    {
        if (cameraJoueur == null) return;
        Vector3 devant = cameraJoueur.forward;
        devant.y = 0f;
        if (devant.sqrMagnitude < 0.001f) devant = Vector3.forward;
        devant.Normalize();

        panneauPause.transform.position = cameraJoueur.position + devant * distancePanneau;
        panneauPause.transform.rotation = Quaternion.LookRotation(devant);
    }

    void AfficherProgression(bool instantane = false)
    {
        if (progressionJoueur == null) return;
        if (texteStade != null) texteStade.text = $"Stade {progressionJoueur.Stade}";

        if (jaugeXP != null)
        {
            int besoin = progressionJoueur.XPPourStade;
            if (besoin > 0) jaugeXP.SetHealth(progressionJoueur.XPDansStade, besoin);
            else jaugeXP.SetHealth(1f, 1f);   // stade max
            if (instantane) jaugeXP.SnapHealthDisplay();
        }

        AfficherBranche(iconesForce, progressionJoueur.XPForce);
        AfficherBranche(iconesVitalite, progressionJoueur.XPVitalite);
        AfficherBranche(iconesVitesse, progressionJoueur.XPVitesse);

        AfficherJaugeBranche(jaugeForce, progressionJoueur.XPForce, instantane);
        AfficherJaugeBranche(jaugeVitalite, progressionJoueur.XPVitalite, instantane);
        AfficherJaugeBranche(jaugeVitesse, progressionJoueur.XPVitesse, instantane);
    }

    // une competence est debloquee quand sa branche a assez d'XP
    void AfficherBranche(Image[] icones, int xp)
    {
        for (int i = 0; i < icones.Length; i++)
        {
            if (icones[i] == null) continue;
            int seuil = seuilsCompetences[Mathf.Min(i, seuilsCompetences.Length - 1)];
            icones[i].color = xp >= seuil ? Color.white : couleurBloquee;
        }
    }

    // jauge vers la prochaine competence de la branche
    // jauge de toute la branche, de 0 au dernier seuil
    void AfficherJaugeBranche(HUDHealth jauge, int xp, bool instantane)
    {
        if (jauge == null) return;

        int max = seuilsCompetences[seuilsCompetences.Length - 1];
        jauge.SetHealth(Mathf.Min(xp, max), max);
        if (instantane) jauge.SnapHealthDisplay();
    }

    // contour sur l'icone d'une competence obtenue
    public void MarquerCompetence(Branche branche, int niveau)
    {
        Image[] icones = branche == Branche.Force ? iconesForce
                       : branche == Branche.Vitalite ? iconesVitalite
                       : iconesVitesse;
        if (niveau >= icones.Length || icones[niveau] == null) return;

        Outline contour = icones[niveau].GetComponent<Outline>();
        if (contour == null) contour = icones[niveau].gameObject.AddComponent<Outline>();
        contour.effectColor = couleurBuff;
        contour.effectDistance = new Vector2(6f, -6f);
    }
}