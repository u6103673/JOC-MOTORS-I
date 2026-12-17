using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviEscena : MonoBehaviour
{
    [SerializeField] private string nomEscena;

    public void CarregarEscena()
    {
        SceneManager.LoadScene(nomEscena);
    }
}