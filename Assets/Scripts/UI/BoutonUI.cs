using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

[RequireComponent(typeof(XRSimpleInteractable))]
public class BoutonUI : MonoBehaviour
{
    [Header("Hover")]
    [SerializeField] TMP_Text texte;
    Color couleurNormale;
    [SerializeField] Color couleurHover = Color.cyan;
    [SerializeField] ParticleSystem particulesHover;
    [SerializeField] AudioClip btnHover;
    AudioSource audioSource;

    [Header("Action")]
    public UnityEvent quandClique;

    XRSimpleInteractable interactable;
    void Start() => audioSource = GetComponent<AudioSource>();

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (texte != null) couleurNormale = texte.color;
        AfficherHover(false);
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(Survoler);
        interactable.hoverExited.AddListener(FinSurvol);
        interactable.selectEntered.AddListener(Cliquer);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(Survoler);
        interactable.hoverExited.RemoveListener(FinSurvol);
        interactable.selectEntered.RemoveListener(Cliquer);
    }

    void Survoler(HoverEnterEventArgs args)
    {
        Debug.Log($"{name} survolé par {args.interactorObject.transform.name}");
        audioSource.PlayOneShot(btnHover);
        AfficherHover(true);
    }

    // Garder le hover si l'autre main pointe encore
    void FinSurvol(HoverExitEventArgs args)
    {
        if (!interactable.isHovered) AfficherHover(false);
    }

    void Cliquer(SelectEnterEventArgs args) => quandClique.Invoke();

    void AfficherHover(bool actif)
    {
        if (texte != null) texte.color = actif ? couleurHover : couleurNormale;

        if (particulesHover == null) return;
        if (actif) particulesHover.Play();
        else particulesHover.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}