using System;
using Unity.VisualScripting;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Serializable]
    public class FoodItem
    {
        public string itemName = "Aliment";
        public int price = 20;
        public float hungerGain = 15f;
    }

    [Header("UI")]
    public GameObject shopPanel;

    [Header("GameReferences")]
    public StatsManager statsManager;
    public PetMovement petMovement;

    [Header("Food Catalog")]
    public FoodItem[] foodItems = new FoodItem[]
    {
        new FoodItem {itemName = "Xocolata", price = 15, hungerGain = 10f},
        new FoodItem {itemName = "Plàtan", price = 20, hungerGain = 12f},
        new FoodItem {itemName = "Kiwi", price = 40, hungerGain = 12f},
        new FoodItem {itemName = "Melmelada", price = 60, hungerGain = 25f}
    };

    public void Start()
    {
        if(shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    public void OpenShop()
    {
        if(shopPanel != null)
        {
            shopPanel.SetActive(true);
        }

        if(petMovement != null)
        {
            petMovement.SetCanMove(false);
        }
    }

    public void CloseShop()
    {
        if(shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        if(petMovement != null)
        {
            petMovement.SetCanMove(true);
        }
    }

    public void BuyFoodByIndex(int index)
    {
        Debug.Log($"Economy.main és null? {Economy.main == null} | Money: {(Economy.main != null ? Economy.main.Money : -1)}");
        if (foodItems == null || index < 0 || index >= foodItems.Length)
        {
            return;
        }

        if(Economy.main == null)
        {
            return;
        }

        FoodItem item = foodItems[index];

        if (Economy.main.TrySpend(item.price))
        {
            if(statsManager != null)
            {
                statsManager.Feed(item.hungerGain);
            }
            Debug.Log($"Has comprat {item.itemName} per {item.price} {Economy.Symbol}");
        }
        else
        {
            Economy.main.FlashNotEnough();
        }
    }
}
