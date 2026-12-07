using UnityEngine;
using UnityEngine.UI;

public class card : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    public Sprite hiddenSprite;
    public Sprite iconSprite;
    
    public bool isSelected = false;
    
    public void Show()
    {
        iconImage.sprite = iconSprite;
        isSelected = true;
    }

    public void Hide()
    {
        iconImage.sprite = hiddenSprite;
        isSelected = false;
    }
}
