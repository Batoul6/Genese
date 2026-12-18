using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
/// <summary>
/// Joueur attaque poisson
/// </summary>
public class AttaqueJoueur : MonoBehaviour
{

    [Header("Références")]
    [SerializeField] ProgressionJoueur progression;
    [SerializeField] Transform boucheJoueur;
    [SerializeField] InputActionReference triggerGauche;
    [SerializeField] InputActionReference triggerDroit;

    [Header("Bouchée")]
    [SerializeField, Range(0.1f, 2f)] float porteeBouchee = 0.4f;
    [SerializeField, Range(0.1f, 3f)] float delaiEntreBouchees = 0.5f;
    [SerializeField] LayerMask layerPoissons;
    [SerializeField, Range(1f, 20f)] float degatsBouchee = 5f;

    [Header("Feedback")]
    [SerializeField] AudioClip sonBouchee;
    [SerializeField, Range(0f, 1f)] float volumeBouchee = 0.4f;
    [SerializeField, Range(0f, 1f)] float forceVibration = 0.2f;
    [SerializeField, Range(0.01f, 0.5f)] float dureeVibration = 0.08f;
    [SerializeField] HapticImpulsePlayer vibrationGauche;
    [SerializeField] HapticImpulsePlayer vibrationDroite;

    float timerBouchee = 0f;
    bool poissonAPortee = false;

    public float MultiplicateurDegats { get; set; } = 1f;
    float Portee => porteeBouchee * boucheJoueur.lossyScale.x;


    // détecter les triggers de la manette
    void OnEnable()
    {
        if (triggerGauche != null) triggerGauche.action.performed += QuandTrigger;
        if (triggerDroit != null) triggerDroit.action.performed += QuandTrigger;
    }

    // désactiver les triggers
    void OnDisable()
    {
        if (triggerGauche != null) triggerGauche.action.performed -= QuandTrigger;
        if (triggerDroit != null) triggerDroit.action.performed -= QuandTrigger;
    }

    // Appeler mordre quand le trigger est pesé
    void QuandTrigger(InputAction.CallbackContext contexte) // Recevoir l'événement 
    {
        Mordre();
    }

    void Mordre()
    {
        if (Time.time < timerBouchee) return;
        // utiliser le delai défini dans le scriptable object
        timerBouchee = Time.time + delaiEntreBouchees;
        Debug.Log("Croc");

        // trouver le poisson le plus proche de la bouche
        Collider[] touches = Physics.OverlapSphere(boucheJoueur.position, Portee, layerPoissons, QueryTriggerInteraction.Collide);
        FlockUnit cible = null;
        float plusProche = float.MaxValue;
        foreach (Collider touche in touches)
        {
            FlockUnit poisson = touche.GetComponentInParent<FlockUnit>();
            if (poisson == null) continue;
            float distance = (poisson.transform.position - boucheJoueur.position).sqrMagnitude;
            if (distance < plusProche)
            {
                plusProche = distance;
                cible = poisson;
            }
        }
        if (cible == null) return;

        if (sonBouchee != null) AudioSource.PlayClipAtPoint(sonBouchee, boucheJoueur.position, volumeBouchee);
        Vibrer(forceVibration * 2f);

        // plus on evolue, plus on mord fort
        float degats = degatsBouchee * MultiplicateurDegats * (progression != null ? progression.Stade : 1);
        if (!cible.PrendreDegats(degats)) return;

        if (progression != null) progression.MangerPoisson(cible.fiche);
        cible.SeFaireManger();
    }

    void OnDrawGizmosSelected()
    {
        if (boucheJoueur == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(boucheJoueur.position, porteeBouchee);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        // Quand on a un poisson à portée, activer le feedback vibration
        bool aPortee = Physics.CheckSphere(boucheJoueur.position, Portee, layerPoissons, QueryTriggerInteraction.Collide);
        if (aPortee && !poissonAPortee) Vibrer(forceVibration);
        poissonAPortee = aPortee;
    }


    void Vibrer(float force)
    {
        if (vibrationGauche != null) vibrationGauche.SendHapticImpulse(force, dureeVibration);
        if (vibrationDroite != null) vibrationDroite.SendHapticImpulse(force, dureeVibration);
    }
}