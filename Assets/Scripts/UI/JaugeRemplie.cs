using UnityEngine;
using UnityEngine.UI;
using Indigolay.StylizedFPSUI.Lite;

// jauge remplie avec fillAmount, pour les jauges scalees en world space
[RequireComponent(typeof(UIProgressBar))]
public class JaugeRemplie : MonoBehaviour
{
    UIProgressBar barre;
    Image imageRemplie;

    void Awake()
    {
        barre = GetComponent<UIProgressBar>();
        imageRemplie = barre.FillImage as Image;

        // on enleve le masque de l'asset et on passe en mode Filled
        foreach (RectMask2D masque in GetComponentsInChildren<RectMask2D>())
            masque.enabled = false;

        if (imageRemplie != null)
        {
            imageRemplie.type = Image.Type.Filled;
            imageRemplie.fillMethod = Image.FillMethod.Horizontal;
            imageRemplie.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }

    void LateUpdate()
    {
        if (imageRemplie != null) imageRemplie.fillAmount = barre.Percent;
    }
}