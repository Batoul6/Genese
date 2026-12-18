using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

// buffs automatiques quand une branche atteint un seuil
public class CompetencesJoueur : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] ProgressionJoueur progression;
    [SerializeField] GestionUI gestionUI;
    [SerializeField] AttaqueJoueur attaque;
    [SerializeField] VieJoueur vie;
    [SerializeField] ContinuousMoveProvider deplacement;

    [Header("Buffs par niveau (1 a 3)")]
    [SerializeField] float[] bonusForce = { 1.25f, 1.5f, 2f };      // multiplicateur de degats
    [SerializeField] float[] bonusVitalite = { 5f, 5f, 10f };       // PV max ajoutes
    [SerializeField] float[] bonusVitesse = { 1.15f, 1.3f, 1.5f };  // multiplicateur de vitesse

    [Header("Feedback")]
    [SerializeField] AudioClip sonBuff;
    [SerializeField, Range(0f, 1f)] float volumeBuff = 0.6f;

    int niveauForce, niveauVitalite, niveauVitesse;
    float vitesseDeBase;

    void Start()
    {
        if (deplacement != null) vitesseDeBase = deplacement.moveSpeed;
        if (progression != null) progression.quandXPChange.AddListener(_ => VerifierBuffs());
    }

    // un buff par seuil atteint, une seule fois chacun
    void VerifierBuffs()
    {
        int[] seuils = gestionUI.SeuilsCompetences;

        while (niveauForce < seuils.Length && progression.XPForce >= seuils[niveauForce])
        {
            if (attaque != null) attaque.MultiplicateurDegats = Bonus(bonusForce, niveauForce);
            Accorder(Branche.Force, niveauForce++);
        }
        while (niveauVitalite < seuils.Length && progression.XPVitalite >= seuils[niveauVitalite])
        {
            if (vie != null) vie.AugmenterPVMax(Bonus(bonusVitalite, niveauVitalite));
            Accorder(Branche.Vitalite, niveauVitalite++);
        }
        while (niveauVitesse < seuils.Length && progression.XPVitesse >= seuils[niveauVitesse])
        {
            if (deplacement != null) deplacement.moveSpeed = vitesseDeBase * Bonus(bonusVitesse, niveauVitesse);
            Accorder(Branche.Vitesse, niveauVitesse++);
        }
    }

    float Bonus(float[] table, int niveau) => table[Mathf.Min(niveau, table.Length - 1)];

    void Accorder(Branche branche, int niveau)
    {
        if (sonBuff != null) AudioSource.PlayClipAtPoint(sonBuff, Camera.main.transform.position, volumeBuff);
        if (gestionUI != null) gestionUI.MarquerCompetence(branche, niveau);
        Debug.Log($"Buff {branche} niveau {niveau + 1}");
    }
}