using UnityEngine;
using UnityEngine.Android;

public class HandleOrientation : MonoBehaviour
{
    [SerializeField] private Canvas PortraitCanvas;
    [SerializeField] private Canvas LandscapeCanvas;

    private void Awake()
    {
        AndroidApplication.onConfigurationChanged += HandleCanvas;
        HandleCanvas(AndroidApplication.currentConfiguration);
    }

    private void HandleCanvas(AndroidConfiguration config)
    {
        if (config.orientation == AndroidOrientation.Portrait)
        {
            PortraitCanvas.gameObject.SetActive(true);
            LandscapeCanvas.gameObject.SetActive(false);
        }
        else
        {
            PortraitCanvas.gameObject.SetActive(false);
            LandscapeCanvas.gameObject.SetActive(true);
        }
    }
}