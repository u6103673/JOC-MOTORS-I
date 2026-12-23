using System.IO;
using UnityEngine;

public class PetController : MonoBehaviour
{
    public static PetController Instance { get; private set; }

    [Header("Valors inicials Tamagochi")]
    [SerializeField] private int VIDA_INICIAL = 100;
    [SerializeField] private int GANA_INICIAL = 100;
    [SerializeField] private int AFECTE_INICIAL = 100;

    [Header("Objecte actual")]
    [SerializeField] private ObjectPet objActual;
    [SerializeField] private ObjectPet objAnt;

    [Header("Guardat")]
    [SerializeField] private ObjectPetRegistry registre;
    [SerializeField] private bool ignorarDesat = false;   // només per proves a l'editor

    [Header("Valors actuals")]
    [SerializeField] private int vida;
    [SerializeField] private int gana;
    [SerializeField] private int afecte;

    [Header("Energia (només lectura)")]
    [SerializeField] private int energia;
    [SerializeField] private int energiaMax;
    [SerializeField, Range(0, 100)] private int energiaPercent;

    private const int MIN = 0;
    private string idPendent = "";   // id desat que no s'ha pogut recuperar
    private string RutaSave => Path.Combine(Application.persistentDataPath, "pet.json");

    // Calcul de la vida/gana/afecte del tamagochi
    private int vidaMax()
    {
        return VIDA_INICIAL + (objActual != null ? objActual.perVida(VIDA_INICIAL) : 0);
    }
    private int ganaMax()
    {
        return GANA_INICIAL + (objActual != null ? objActual.perGana(GANA_INICIAL) : 0);
    }
    private int afecteMax()
    {
        return AFECTE_INICIAL + (objActual != null ? objActual.perAfecte(AFECTE_INICIAL) : 0);
    }

    private void aplicarMod()
    {
        if (objActual != null)
        {
            modVida(objActual.perVida(VIDA_INICIAL));
            modGana(objActual.perGana(GANA_INICIAL));
            modAfecte(objActual.perAfecte(AFECTE_INICIAL));
        }
        objAnt = objActual;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance != this) return;   // el duplicat no ha de fer res

        if (ignorarDesat || !Carregar())
        {
            // Primera partida (o proves): valors inicials + modificadors de l'objecte de l'inspector
            vida = VIDA_INICIAL;
            gana = GANA_INICIAL;
            afecte = AFECTE_INICIAL;

            aplicarMod();
        }
        else
        {
            // Evita que Update() cridi equiparObjecte i reinici les stats
            objAnt = objActual;
        }
    }

    // Modificadors de les estadistiques
    public void modVida(int valor)
    {
        vida = Mathf.Clamp(vida + valor, MIN, vidaMax());
    }
    public void modGana(int valor)
    {
        gana = Mathf.Clamp(gana + valor, MIN, ganaMax());
    }
    public void modAfecte(int valor)
    {
        afecte = Mathf.Clamp(afecte + valor, MIN, afecteMax());
    }

    public void equiparObjecte(ObjectPet equip)
    {
        if (objAnt != null)
        {
            vida = VIDA_INICIAL;
            gana = GANA_INICIAL;
            afecte = AFECTE_INICIAL;
        }

        objActual = equip;

        if (objActual != null)
        {
            modVida(objActual.perVida(VIDA_INICIAL));
            modGana(objActual.perGana(GANA_INICIAL));
            modAfecte(objActual.perAfecte(AFECTE_INICIAL));
        }

        vida = Mathf.Clamp(vida, MIN, vidaMax());
        gana = Mathf.Clamp(gana, MIN, ganaMax());
        afecte = Mathf.Clamp(afecte, MIN, afecteMax());

        objAnt = objActual;

        idPendent = "";   // s'ha triat un objecte nou (o cap): ja no hi ha res pendent
        Guardar();
    }

    // Update is called once per frame
    void Update()
    {
        if (Instance != this) return;

        if (objActual != objAnt)
        {
            equiparObjecte(objActual);
        }
        energia = getEnergia();
        energiaMax = getEnergiaMax();
        energiaPercent = getEnergiaPercent();
    }

    // Guardat i carrega
    public void Guardar()
    {
        var dades = new PetSaveData
        {
            vida = vida,
            gana = gana,
            afecte = afecte,
            idObjecte = objActual != null ? objActual.name : idPendent
        };
        File.WriteAllText(RutaSave, JsonUtility.ToJson(dades));
    }

    private bool Carregar()
    {
        if (!File.Exists(RutaSave)) return false;

        var dades = JsonUtility.FromJson<PetSaveData>(File.ReadAllText(RutaSave));
        if (dades == null) return false;

        ObjectPet trobat = registre != null ? registre.Trobar(dades.idObjecte) : null;

        if (trobat == null && !string.IsNullOrEmpty(dades.idObjecte))
        {
            idPendent = dades.idObjecte;   // el conservem perquè no es perdi en guardar
            Debug.LogWarning("No s'ha pogut recuperar l'objecte '" + dades.idObjecte + "'. Revisa el registre.");
        }
        objActual = trobat;

        // Els valors desats ja inclouen els modificadors de l'objecte,
        // per aixo s'assignen directament i no es crida aplicarMod().
        vida = Mathf.Clamp(dades.vida, MIN, vidaMax());
        gana = Mathf.Clamp(dades.gana, MIN, ganaMax());
        afecte = Mathf.Clamp(dades.afecte, MIN, afecteMax());
        return true;
    }

    [ContextMenu("Esborrar desat")]
    private void EsborrarDesat()
    {
        if (File.Exists(RutaSave)) File.Delete(RutaSave);
        Debug.Log("Desat esborrat.");
    }

    void OnApplicationPause(bool pause)
    {
        if (pause && Instance == this) Guardar();
    }
    void OnApplicationQuit()
    {
        if (Instance == this) Guardar();
    }

    // Getters de les estadistiques
    public int getVida() => vida;
    public int getGana() => gana;
    public int getAfecte() => afecte;

    public int getVidaMax() => vidaMax();
    public int getGanaMax() => ganaMax();
    public int getAfecteMax() => afecteMax();

    // Energia: suma de vida + gana + afecte
    public int getEnergia() => vida + gana + afecte;
    public int getEnergiaMax() => vidaMax() + ganaMax() + afecteMax();

    // Energia en rang 0..1 (ideal per a una barra d'UI)
    public float getEnergia01()
    {
        int max = getEnergiaMax();
        return max > 0 ? (float)getEnergia() / max : 0f;
    }

    // Energia en percentatge 0..100
    public int getEnergiaPercent() => Mathf.RoundToInt(getEnergia01() * 100f);
}

[System.Serializable]
public class PetSaveData
{
    public int vida;
    public int gana;
    public int afecte;
    public string idObjecte;   // buit si no hi ha cap objecte equipat
}