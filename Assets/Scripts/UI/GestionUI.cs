using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class GestionUI : MonoBehaviour
{

    [Header("Références")]
    [SerializeField] ProgressionJoueur progressionJoueur;

    [Header("UI Progression")]
    [SerializeField] GameObject panneauProgression;
    [SerializeField] TMP_Text texteXpTotale;
    [SerializeField] TMP_Text texteXpForce;
    [SerializeField] TMP_Text texteXpVitalite;
    [SerializeField] TMP_Text texteXpVitesse;
    [SerializeField] TMP_Text texteStade;

    [Header("UI MenuPrincipal")]
    [SerializeField] GameObject panneauMenuPrincipal;
    [SerializeField] GameObject boutonJouer;
    [SerializeField] GameObject boutonQuitter; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
