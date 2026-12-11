using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// Dinero del jugador. Empieza con "startingMoney" y gana el "reward" de cada enemigo que muere.
/// Dibuja el contador solo (debajo de la barra de vida).
/// </summary>
public class Economy : MonoBehaviour {
	public static Economy main;

	[SerializeField] private int startingMoney = 200;

	public int Money { get; private set; }
	public event Action<int> Changed;

	private Text label;
	private float errorFlash;

	/// <summary>Símbol de la moneda (⚡). El fan servir el comptador i la botiga.</summary>
	public const string Symbol = "\u26A1";

	[SerializeField, Tooltip("Diners que afegeix la tecla L")] private int cheatAmount = 100;

	private void Awake() {
		main = this;
		Money = startingMoney;
		BuildUI();
		Refresh();
	}

	private void OnEnable() {
		EnemyHealth.Died += OnEnemyDied;
	}

	private void OnDisable() {
		EnemyHealth.Died -= OnEnemyDied;
	}

	private void OnEnemyDied(EnemyHealth enemy) {
		Add(enemy.Reward);
	}

	public bool CanAfford(int amount) {
		return Money >= amount;
	}

	public bool TrySpend(int amount) {
		if (!CanAfford(amount)) return false;
		Money -= amount;
		Refresh();
		return true;
	}

	public void Add(int amount) {
		Money += amount;
		Refresh();
	}

	/// <summary>Hace parpadear el contador en rojo (no hay dinero suficiente).</summary>
	public void FlashNotEnough() {
		errorFlash = 0.5f;
	}

	private void Update() {
		// Tecla L: suma diners
		if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame) {
			Add(cheatAmount);
		}

		if (errorFlash > 0f) {
			errorFlash -= Time.unscaledDeltaTime;
			bool on = Mathf.FloorToInt(errorFlash * 12f) % 2 == 0;
			label.color = on ? new Color(1f, 0.25f, 0.25f) : Color.white;
		} else {
			label.color = new Color(1f, 0.88f, 0.25f);
		}
	}

	private void Refresh() {
		label.text = Symbol + " " + Money;
		Changed?.Invoke(Money);
	}

	private void BuildUI() {
		var canvasGo = new GameObject("EconomyUI");
		canvasGo.transform.SetParent(transform, false);
		var canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;
		var scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920, 1080);

		var go = new GameObject("Money", typeof(RectTransform));
		go.transform.SetParent(canvasGo.transform, false);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
		rt.anchoredPosition = new Vector2(30f, -82f);
		rt.sizeDelta = new Vector2(420f, 50f);

		label = go.AddComponent<Text>();
		label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		label.fontSize = 40;
		label.fontStyle = FontStyle.Bold;
		label.alignment = TextAnchor.MiddleLeft;
		label.raycastTarget = false;
		var outline = go.AddComponent<Outline>();
		outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
		outline.effectDistance = new Vector2(2f, -2f);
	}
}