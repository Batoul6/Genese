using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class Cinematique : MonoBehaviour
{
    [SerializeField] Camera cameraJoueur;
    [SerializeField, Range(1f, 6f)] float distance = 3f;

    static bool dejaVue;

    VideoPlayer video;
    Material materiel;
    InputAction actionPasser;
    UniversalAdditionalCameraData donneesCamera;
    int masque;
    CameraClearFlags fond;
    Color couleurFond;
    bool effets;
    bool enCours;

    void Awake()
    {
        if (cameraJoueur == null) cameraJoueur = Camera.main;

        // pas la revoir quand on recommence la partie
        if (dejaVue || cameraJoueur == null)
        {
            gameObject.SetActive(false);
            return;
        }
        dejaVue = true;
        enCours = true;

        video = GetComponent<VideoPlayer>();
        video.loopPointReached += _ => Terminer();
        video.errorReceived += (_, message) =>
        {
            Debug.LogError($"Cinematique : {message}");
            Terminer();
        };

        materiel = GetComponent<Renderer>().material;
        materiel.SetColor("_BaseColor", Color.black);

        // le jeu attend, on voit juste l'ecran
        Time.timeScale = 0f;
        AudioListener.pause = true;
        donneesCamera = cameraJoueur.GetUniversalAdditionalCameraData();
        masque = cameraJoueur.cullingMask;
        fond = cameraJoueur.clearFlags;
        couleurFond = cameraJoueur.backgroundColor;
        effets = donneesCamera.renderPostProcessing;
        cameraJoueur.cullingMask = 1 << gameObject.layer;
        cameraJoueur.clearFlags = CameraClearFlags.SolidColor;
        cameraJoueur.backgroundColor = Color.black;
        donneesCamera.renderPostProcessing = false;

        // bouton A ou X pour passer, espace dans l'editeur
        actionPasser = new InputAction("Passer", InputActionType.Button, "<XRController>/{PrimaryButton}");
        actionPasser.AddBinding("<Keyboard>/space");
        actionPasser.performed += _ => Terminer();
        actionPasser.Enable();
    }

    IEnumerator Start()
    {
        video.Prepare();
        yield return new WaitForSecondsRealtime(0.5f);

        // si la video charge pas, on part le jeu quand meme
        float limite = Time.realtimeSinceStartup + 8f;
        while (!video.isPrepared && Time.realtimeSinceStartup < limite) yield return null;
        if (!video.isPrepared)
        {
            Terminer();
            yield break;
        }

        PlacerEcran();
        video.Play();
        while (video.frame < 1) yield return null;
        materiel.SetColor("_BaseColor", Color.white);
    }

    // ecran devant le joueur, ensuite il bouge plus
    void PlacerEcran()
    {
        Transform tete = cameraJoueur.transform;
        Vector3 devant = tete.forward;
        devant.y = 0f;
        if (devant.sqrMagnitude < 0.001f) devant = Vector3.forward;
        devant.Normalize();

        transform.position = tete.position + devant * distance;
        transform.rotation = Quaternion.LookRotation(devant);
    }

    // remettre le jeu comme avant
    void Terminer()
    {
        if (!enCours) return;
        enCours = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (cameraJoueur != null)
        {
            cameraJoueur.cullingMask = masque;
            cameraJoueur.clearFlags = fond;
            cameraJoueur.backgroundColor = couleurFond;
            donneesCamera.renderPostProcessing = effets;
        }
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        Terminer();
        actionPasser?.Dispose();
        if (materiel != null) Destroy(materiel);
    }
}
