using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Manages button click sounds throughout the application
/// </summary>
public class ButtonSoundManager : MonoBehaviour
{
    [Header("Sound Settings")]
    [Tooltip("Sound clip to play when buttons are clicked")]
    public AudioClip buttonClickSound;
    
    [Tooltip("Volume level for button click sounds (0-1)")]
    [Range(0, 1)]
    public float volume = 0.5f;
    
    [Header("Buttons")]
    [Tooltip("List of buttons that should play sounds when clicked")]
    public List<Button> buttonsWithSound = new List<Button>();
    
    // Default sound if none is specified
    private AudioSource audioSource;
    
    private static ButtonSoundManager _instance;
    
    void Awake()
    {
        _instance = this;
        
        // Create an audio source component if one doesn't exist
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }
    
    void Start()
    {
        // Add click sound to all specified buttons
        foreach (Button button in buttonsWithSound)
        {
            if (button != null)
            {
                button.onClick.AddListener(() => PlayButtonSound());
            }
        }
        
        // Find the GameManager and grab references to its key buttons if not already specified
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            AddButtonIfNotNull(gameManager.nextButtonExplanation);
            AddButtonIfNotNull(gameManager.finalSubmitButton);
            AddButtonIfNotNull(gameManager.nextScenarioButton);
            AddButtonIfNotNull(gameManager.startButton);
            AddButtonIfNotNull(gameManager.quitButton);
        }
    }
    
    /// <summary>
    /// Adds a button to the sound list if it's not null and not already in the list
    /// </summary>
    private void AddButtonIfNotNull(Button button)
    {
        if (button != null && !buttonsWithSound.Contains(button))
        {
            buttonsWithSound.Add(button);
            button.onClick.AddListener(() => PlayButtonSound());
        }
    }
    
    /// <summary>
    /// Play the button click sound
    /// </summary>
    public void PlayButtonSound()
    {
        if (buttonClickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(buttonClickSound, volume);
        }
    }
    
    /// <summary>
    /// Static method to play button sound from anywhere
    /// </summary>
    public static void PlaySound()
    {
        if (_instance != null)
        {
            _instance.PlayButtonSound();
        }
    }
}
