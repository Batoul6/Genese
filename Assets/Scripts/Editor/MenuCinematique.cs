using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Video;

public static class MenuCinematique
{
    const string cheminVideo = "Assets/UI/cinematique1.mp4";
    const string cheminMateriel = "Assets/UI/MatCinematique.mat";

    // ajoute l'ecran de la cinematique dans la scene ouverte
    [MenuItem("Genese/Ajouter la cinematique", false, 20)]
    static void Ajouter()
    {
        Cinematique existante = Object.FindAnyObjectByType<Cinematique>(FindObjectsInactive.Include);
        if (existante != null)
        {
            Selection.activeObject = existante.gameObject;
            Debug.Log("La cinematique est deja dans la scene");
            return;
        }

        VideoClip clip = AssetDatabase.LoadAssetAtPath<VideoClip>(cheminVideo);
        if (clip == null)
        {
            Debug.LogError($"Video introuvable : {cheminVideo}");
            return;
        }

        Material materiel = AssetDatabase.LoadAssetAtPath<Material>(cheminMateriel);
        if (materiel == null)
        {
            materiel = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(materiel, cheminMateriel);
            AssetDatabase.SaveAssets();
        }

        GameObject ecran = GameObject.CreatePrimitive(PrimitiveType.Quad);
        ecran.name = "Cinematique";
        ecran.layer = 31;
        ecran.transform.localScale = new Vector3(3.2f, 1.8f, 1f);
        Object.DestroyImmediate(ecran.GetComponent<Collider>());

        MeshRenderer rendu = ecran.GetComponent<MeshRenderer>();
        rendu.sharedMaterial = materiel;

        VideoPlayer video = ecran.AddComponent<VideoPlayer>();
        video.source = VideoSource.VideoClip;
        video.clip = clip;
        video.playOnAwake = false;
        video.isLooping = false;
        video.renderMode = VideoRenderMode.MaterialOverride;
        video.targetMaterialRenderer = rendu;
        video.targetMaterialProperty = "_BaseMap";
        video.audioOutputMode = VideoAudioOutputMode.Direct;
        video.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

        ecran.AddComponent<Cinematique>();

        Undo.RegisterCreatedObjectUndo(ecran, "Ajouter la cinematique");
        EditorSceneManager.MarkSceneDirty(ecran.scene);
        Selection.activeObject = ecran;
    }
}
