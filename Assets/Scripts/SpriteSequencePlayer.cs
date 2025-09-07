using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpriteSequencePlayer : MonoBehaviour
{
    [Header("Animation Settings")]
    public Sprite[] frames;
    public float framesPerSecond = 12f;
    public bool loop = true;
    public bool playOnEnable = true;
    
    private Image targetImage;
    private Coroutine animationCoroutine;
    
    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }
    
    private void OnEnable()
    {
        if (playOnEnable)
        {
            Play();
        }
    }
    
    private void OnDisable()
    {
        Stop();
    }
    
    public void Play()
    {
        if (frames == null || frames.Length == 0 || targetImage == null)
        {
            Debug.LogWarning("Cannot play sprite sequence: missing frames or target image");
            return;
        }
        
        // Stop any existing animation
        Stop();
        
        // Start new animation
        animationCoroutine = StartCoroutine(PlayAnimation());
    }
    
    public void Stop()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }
    
    public void Pause()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }
    
    public void Resume()
    {
        if (animationCoroutine == null)
        {
            animationCoroutine = StartCoroutine(PlayAnimation());
        }
    }
    
    private IEnumerator PlayAnimation()
    {
        int frameIndex = 0;
        float frameDelay = 1f / framesPerSecond;
        
        while (true)
        {
            // Set the current frame
            targetImage.sprite = frames[frameIndex];
            
            // Wait for the frame duration
            yield return new WaitForSeconds(frameDelay);
            
            // Move to next frame
            frameIndex++;
            
            // Handle loop or end of sequence
            if (frameIndex >= frames.Length)
            {
                if (loop)
                {
                    frameIndex = 0;  // Loop back to first frame
                }
                else
                {
                    break;  // End the animation
                }
            }
        }
        
        animationCoroutine = null;
    }
}
