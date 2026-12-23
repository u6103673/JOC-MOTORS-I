using UnityEngine;

[CreateAssetMenu(fileName = "ObjectPet", 
    menuName = "Scriptable Objects/ObjectPet")]
public class ObjectPet : ScriptableObject
{
    [Header("Valors del objecte")]
    [SerializeField] private float percentatgeVida = 0;
    [SerializeField] private float percentatgeGana = 0;
    [SerializeField] private float percentatgeAfecte = 0;

    public int perVida(int vida)
    {
        return Mathf.RoundToInt(vida * percentatgeVida / 100f);
    }
    public int perGana(int gana)
    {
        return Mathf.RoundToInt(gana * percentatgeGana / 100f);
    }
    public int perAfecte(int afecte)
    {
        return Mathf.RoundToInt(afecte * percentatgeAfecte / 100f);
    }
}

