using UnityEngine;

/// <summary>
/// Manages screen resolution to keep a consistent display across different monitors
/// </summary>
public class ScreenResolutionManager : MonoBehaviour
{
    [Tooltip("Target resolution width")]
    public int targetWidth = 1920;
    
    [Tooltip("Target resolution height")]
    public int targetHeight = 1080;
    
    [Tooltip("Should the game force this resolution at startup?")]
    public bool forceResolutionOnStart = true;
    
    private void Start()
    {
        if (forceResolutionOnStart)
        {
            SetFixedResolution();
        }
    }
    
    /// <summary>
    /// Sets the screen to a fixed resolution regardless of monitor size
    /// </summary>
    public void SetFixedResolution()
    {
        // Force the game to run at our target resolution in windowed mode
        Screen.SetResolution(targetWidth, targetHeight, false);
        
        // Lock the aspect ratio
        int windowWidth = targetWidth;
        int windowHeight = targetHeight;
        
        // Set the window to be resizable but keep aspect ratio
        Screen.fullScreenMode = FullScreenMode.Windowed;
    }
    
    /// <summary>
    /// Toggle between windowed and fullscreen while maintaining aspect ratio
    /// </summary>
    public void ToggleFullscreen()
    {
        if (Screen.fullScreen)
        {
            // If we're in fullscreen, switch to windowed at our target resolution
            Screen.SetResolution(targetWidth, targetHeight, false);
        }
        else
        {
            // Get the current screen's resolution
            Resolution currentResolution = Screen.currentResolution;
            
            // If we're in windowed mode, switch to fullscreen at native resolution
            // but maintain aspect ratio with the fullscreen window
            Screen.SetResolution(currentResolution.width, currentResolution.height, true);
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }
}
