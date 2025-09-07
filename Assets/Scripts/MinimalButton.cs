using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class MinimalButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Button Settings")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 1.0f);  // Dark gray
    public Color hoverColor = new Color(0.4f, 0.4f, 0.4f, 1.0f);   // Light gray
    public Color textColor = Color.white;
    public float cornerRadius = 5f;
    
    [Header("References")]
    public TMP_Text buttonText;
    
    private Button button;
    private Image buttonImage;
    
    private void Awake()
    {
        // Get the button component
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        
        if (!buttonImage)
        {
            // If there's no image component, add one
            buttonImage = gameObject.AddComponent<Image>();
        }
        
        // If no text component was assigned, try to find one in the children
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TMP_Text>();
        }
        
        // Preserve existing colors if they're already set
        if (buttonImage && buttonImage.color != Color.white)
        {
            normalColor = buttonImage.color;
        }
        
        // Style the button
        StyleButton();
    }
    
    private void StyleButton()
    {
        if (buttonImage)
        {
            // Set up the image component for a minimal look
            buttonImage.color = normalColor;
            
            // Make sure the button has a nice sprite (could be the default UI sprite or blank)
            if (buttonImage.sprite == null)
            {
                buttonImage.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
            }
            
            // Make it a nice sliced sprite with rounded corners
            buttonImage.type = Image.Type.Sliced;
        }
        
        if (buttonText)
        {
            // Style the text
            buttonText.color = textColor;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.fontStyle = FontStyles.Bold;
        }
        
        // Configure the button's transition
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = hoverColor;
        colors.pressedColor = new Color(
            normalColor.r * 0.8f,
            normalColor.g * 0.8f,
            normalColor.b * 0.8f,
            normalColor.a
        );
        button.colors = colors;
    }
    
    // Implement hover effects
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage)
        {
            buttonImage.color = hoverColor;
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage)
        {
            buttonImage.color = normalColor;
        }
    }
    
    // Public method to set the button text
    public void SetText(string text)
    {
        if (buttonText)
        {
            buttonText.text = text;
        }
    }
}
