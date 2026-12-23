using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ToastFeedingSystem : MonoBehaviour, IPointerClickHandler, IDragHandler
{
    [Serializable]
    public class IngredientData
    {
        public string id;
        public string displayName;
        public float hungerPerPlacement = 8f;
        public Sprite icon;
        public Button selectBtn;
        public TextMeshProUGUI btnLabel;
        public int ownedCount = 0;
        [HideInInspector] public bool usedInCurrentToast = false;
    }

    [Header("UI References")]
    public GameObject toastPanel;
    public RectTransform breadSliceArea;
    public GameObject placedIngredientPrefab;

    [Header("Game References")]
    public StatsManager statsManager;
    public PetMovement petMovement;

    [Header("Drawing and trail settings")]
    public float minDragDistance = 8f;

    [Header("Hunger Settings")]
    public float plainToastHunger = 6f;

    [Header("Toast Bounds")]
    public float innerPadding = 16f;

    [Header("Ingredients")]
    public List<IngredientData> ingredients = new List<IngredientData>();

    private readonly List<GameObject> spawnedToppings = new List<GameObject>();
    private int selectedIndex = -1;
    private float toppingsHungerBonus = 0f;
    private Vector2 lastPlacedLocalPoint;
    private bool hasLastPoint = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        TryPlaceToppingAtScreenPoint(eventData.position, eventData.pressEventCamera, forcePlace: true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        TryPlaceToppingAtScreenPoint(eventData.position, eventData.pressEventCamera, forcePlace: false);
    }

    private void TryPlaceToppingAtScreenPoint(Vector2 screenPoint, Camera eventCamera, bool forcePlace)
    {
        if (toastPanel == null || !toastPanel.activeSelf)
        {
            return;
        }

        if (breadSliceArea == null || placedIngredientPrefab == null)
        {
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= ingredients.Count)
        {
            return;
        }

        IngredientData item = ingredients[selectedIndex];
        if (item.ownedCount <= 0)
        {
            return;
        }

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            breadSliceArea,
            screenPoint,
            eventCamera,
            out Vector2 localPoint))
        {
            return;
        }

        GameObject go = Instantiate(placedIngredientPrefab, breadSliceArea);
        RectTransform rt = go.GetComponent<RectTransform>();
        Image img = go.GetComponent<Image>();

        if (img != null && item.icon != null)
        {
            img.sprite = item.icon;
            img.SetNativeSize();
            img.raycastTarget = false;
        }

        Vector2 itemSize;
        Vector2 clampedPoint;
        if (rt != null)
        {
            itemSize = rt.rect.size;
            clampedPoint = ClampPointInsideArea(localPoint, itemSize);
        }
        else
        {
            itemSize = Vector2.zero;
            clampedPoint = localPoint;
        }

        if (!forcePlace && hasLastPoint && Vector2.Distance(clampedPoint,lastPlacedLocalPoint) < minDragDistance)
        {
            Destroy(go);
            return;
        }

        if (rt != null)
        {
            rt.anchoredPosition = clampedPoint;
        }

        lastPlacedLocalPoint = clampedPoint;
        hasLastPoint = true;

        spawnedToppings.Add(go);
        item.usedInCurrentToast = true;
        toppingsHungerBonus += item.hungerPerPlacement;
    }
    private void Start()
    {
        if(toastPanel != null)
        {
            toastPanel.SetActive(false);
        }

        RefreshAllIngredientUI();
    }

    public void AddIngredient(int index, int amount = 1)
    {
        if(index < 0 || index >= ingredients.Count)
        {
            return;
        }

        ingredients[index].ownedCount = Mathf.Max(0, ingredients[index].ownedCount + amount);
        RefreshAllIngredientUI();
    }

    public void OpenToastPanel()
    {
        ClearToastVisualsAndFlags();
        toppingsHungerBonus = 0f;
        selectedIndex = GetFirstOwnedIngredientIndex();

        if(toastPanel != null)
        {
            toastPanel.SetActive(true);
        }

        if (petMovement != null)
        {
            petMovement.SetCanMove(false);
        }

        RefreshAllIngredientUI();
    }

    public void SelectIngredient(int index)
    {
        if(index < 0 || index >= ingredients.Count)
        {
            return;
        }

        if (ingredients[index].ownedCount <= 0)
        {
            return;
        }

        selectedIndex = index;
        RefreshAllIngredientUI();
    }

    private Vector2 ClampPointInsideArea(Vector2 point, Vector2 itemSize)
    {
        Rect areaRect = breadSliceArea.rect;

        float halfItemW = itemSize.x*0.5f;
        float halfItemH = itemSize.y*0.5f;

        float minX = areaRect.xMin+halfItemW+innerPadding;
        float maxX = areaRect.xMax-halfItemW-innerPadding;
        float minY = areaRect.yMin+halfItemH+innerPadding;
        float maxY = areaRect.yMax-halfItemH-innerPadding;

        float clampedX = (minX <= maxX) ? Mathf.Clamp(point.x, minX, maxX) : areaRect.center.x;
        float clampedY = (minY <= maxY) ? Mathf.Clamp(point.y, minY, maxY) : areaRect.center.y;

        return new Vector2(clampedX, clampedY);
    }

    public void ConfirmToastAndFeed()
    {
        for(int i=0; i<ingredients.Count; i++)
        {
            IngredientData item = ingredients[i];
            if(item.usedInCurrentToast && item.ownedCount > 0)
            {
                item.ownedCount--;
            }
        }

        float totalHunger = plainToastHunger + toppingsHungerBonus;
        if(statsManager != null)
        {
            statsManager.Feed(totalHunger);
        }

        ClosePanelInternal();
    }

    public void CancelToast()
    {
        ClosePanelInternal();
    }

    private void ClosePanelInternal()
    {
        ClearToastVisualsAndFlags();
        toppingsHungerBonus = 0f;
        selectedIndex = -1;

        if(toastPanel != null)
        {
            toastPanel.SetActive(false);
        }
        if(petMovement != null)
        {
            petMovement.SetCanMove(true);
        }

        RefreshAllIngredientUI();
    }

    private void ClearToastVisualsAndFlags()
    {
        for(int i=0; i<spawnedToppings.Count; i++)
        {
            if (spawnedToppings[i] != null)
            {
                Destroy(spawnedToppings[i]);
            }
        }
        spawnedToppings.Clear();
        for(int i=0; i<ingredients.Count; i++)
        {
            ingredients[i].usedInCurrentToast = false;
        }

        hasLastPoint = false;
    }

    private int GetFirstOwnedIngredientIndex()
    {
        for(int i=0; i < ingredients.Count; i++)
        {
            if (ingredients[i].ownedCount > 0)
            {
                return i;
            }
        }
        return -1;
    }

    private void RefreshAllIngredientUI()
    {
        for(int i=0; i<ingredients.Count; i++)
        {
            IngredientData item = ingredients[i];
            if(item.btnLabel != null)
            {
                item.btnLabel.text = $"{item.displayName} x{item.ownedCount}";
            }

            if(item.selectBtn != null)
            {
                item.selectBtn.interactable = item.ownedCount > 0;
            }
        }
    }
}
