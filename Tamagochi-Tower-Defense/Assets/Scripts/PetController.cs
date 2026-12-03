using UnityEngine;

public class PetController : MonoBehaviour
{
    [Header("Valors inicials Tamagochi")]
    [SerializeField] private int VIDA_INICIAL = 100;
    [SerializeField] private int GANA_INICIAL = 100;
    [SerializeField] private int AFECTE_INICIAL = 100;

    [Header("Objecte actual")]
    [SerializeField] private ObjectPet objActual;
    [SerializeField] private ObjectPet objAnt;

    [Header("Valors actuals")]
    [SerializeField] private int vida;
    [SerializeField] private int gana;
    [SerializeField] private int afecte;

    private const int MIN = 0;

    // Calcul de la vida/gana/afecte del tamagochi
    private int vidaMax() {
        return VIDA_INICIAL + (objActual != null ? objActual.perVida(VIDA_INICIAL) : 0);
    }
    private int ganaMax(){
        return GANA_INICIAL + (objActual != null ? objActual.perGana(GANA_INICIAL) : 0);
    }
    private int afecteMax(){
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        vida = VIDA_INICIAL;
        gana = GANA_INICIAL;
        afecte = AFECTE_INICIAL;

        aplicarMod();
    }

    // Modificadors de les estadistiques
    public void modVida(int valor){
        vida = Mathf.Clamp(vida + valor, MIN, vidaMax());
    }
    public void modGana(int valor){
        gana = Mathf.Clamp(gana + valor, MIN, ganaMax());
    }
    public void modAfecte(int valor){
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
    }
    // Update is called once per frame
    void Update() {
        if (objActual != objAnt)
        {
            equiparObjecte(objActual);
        }
    }

    // Getters de les estadistiques
    public int getVida() => vida;
    public int getGana() => gana;
    public int getAfecte() => afecte;

    public int getVidaMax() => vidaMax();
    public int getGanaMax() => ganaMax();
    public int getAfecteMax() => afecteMax();
}
