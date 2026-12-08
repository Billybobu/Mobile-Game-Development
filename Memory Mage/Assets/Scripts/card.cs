using UnityEngine;
using UnityEngine.UI;

public class card : MonoBehaviour
{
    // This script is attached to each card prefab and handles the card's state (hidden or revealed) and its icon.

    [SerializeField] private Image iconImage; // The Image component that displays the card's icon.

    public Sprite hiddenSprite; // The sprite that represents the hidden state of the card.
    public Sprite iconSprite; // The sprite that represents the revealed state of the card.

    public bool isSelected = false; // A flag to indicate whether the card is currently selected (revealed) or not.

    public cardController cardController; // Reference to the cardController script to notify when the card is selected.

    // This method is called to reveal the card's icon. It sets the iconImage's sprite to the iconSprite and marks the card as selected.
    public void Show()
    {
        iconImage.sprite = iconSprite;
        isSelected = true;
    }

    // This method is called to hide the card's icon. It sets the iconImage's sprite to the hiddenSprite and marks the card as not selected.
    public void Hide()
    {
        iconImage.sprite = hiddenSprite;
        isSelected = false;
    }

    public void OnCardClicked()
    {
        // This method is called when the card is clicked. It notifies the cardController that this card has been selected.
        cardController.SetCardSelected(this);
    }
}
