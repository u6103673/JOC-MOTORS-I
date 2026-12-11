using UnityEngine;

/// <summary>
/// Base de todas las torres: busca objetivo (el enemigo mas avanzado dentro del alcance),
/// gira la torreta hacia el y llama a Tick() cada frame. Cada tipo de torre solo implementa
/// como ataca.
/// </summary>
public abstract class Tower : MonoBehaviour {
    [Header("Info (para la tienda)")]
    public string displayName = "Torre";

    [Header("Puntería")]
    [SerializeField] protected float turnSpeed = 540f;
    [SerializeField, Tooltip("Grados de error permitidos para empezar a disparar")]
    protected float aimTolerance = 8f;

    [Header("Referencias")]
    [SerializeField] protected Transform turret;
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected GameObject muzzleFlash;

    [Header("Caducitat")]
	[SerializeField, Tooltip("Segons de vida de la torre. 0 = no caduca")] protected float lifetime = 60f;
	[SerializeField, Tooltip("Segons finals en què la torre parpelleja")] private float warnTime = 8f;
	[SerializeField] private bool showLifeBar = true;

    /// <summary>Alcance de la torre en unidades de mundo (1 casilla = 1 unidad).</summary>
    public abstract float Range { get; }

    /// <summary>Tipo de torre, para los enemigos que solo ciertas torres pueden targetear.</summary>
    public virtual TowerType Type => TowerType.Other;

    /// <summary>Precio de la torre en la tienda.</summary>
    public abstract int Price { get; }

    protected EnemyMovement target;
    protected float aimError = 180f;
    protected bool IsAimed => aimError <= aimTolerance;

    private float retargetTimer;
    private Vector3 turretRest;
    private float recoil;
    private float flashOffTime;

    private float lifeLeft;
	private SpriteRenderer baseRenderer;
	private Transform lifeFill;
	private static Sprite pixelSprite;

    protected virtual void Awake() {
        if (turret == null) turret = transform;
        if (firePoint == null) firePoint = turret;
        turretRest = turret.localPosition;
        if (muzzleFlash != null) muzzleFlash.SetActive(false);
        
        lifeLeft = lifetime;
		baseRenderer = GetComponent<SpriteRenderer>();
		if (lifetime > 0f && showLifeBar) CreateLifeBar();
    }

    protected virtual void Update() {
        float dt = Time.deltaTime;

		if (lifetime > 0f) {
			// el temps de vida només baixa mentre hi ha enemics vius
			if (EnemyMovement.Active.Count > 0) lifeLeft -= dt;
			UpdateLife();
			if (lifeLeft <= 0f) {
				Destroy(gameObject);
				return;
			}
		
		}

        retargetTimer -= dt;
        if (!IsValidTarget(target) || retargetTimer <= 0f) {
            target = FindTarget();
            retargetTimer = 0.2f;
        }

        if (target != null) {
            aimError = AimAt(GetAimPoint(target), dt);
        } else {
            aimError = 180f;
        }


        Tick(dt);

        // retroceso al disparar
        recoil = Mathf.MoveTowards(recoil, 0f, dt * 0.6f);
        turret.localPosition = turretRest - turret.right * recoil;

        if (muzzleFlash != null && muzzleFlash.activeSelf && Time.time >= flashOffTime) {
            muzzleFlash.SetActive(false);
        }
    }

    /// <summary>Logica de ataque de cada torre. Se llama cada frame.</summary>
    protected abstract void Tick(float dt);

    /// <summary>Punto al que apunta la torreta. Por defecto, la posicion actual del enemigo.</summary>
    protected virtual Vector2 GetAimPoint(EnemyMovement enemy) {
        return enemy.transform.position;
    }

