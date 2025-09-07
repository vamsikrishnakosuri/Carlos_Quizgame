using UnityEngine;

/// <summary>
/// Forces the game view to maintain a specific aspect ratio regardless of screen size
/// </summary>
public class AspectRatioEnforcer : MonoBehaviour
{
    [Tooltip("Target aspect ratio width")]
    public float targetAspectWidth = 16f;
    
    [Tooltip("Target aspect ratio height")]
    public float targetAspectHeight = 9f;
    
    [Tooltip("Camera to adjust (if null, will use Camera.main)")]
    public Camera cameraToAdjust;
    
    private void Awake()
    {
        if (cameraToAdjust == null)
        {
            cameraToAdjust = Camera.main;
        }
        
        // Calculate the current aspect ratio
        float currentAspect = (float)Screen.width / Screen.height;
        
        // Calculate target aspect ratio
        float targetAspect = targetAspectWidth / targetAspectHeight;
        
        // If current aspect is wider than target (ultrawide monitors)
        if (currentAspect > targetAspect)
        {
            // Calculate letterboxing
            float inset = 1.0f - (targetAspect / currentAspect);
            cameraToAdjust.rect = new Rect(inset / 2, 0, 1.0f - inset, 1.0f);
        }
        // If current aspect is taller than target
        else if (currentAspect < targetAspect)
        {
            // Calculate pillarboxing
            float inset = 1.0f - (currentAspect / targetAspect);
            cameraToAdjust.rect = new Rect(0, inset / 2, 1.0f, 1.0f - inset);
        }
    }
}
