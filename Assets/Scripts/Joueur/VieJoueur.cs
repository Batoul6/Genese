using UnityEngine;
using UnityEngine.Events;

public class VieJoueur : MonoBehaviour
{

    [SerializeField, Min(1f)] float pvMax = 20f;
    [SerializeField, Range(0f, 2f)] float invincibilite = 0.5f;
    
    [Header("Événements")]
    public UnityEvent<float> quandVieChange; // ratio de 0 a 1
    public UnityEvent quandMort;

    float pv;
    float finInvincibilite;
    bool estMort;

    [SerializeField] AudioClip sonDegat;

    public float PV => pv;
    public float PVMax => pvMax;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RemplirVie();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PrendreDegats(float degats)
    {
        if (estMort || Time.time < finInvincibilite) return;
        finInvincibilite = Time.time + invincibilite;

        pv = Mathf.Max(0f, pv - degats);
        quandVieChange.Invoke(pv / pvMax);
        Debug.Log($"-{degats} PV | {pv}/{pvMax}");
        if (sonDegat != null) AudioSource.PlayClipAtPoint(sonDegat, Camera.main.transform.position, 0.5f);


        if (pv <= 0f)
        {
            estMort = true;
            quandMort.Invoke();
        }
    }

 // Respawn
    public void RemplirVie()
    {
        pv = pvMax;
        estMort = false;
        quandVieChange.Invoke(1f);
    }

    [ContextMenu("Test : prendre 3 dégâts")]
    void TestDegats()
    {
        PrendreDegats(3f);
    }

    public void AugmenterPVMax(float bonus)
    {
        pvMax += bonus;
        pv += bonus;
        quandVieChange.Invoke(pv / pvMax);
    }
}
