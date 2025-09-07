using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class SimpleButton : MonoBehaviour
{
    [Header("Button Style")]
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(0.9f, 0.9f, 0.9f);
    public Color pressedColor = new Color(0.8f, 0.8f, 0.8f);
    public Color textColor = Color.black;
    public float cornerRadius = 10f;
    
    private Button button;
    private Image image;
    private TMP_Text text;
    
    private void Awake()
    {
        // Get or add required components
        button = GetComponent<Button>();
        if (button == null)
            button = gameObject.AddComponent<Button>();
            
        image = GetComponent<Image>();
        if (image == null)
            image = gameObject.AddComponent<Image>();
            
        // Find text component in children
        text = GetComponentInChildren<TMP_Text>(true);
        
        ApplyStyle();
    }
    
    private void ApplyStyle()
    {
        if (image != null)
        {
            // Apply image settings
            image.color = normalColor;
            
            // Make sure we have a sprite with rounded corners
            image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
        }
        
        if (button != null)
        {
            // Set button color transitions
            ColorBlock colors = button.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = hoverColor;
            colors.pressedColor = pressedColor;
            colors.selectedColor = hoverColor;
            button.colors = colors;
            
            // Add a nice transition
            button.transition = Selectable.Transition.ColorTint;
        }
        
        if (text != null)
        {
            // Style text
            text.color = textColor;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
        }
    }
}
