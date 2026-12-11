using UnityEngine;
using UnityEngine.UI;

public class StatsManager : MonoBehaviour
{
    [Header("UI Sliders")]
    public Slider hungerSlider;
    public Slider hygieneSlider;

    [Header("Stats Settings")]
    public float maxStat = 100f;
    public float hungerDecayPerSecond = 2f;
    public float hygieneDecayPerSecond = 1.5f;

    public float currentHunger;
    public float currentHygiene;

    private void Start()
    {
        currentHunger = maxStat;
        currentHygiene = maxStat;

        SetupSlider(hungerSlider, currentHunger);
        SetupSlider(hygieneSlider, currentHygiene);
    }

    private void Update()
    {
        currentHunger = Mathf.Clamp(currentHunger - hungerDecayPerSecond * Time.deltaTime, 0f, maxStat);
        currentHygiene = Mathf.Clamp(currentHygiene - hygieneDecayPerSecond * Time.deltaTime, 0f, maxStat);
        UpdateUI();
    }

    private void SetupSlider(Slider slider, float initialValue)
    {
        if(slider == null)
        {
            return;
        }
        slider.minValue = 0f;
        slider.maxValue = maxStat;
        slider.value = initialValue;
    }

    private void UpdateUI()
    {
        if(hungerSlider != null)
        {
            hungerSlider.value = currentHunger;
        }
        if(hygieneSlider != null)
        {
            hygieneSlider.value = currentHygiene;
        }
    }

    public void Feed(float amount = 25f)
    {
        currentHunger = Mathf.Clamp(currentHunger + amount, 0f, maxStat);
        Debug.Log($"Feed cridat (+{amount}). Nova gana: {currentHunger} | Slider null? {hungerSlider == null}");
        UpdateUI();
    }

    public void Clean(float amount = 25f)
    {
        currentHygiene = Mathf.Clamp(currentHygiene + amount, 0f, maxStat);
        UpdateUI();
    }
}
