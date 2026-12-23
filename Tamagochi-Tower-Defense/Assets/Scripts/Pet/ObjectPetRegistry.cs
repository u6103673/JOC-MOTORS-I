using UnityEngine;

[CreateAssetMenu(fileName = "ObjectPetRegistry", menuName = "Pet/Registre d'objectes")]
public class ObjectPetRegistry : ScriptableObject
{
    [SerializeField] private ObjectPet[] objectes = new ObjectPet[0];

    public ObjectPet Trobar(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        if (objectes == null || objectes.Length == 0)
        {
            Debug.LogWarning("ObjectPetRegistry: la llista d'objectes està buida. Afegeix-hi els teus ObjectPet a l'inspector.", this);
            return null;
        }

        foreach (var o in objectes)
        {
            if (o != null && o.name == id) return o;   // l'id és el nom de l'asset
        }

        Debug.LogWarning("ObjectPetRegistry: no s'ha trobat cap objecte amb l'id '" + id + "'.", this);
        return null;
    }
}