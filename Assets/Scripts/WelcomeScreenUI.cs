using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WelcomeScreenUI : MonoBehaviour
{
    [Header("Button References")]
    public Button startButton;
    public Button quitButton;
    
    [Header("Style Settings")]
    public Color buttonColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color buttonHoverColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color buttonTextColor = Color.white;
    public Vector2 buttonSize = new Vector2(200f, 50f);
    public float buttonSpacing = 20f;
    public float cornerRadius = 5f;
    
    void Start()
    {
        StyleButtons();
    }
    
    public void StyleButtons()
    {
        StyleButton(startButton, "START");
        StyleButton(quitButton, "QUIT");
        
        // Position the buttons nicely
        RectTransform startRect = startButton.GetComponent<RectTransform>();
        RectTransform quitRect = quitButton.GetComponent<RectTransform>();
        
        if (startRect && quitRect)
        {
            startRect.sizeDelta = buttonSize;
            quitRect.sizeDelta = buttonSize;
            
            // Position them vertically with some spacing
            startRect.anchoredPosition = new Vector2(0, buttonSpacing);
            quitRect.anchoredPosition = new Vector2(0, -buttonSpacing);
        }
    }
    
    private void StyleButton(Button button, string label)
    {
        if (button == null) 
        {
            Debug.LogWarning($"Button {label} not assigned");
            return;
        }
        
        // Check if the button already has a color set
        Image buttonImage = button.GetComponent<Image>();
        Color existingColor = Color.white;
        if (buttonImage && buttonImage.color != Color.white)
        {
            existingColor = buttonImage.color;
        }
        
        // Add our MinimalButton component
        MinimalButton minimalButton = button.gameObject.GetComponent<MinimalButton>();
        if (minimalButton == null)
        {
            minimalButton = button.gameObject.AddComponent<MinimalButton>();
        }
        
        // Configure the minimal button - respect existing colors if present
        minimalButton.normalColor = existingColor != Color.white ? existingColor : buttonColor;
        minimalButton.hoverColor = buttonHoverColor;
        minimalButton.textColor = buttonTextColor;
        minimalButton.cornerRadius = cornerRadius;
        
        // Make sure the button has a text component
        TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
        if (buttonText == null)
        {
            // Create a new Text child
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(button.transform);
            
            // Add TMP component
            buttonText = textObj.AddComponent<TextMeshProUGUI>();
            
            // Position and size it properly
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }
        
        // Set button text
        buttonText.text = label;
        buttonText.color = buttonTextColor;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.fontSize = 20;
        buttonText.fontStyle = FontStyles.Bold;
        
        // Assign the text component to the MinimalButton
        minimalButton.buttonText = buttonText;
    }
}
