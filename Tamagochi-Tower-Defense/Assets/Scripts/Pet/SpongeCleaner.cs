using UnityEngine;
using UnityEngine.InputSystem;
public class SpongeCleaner : MonoBehaviour
{
    [Header("References")]
    public StatsManager statsManager; //Per poder cridar Clean()
    public PetMovement petMovement; //Per aturar el moviment del no Tamagotchi
    public Camera targetCamera; //Per convertir la posició de la pantalla a coordenades de món

    [Header("Cleaning Settings")]
    public int passesRequired = 4; //Passades per completar la neteja
    public float hygieneGain = 25f; //Punts d'higiene que es guanyen al completar una neteja
    public float passCooldown = 0.4f; //Segons entre passada i passada
    private int currentPasses = 0; //Comptador de passades
    private bool isCleaningActive = false; //Mode de neteja actiu o no
    private float lastPassTime = -10f; //Guarda el moment de ´l'última passada

    private void Awake()
    {
        if(targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        gameObject.SetActive(false); //Amaguem l'esponja
    }

    public void StartCleaning()
    {
        currentPasses = 0;
        lastPassTime = -10f;
        isCleaningActive = true;

        if(petMovement != null)
        {
            petMovement.SetCanMove(false); //Bloquegem el moviment del no Tamagotchi
        }

        gameObject.SetActive(true); //Fem aparèixer l'esponja
    }

    private void Update()
    {
        if(!isCleaningActive || targetCamera == null || Mouse.current == null)
        {
            return;
        }

        Vector2 pointerScreenPos = Mouse.current.position.ReadValue(); //Llegim la posició del ratolí a la pantalla
        Vector3 worldPos = targetCamera.ScreenToWorldPoint(new Vector3(
            pointerScreenPos.x,
            pointerScreenPos.y,
            Mathf.Abs(targetCamera.transform.position.z - transform.position.z)
        ));

        worldPos.z = transform.position.z;
        transform.position = worldPos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isCleaningActive)
        {
            return;
        }

        if (other.CompareTag("Tamagotchi") && Time.time - lastPassTime >= passCooldown)
        {
            lastPassTime = Time.time;
            currentPasses++;
            Debug.Log($"Passada {currentPasses}/{passesRequired}");

            if(currentPasses >= passesRequired)
            {
                if(statsManager != null)
                {
                    statsManager.Clean(hygieneGain);
                }

                FinishCleaning();
            }
        }
    }

    private void FinishCleaning()
    {
        isCleaningActive = false;
        currentPasses = 0;
        gameObject.SetActive(false);

        if(petMovement != null)
        {
            petMovement.SetCanMove(true);
        }
    }
}
