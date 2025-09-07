using UnityEngine;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// Handles animated transitions between panels in the UI
/// </summary>
public class PanelTransition : MonoBehaviour
{
    // Animation settings
    [Header("Animation Settings")]
    [Tooltip("How long the fade transition takes in seconds")]
    public float fadeTime = 0.3f;
    
    [Tooltip("The curve that controls the fade animation")]
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Tooltip("Optional overlay that fades in during transitions")]
    public Image transitionOverlay;
    
    private static PanelTransition _instance;
    
    private void Awake()
    {
        _instance = this;
        
        // Create an overlay if none exists
        if (transitionOverlay == null)
        {
            GameObject overlayObj = new GameObject("TransitionOverlay");
            overlayObj.transform.SetParent(transform, false);
            
            RectTransform rectTransform = overlayObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            
            transitionOverlay = overlayObj.AddComponent<Image>();
            transitionOverlay.color = new Color(0, 0, 0, 0); // Start fully transparent
            transitionOverlay.raycastTarget = false; // Don't block clicks
        }
        
        // Make sure the overlay is initially invisible
        if (transitionOverlay != null)
        {
            transitionOverlay.gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// Transition from one panel to another with a fade effect
    /// </summary>
    /// <param name="fromPanel">Panel to hide</param>
    /// <param name="toPanel">Panel to show</param>
    public static void TransitionPanels(GameObject fromPanel, GameObject toPanel)
    {
        if (_instance == null)
        {
            Debug.LogWarning("PanelTransition not found in scene. Creating a default instance.");
            GameObject transitionObj = new GameObject("PanelTransition");
            _instance = transitionObj.AddComponent<PanelTransition>();
        }
        
        _instance.StartCoroutine(_instance.AnimatePanelTransition(fromPanel, toPanel));
    }
    
    /// <summary>
    /// Coroutine to animate the transition between panels
    /// </summary>
    private IEnumerator AnimatePanelTransition(GameObject fromPanel, GameObject toPanel)
    {
        // Ensure the destination panel is inactive but properly set up
        if (toPanel != null)
        {
            toPanel.SetActive(false);
        }
        
        // Activate the overlay
        if (transitionOverlay != null)
        {
            transitionOverlay.gameObject.SetActive(true);
            transitionOverlay.color = new Color(0, 0, 0, 0);
        }
        
        // Fade in the overlay
        float elapsedTime = 0f;
        while (elapsedTime < fadeTime * 0.5f)
        {
            float alpha = fadeCurve.Evaluate(elapsedTime / (fadeTime * 0.5f));
            if (transitionOverlay != null)
            {
                transitionOverlay.color = new Color(0, 0, 0, alpha * 0.5f);
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Switch panels
        if (fromPanel != null)
        {
            fromPanel.SetActive(false);
        }
        
        if (toPanel != null)
        {
            toPanel.SetActive(true);
        }
        
        // Fade out the overlay
        elapsedTime = 0f;
        while (elapsedTime < fadeTime * 0.5f)
        {
            float alpha = 1 - fadeCurve.Evaluate(elapsedTime / (fadeTime * 0.5f));
            if (transitionOverlay != null)
            {
                transitionOverlay.color = new Color(0, 0, 0, alpha * 0.5f);
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Hide the overlay
        if (transitionOverlay != null)
        {
            transitionOverlay.gameObject.SetActive(false);
        }
    }
}
