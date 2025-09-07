using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds save/load functionality buttons to the UI
/// </summary>
public class SaveLoadButtons : MonoBehaviour
{
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    
    private GameManager gameManager;
    
    void Start()
    {
        // Find the game manager
        gameManager = FindObjectOfType<GameManager>();
        
        if (gameManager == null)
        {
            Debug.LogError("GameManager not found in the scene!");
            return;
        }
        
        // Set up button listeners
        if (saveButton != null)
        {
            saveButton.onClick.AddListener(OnSaveButtonClick);
        }
        
        if (loadButton != null)
        {
            loadButton.onClick.AddListener(OnLoadButtonClick);
        }
    }
    
    void OnSaveButtonClick()
    {
        if (gameManager != null)
        {
            gameManager.SaveGame();
        }
    }
    
    void OnLoadButtonClick()
    {
        if (gameManager != null)
        {
            gameManager.LoadGame();
        }
    }
}
