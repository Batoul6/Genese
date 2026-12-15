using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;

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

    [Header("Scènes")]
    [SerializeField] string nomSceneJeu = "SceneJeu";



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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

}
