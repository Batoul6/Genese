using UnityEngine;

public class FlockUnit : MonoBehaviour
{
    [SerializeField] private float _FOVAngle;
    public float FOVAngle { get { return _FOVAngle; } }

    [SerializeField] private float _smoothDamp;
    public float smoothDamp { get { return _smoothDamp; } }

    [SerializeField] private bool colliderTrigger = true;

    [SerializeField, Range(0.1f, 2f)] private float porteeAttaque = 0.5f;

    public ObjetPoisson fiche { get; private set; }

    private Vector3 _currentVelocity;
    public Vector3 currentVelocity { get { return _currentVelocity; } set { _currentVelocity = value; } }

    private Flock assignedFlock;

    private VieJoueur vieJoueur;
    private Transform positionJoueur;
    private float prochaineAttaque;

    public float speed;
    private float pv;
    public float PV => pv;

    public Transform myTransform { get; set; }

    private void Awake()
    {
        myTransform = transform;
    }

    // seulement les agressifs attaquent
    private void Update()
    {
        if (vieJoueur == null || fiche == null || fiche.temperament != Temperament.Agressif) return;
        if (Time.time < prochaineAttaque) return;
        if ((positionJoueur.position - myTransform.position).sqrMagnitude > porteeAttaque * porteeAttaque) return;

        vieJoueur.PrendreDegats(fiche.degats);
        prochaineAttaque = Time.time + Random.Range(fiche.delaiAttaque.x, fiche.delaiAttaque.y);
    }

    public void AssignFlock(Flock flock)
    {
        assignedFlock = flock;
    }

    public void AssignerCible(VieJoueur vie, Transform joueur)
    {
        vieJoueur = vie;
        positionJoueur = joueur;
    }

    // placeholder : le poisson disparait
    public void SeFaireManger()
    {
        if (assignedFlock != null) assignedFlock.RetirerPoisson(this);
        else Destroy(gameObject);
    }

    // retourne true si le poisson n'a plus de vie
    public bool PrendreDegats(float degats)
    {
        pv = Mathf.Max(0f, pv - degats);
        return pv <= 0f;
    }

    public void InitializeSpeed(float speed)
    {
        this.speed = speed;
    }

    public void AssignerFiche(ObjetPoisson nouvelleFiche)
    {
        fiche = nouvelleFiche;
        pv = fiche != null ? fiche.pvMax : 0f;
    }

    // Collider qui suit la forme du modèle
    public void AjusterCollider()
    {

        // mettre les colliders du modele sur le layer du poisson
        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.gameObject.layer = gameObject.layer;

        if (GetComponentInChildren<Collider>() == null)
        {
            Bounds limites = new Bounds();
            bool premier = true;


            foreach (MeshFilter filtre in GetComponentsInChildren<MeshFilter>())
                if (filtre.sharedMesh != null)
                    AjouterLimites(filtre.sharedMesh.bounds, filtre.transform, ref limites, ref premier);

            foreach (SkinnedMeshRenderer peau in GetComponentsInChildren<SkinnedMeshRenderer>())
                if (peau.sharedMesh != null)
                    AjouterLimites(peau.sharedMesh.bounds, peau.transform, ref limites, ref premier);

            if (premier) return;

            CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
            Vector3 taille = limites.size;
            int axe = 0;
            if (taille.y > taille[axe]) axe = 1;
            if (taille.z > taille[axe]) axe = 2;

            capsule.center = limites.center;
            capsule.direction = axe;
            capsule.height = taille[axe];
            capsule.radius = Mathf.Max(taille[(axe + 1) % 3], taille[(axe + 2) % 3]) / 2f;
            capsule.isTrigger = colliderTrigger;
        }

        Rigidbody corps = GetComponent<Rigidbody>();
        if (corps == null) corps = gameObject.AddComponent<Rigidbody>();
        corps.isKinematic = true;
        corps.useGravity = false;
    }

    private void AjouterLimites(Bounds limitesMesh, Transform source, ref Bounds limites, ref bool premier)
    {
        Vector3 min = limitesMesh.min;
        Vector3 max = limitesMesh.max;
        for (int i = 0; i < 8; i++)
        {
            Vector3 coin = new Vector3(
                (i & 1) == 0 ? min.x : max.x,
                (i & 2) == 0 ? min.y : max.y,
                (i & 4) == 0 ? min.z : max.z);
            Vector3 coinLocal = transform.InverseTransformPoint(source.TransformPoint(coin));
            if (premier)
            {
                limites = new Bounds(coinLocal, Vector3.zero);
                premier = false;
            }
            else
            {
                limites.Encapsulate(coinLocal);
            }
        }
    }


}