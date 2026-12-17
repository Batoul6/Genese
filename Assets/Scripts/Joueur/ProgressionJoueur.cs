using UnityEngine;
using UnityEngine.Events;
using TMPro;

// Suivi dynamique de la progression du joueur
public class ProgressionJoueur : MonoBehaviour
{
    [SerializeField] ReglagesProgression reglages;

    [Header("État actuel")]
    [SerializeField, Range(1, 5)] int stade = 1;
    [SerializeField] int xpTotale;
    [SerializeField] int xpForce;
    [SerializeField] int xpVitalite;
    [SerializeField] int xpVitesse;

    [Header("Événements")]
    public UnityEvent<int> quandXPChange;
    public UnityEvent<int> quandEvolution;

    /*[Header("Test")]
    [SerializeField] ObjetPoisson poissonTest;*/

    [Header("Affichage UI")]
    [SerializeField] GameObject panneauProgression;
    [SerializeField] TMP_Text texteXpTotale;
    [SerializeField] TMP_Text texteXpForce;
    [SerializeField] TMP_Text texteXpVitalite;
    [SerializeField] TMP_Text texteXpVitesse;
    [SerializeField] TMP_Text texteStade;


    public int Stade => stade;
    public int XPTotale => xpTotale;
    public int XPForce => xpForce;
    public int XPVitalite => xpVitalite;
    public int XPVitesse => xpVitesse;

    // xp gagnee dans le stade actuel, et xp a gagner pour le prochain
    public int XPDansStade => xpTotale - SeuilPrecedent();
    public int XPPourStade
    {
        get
        {
            if (reglages == null) return 0;
            int prochain = reglages.SeuilPourStadeSuivant(stade);
            return prochain < 0 ? 0 : prochain - SeuilPrecedent();
        }
    }

    int SeuilPrecedent()
    {
        if (reglages == null || stade <= 1) return 0;
        return Mathf.Max(0, reglages.SeuilPourStadeSuivant(stade - 1));
    }


    // Manger = mettre a jour l'XP
    public void MangerPoisson(ObjetPoisson fiche)
    {
        if (fiche == null || reglages == null) return;

        float multiplicateur = reglages.Multiplicateur(fiche.stade, stade);
        int gain = Mathf.Max(1, Mathf.RoundToInt(fiche.xpDonnee * multiplicateur));

        xpTotale += gain;
        AjouterXPBranche(reglages.BrancheDe(fiche.regime), gain);
        quandXPChange.Invoke(xpTotale);

        VerifierEvolution();
        // Test dans la console pour chaque calcul d'XP
        Debug.Log($"+{gain} XP ({fiche.nomAffiche}) | Totale : {xpTotale} | Force : {xpForce} | Vitalité : {xpVitalite} | Vitesse : {xpVitesse} | Stade : {stade}");
    }
    // Vréfier si on a assez d'XP pour évoluer
    void VerifierEvolution()
    {
        int seuil = reglages.SeuilPourStadeSuivant(stade);
        while (seuil >= 0 && xpTotale >= seuil)
        {
            stade++;
            quandEvolution.Invoke(stade);
            seuil = reglages.SeuilPourStadeSuivant(stade);
        }
    }

    // Ajouter l'XP selon la branche du poisson qui donne l'XP
    void AjouterXPBranche(Branche branche, int quantite)
    {
        switch (branche)
        {
            case Branche.Force: xpForce += quantite; break;
            case Branche.Vitalite: xpVitalite += quantite; break;
            case Branche.Vitesse: xpVitesse += quantite; break;
        }
    }


}