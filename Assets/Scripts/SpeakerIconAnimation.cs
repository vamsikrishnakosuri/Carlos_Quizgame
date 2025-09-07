using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpeakerIconAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    public float pulseSpeed = 1.0f;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;
    public float rotateSpeed = 10f;
    public bool enableRotation = false;
    public bool enablePulsing = true;
    public bool enableColorPulsing = true;
    
    [Header("Color Settings")]
    public Color baseColor = Color.white;
    public Color pulseColor = Color.green;
    
    private Image iconImage;
    private RectTransform rectTransform;
    
    private void Awake()
    {
        iconImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
    }
    
    private void OnEnable()
    {
        // Start animations when object becomes active
        StartAnimations();
    }
    
    private void OnDisable()
    {
        // Stop animations when object becomes inactive
        StopAllCoroutines();
    }
    
    public void StartAnimations()
    {
        if (enablePulsing)
            StartCoroutine(PulseAnimation());
            
        if (enableColorPulsing && iconImage != null)
            StartCoroutine(ColorPulseAnimation());
            
        if (enableRotation)
            StartCoroutine(RotateAnimation());
    }
    
    private IEnumerator PulseAnimation()
    {
        if (rectTransform == null) yield break;
        
        while (gameObject.activeSelf)
        {
            // Pulse scale up
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * pulseSpeed;
                float scale = Mathf.Lerp(minScale, maxScale, t);
                rectTransform.localScale = new Vector3(scale, scale, 1);
                yield return null;
            }
            
            // Pulse scale down
            t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * pulseSpeed;
                float scale = Mathf.Lerp(maxScale, minScale, t);
                rectTransform.localScale = new Vector3(scale, scale, 1);
                yield return null;
            }
        }
    }
    
    private IEnumerator ColorPulseAnimation()
    {
        if (iconImage == null) yield break;
        
        while (gameObject.activeSelf)
        {
            // Pulse color to accent
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * pulseSpeed;
                iconImage.color = Color.Lerp(baseColor, pulseColor, t);
                yield return null;
            }
            
            // Pulse color back to base
            t = 0; 
            while (t < 1)
            {
                t += Time.deltaTime * pulseSpeed;
                iconImage.color = Color.Lerp(pulseColor, baseColor, t);
                yield return null;
            }
        }
    }
    
    private IEnumerator RotateAnimation()
    {
        if (rectTransform == null) yield break;
        
        while (gameObject.activeSelf)
        {
            rectTransform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