    protected virtual EnemyMovement FindTarget() {
        EnemyMovement best = null;
        float bestScore = float.MinValue;
        Vector2 pos = transform.position;
        float r = Range;
        var list = EnemyMovement.Active;

        for (int i = 0; i < list.Count; i++) {
            EnemyMovement e = list[i];
            if (e == null || e.IsDead) continue;
            if (!e.CanBeTargetedBy(Type)) continue;
            if (Vector2.Distance(pos, e.transform.position) > r + e.HitRadius) continue;

            float score = e.PathProgress; // el que va mas adelantado
            if (score > bestScore) {
                bestScore = score;
                best = e;
            }
        }
        return best;
    }

    protected bool IsValidTarget(EnemyMovement e) {
        if (e == null || e.IsDead || !e.isActiveAndEnabled) return false;
        if (!e.CanBeTargetedBy(Type)) return false;
        return Vector2.Distance(transform.position, e.transform.position) <= Range + e.HitRadius;
    }

    /// <summary>Gira la torreta hacia el punto y devuelve el error de angulo en grados.</summary>
    protected float AimAt(Vector2 point, float dt) {
        Vector2 dir = point - (Vector2)turret.position;
        float desired = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float current = turret.eulerAngles.z;
        float next = Mathf.MoveTowardsAngle(current, desired, turnSpeed * dt);
        turret.rotation = Quaternion.Euler(0f, 0f, next);
        return Mathf.Abs(Mathf.DeltaAngle(next, desired));
    }

    protected void Kick(float amount) {
        recoil = Mathf.Max(recoil, amount);
    }

    protected void ShowMuzzleFlash(float duration = 0.05f) {
        if (muzzleFlash == null) return;
        muzzleFlash.transform.localScale = Vector3.one * Random.Range(0.8f, 1.25f);
        muzzleFlash.SetActive(true);
        flashOffTime = Time.time + duration;
    }

    protected static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b) {
        Vector2 ab = b - a;
        float len2 = ab.sqrMagnitude;
        if (len2 < 0.0001f) return Vector2.Distance(p, a);
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
        return Vector2.Distance(p, a + ab * t);
    }

    protected virtual void OnDrawGizmosSelected() {
        Gizmos.color = new Color(1f, 1f, 1f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, Range);
    }

    	private void UpdateLife() {
		float ratio = Mathf.Clamp01(lifeLeft / lifetime);

		if (lifeFill != null) {
			lifeFill.localScale = new Vector3(0.7f * ratio, 0.07f, 1f);
			lifeFill.GetComponent<SpriteRenderer>().color =
				Color.Lerp(new Color(0.95f, 0.2f, 0.2f), new Color(0.3f, 0.85f, 0.95f), ratio);
		}

		// els últims segons, la base parpelleja
		if (baseRenderer != null) {
			float alpha = lifeLeft < warnTime ? 0.55f + 0.45f * Mathf.Sin(Time.time * 12f) : 1f;
			Color c = baseRenderer.color;
			c.a = alpha;
			baseRenderer.color = c;
		}
	}

	private void CreateLifeBar() {
		if (pixelSprite == null) {
			var tex = new Texture2D(1, 1);
			tex.SetPixel(0, 0, Color.white);
			tex.Apply();
			pixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
		}

		var root = new GameObject("LifeBar").transform;
		root.SetParent(transform, false);
		root.localPosition = new Vector3(0f, -0.45f, 0f);

		var bg = new GameObject("BG").AddComponent<SpriteRenderer>();
		bg.transform.SetParent(root, false);
		bg.sprite = pixelSprite;
		bg.color = new Color(0f, 0f, 0f, 0.65f);
		bg.sortingOrder = 20;
		bg.transform.localPosition = new Vector3(-0.365f, 0f, 0f);
		bg.transform.localScale = new Vector3(0.73f, 0.1f, 1f);

		var fill = new GameObject("Fill").AddComponent<SpriteRenderer>();
		fill.transform.SetParent(root, false);
		fill.sprite = pixelSprite;
		fill.sortingOrder = 21;
		fill.transform.localPosition = new Vector3(-0.35f, 0f, 0f);
		lifeFill = fill.transform;
	}
}
