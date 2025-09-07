using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

/// <summary>
/// Adds visual cues and animations to buttons when hovered or clicked
/// </summary>
public class ButtonVisualCue : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Animation Settings")]
    [Tooltip("How much the button should scale when hovered")]
    [SerializeField] private float hoverScaleAmount = 1.1f;
    
    [Tooltip("How much the button should scale when pressed")]
    [SerializeField] private float pressedScaleAmount = 0.95f;
    
    [Tooltip("Speed of the transition animations")]
    [SerializeField] private float animationSpeed = 10f;
    
    [Tooltip("Enable pulsing glow effect")]
    [SerializeField] private bool enablePulse = true;
    
    [Header("Color Settings")]
    [Tooltip("Default button color")]
    [SerializeField] private Color normalColor = Color.white;
    
    [Tooltip("Color when hovered")]
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 1f, 1f);
    
    [Tooltip("Color when pressed")]
    [SerializeField] private Color pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    
    // Internal variables
    private Vector3 originalScale;
    private Vector3 targetScale;
    private Image buttonImage;
    private TextMeshProUGUI buttonText;
    private Color originalTextColor;
    private Color targetTextColor;
    private bool isHovering = false;
    
    // For pulse animation
    private Coroutine pulseCoroutine;
    
    void Start()
    {
        // Store the original scale of the button
        originalScale = transform.localScale;
        targetScale = originalScale;
        
        // Get the button image and text components
        buttonImage = GetComponent<Image>();
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        
        if (buttonText != null)
        {
            originalTextColor = buttonText.color;
            targetTextColor = originalTextColor;
        }
        
        // Start pulsing animation if enabled
        if (enablePulse && buttonImage != null)
        {
            pulseCoroutine = StartCoroutine(PulseAnimation());
        }
    }
    
    void Update()
    {
        // Smooth scale animation
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * animationSpeed);
        
        // Smooth color transition for text
        if (buttonText != null)
        {
            buttonText.color = Color.Lerp(buttonText.color, targetTextColor, Time.deltaTime * animationSpeed);
        }
    }
    
    // Called when the pointer enters the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        targetScale = originalScale * hoverScaleAmount;
        
        if (buttonImage != null)
        {
            buttonImage.color = hoverColor;
        }
        
        if (buttonText != null)
        {
            targetTextColor = Color.Lerp(originalTextColor, Color.white, 0.5f);
        }
        
        // Stop pulsing while hovering
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }
    }
    
    // Called when the pointer exits the button
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        targetScale = originalScale;
        
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }
        
        if (buttonText != null)
        {
            targetTextColor = originalTextColor;
        }
        
        // Resume pulsing if enabled
        if (enablePulse && pulseCoroutine == null && buttonImage != null)
        {
            pulseCoroutine = StartCoroutine(PulseAnimation());
        }
    }
    
    // Called when the button is pressed down
    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = originalScale * pressedScaleAmount;
        
        if (buttonImage != null)
        {
            buttonImage.color = pressedColor;
        }
    }
    
    // Called when the button is released
    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHovering)
        {
            targetScale = originalScale * hoverScaleAmount;
            
            if (buttonImage != null)
            {
                buttonImage.color = hoverColor;
            }
        }
        else
        {
            targetScale = originalScale;
            
            if (buttonImage != null)
            {
                buttonImage.color = normalColor;
            }
        }
    }
    
    // Coroutine for pulsing animation
    private IEnumerator PulseAnimation()
    {
        float time = 0;
        
        while (true)
        {
            // Calculate pulse intensity (0 to 1)
            float pulse = (Mathf.Sin(time * 3) + 1) * 0.15f;
            
            // Apply pulse to scale
            transform.localScale = originalScale * (1 + pulse);
            
            // Apply subtle glow
            if (buttonImage != null)
            {
                Color pulseColor = normalColor;
                pulseColor.r = Mathf.Clamp01(normalColor.r + pulse);
                pulseColor.g = Mathf.Clamp01(normalColor.g + pulse);
                pulseColor.b = Mathf.Clamp01(normalColor.b + pulse);
                
                buttonImage.color = pulseColor;
            }
            
            // Increment time and wait for next frame
            time += Time.deltaTime;
            yield return null;
        }
    }
    
    // Clean up when destroyed
    void OnDestroy()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
        }
    }
}
