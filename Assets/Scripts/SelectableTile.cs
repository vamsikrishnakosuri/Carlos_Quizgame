using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class SelectableTile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Event that fires when the tile is selected/deselected with the text as parameter
    public event Action<string, bool> OnTileSelectionChanged;
    
    [Header("Assign the child TMP_Text manually")]
    public TMP_Text tileText;

    private bool isSelected = false;
    private bool isHovered = false;
    private Color selectedColor = new Color(0.4f, 0.8f, 0.4f);  // Green
    private Color deselectedColor = new Color(0.9f, 0.9f, 0.9f); // Light gray
    private Color hoverColor = new Color(0.7f, 0.9f, 0.7f);     // Light green for hover

    private Button button;
    private Image image;

    void Start()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();

        if (button != null)
            button.onClick.AddListener(ToggleSelection);

        UpdateColor();
    }

    public void ToggleSelection()
    {
        isSelected = !isSelected;
        UpdateColor();
        
        // Notify listeners about selection change
        if (tileText != null)
        {
            OnTileSelectionChanged?.Invoke(tileText.text, isSelected);
        }
    }

    private void UpdateColor()
    {
        if (image != null)
        {
            if (isSelected)
                image.color = selectedColor;
            else if (isHovered)
                image.color = hoverColor;
            else
                image.color = deselectedColor;
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        UpdateColor();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        UpdateColor();
    }

    public bool IsSelected()
    {
        return isSelected;
    }

    public void SetSelected(bool value)
    {
        isSelected = value;
        UpdateColor();
        
        // Notify listeners about selection change if this is a programmatic selection
        if (isSelected && tileText != null)
        {
            OnTileSelectionChanged?.Invoke(tileText.text, isSelected);
        }
    }

    public void SetText(string newText)
    {
        if (tileText != null)
            tileText.text = newText;
    }

    public string GetText()
    {
        return tileText != null ? tileText.text : "";
    }
}
