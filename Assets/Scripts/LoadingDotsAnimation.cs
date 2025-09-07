using System.Collections;
using UnityEngine;
using TMPro;

public class LoadingDotsAnimation : MonoBehaviour
{
    [Tooltip("Reference to the TextMeshPro component that will display the dots")]
    public TMP_Text dotsText;
    
    [Tooltip("The base text to display before the dots")]
    public string baseText = "Waiting for Decision Maker";
    
    [Tooltip("How fast the dots should animate (lower = faster)")]
    public float animationSpeed = 0.5f;
    
    [Tooltip("Maximum number of dots to show")]
    public int maxDots = 3;
    
    private bool isAnimating = false;
    private Coroutine animationCoroutine;
    
    private void OnEnable()
    {
        // Start the animation when this object is enabled
        StartAnimation();
    }
    
    private void OnDisable()
    {
        // Stop the animation when this object is disabled
        StopAnimation();
    }
    
    public void StartAnimation()
    {
        if (!isAnimating && dotsText != null)
        {
            isAnimating = true;
            animationCoroutine = StartCoroutine(AnimateDots());
        }
    }
    
    public void StopAnimation()
    {
        if (isAnimating && animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            isAnimating = false;
        }
    }
    
    private IEnumerator AnimateDots()
    {
        int dotCount = 0;
        
        while (isAnimating)
        {
            // Update the dots
            string dots = "";
            for (int i = 0; i < dotCount; i++)
            {
                dots += ".";
            }
            
            // Update the text
            dotsText.text = baseText + dots;
            
            // Increment the dot count or reset it
            dotCount = (dotCount + 1) % (maxDots + 1);
            
            // Wait before the next update
            yield return new WaitForSeconds(animationSpeed);
        }
    }
}
