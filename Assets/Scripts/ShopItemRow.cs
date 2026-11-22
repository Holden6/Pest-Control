using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ShopItemRow : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public TMP_Text priceText;
    public Button buyButton;
    public TMP_Text buttonText;

    public void Setup(string itemName, string description, string price,
                      string buttonLabel, bool canBuy, UnityAction onBuy)
    {
        nameText.text = itemName;
        descriptionText.text = description;
        priceText.text = price;
        buttonText.text = buttonLabel;
        buyButton.interactable = canBuy;
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(onBuy);
    }
}
