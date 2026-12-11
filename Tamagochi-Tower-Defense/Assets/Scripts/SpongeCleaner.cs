using UnityEngine;
using UnityEngine.InputSystem;
public class SpongeCleaner : MonoBehaviour
{
    [Header("References")]
    public StatsManager statsManager;
    public PetMovement petMovement;
    public Camera targetCamera;

    [Header("Cleaning Settings")]
    public int passesRequired = 3;
    public float hygieneGain = 25f;
    private int currentPasses = 0;
    private bool isCleaningActive = false;
    private bool insideTarget = false;

    private void Awake()
    {
        if(targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        gameObject.SetActive(false);
    }

    public void StartCleaning()
    {
        currentPasses = 0;
        insideTarget = false;
        isCleaningActive = true;

        if(petMovement != null)
        {
            petMovement.SetCanMove(false);
        }

        gameObject.SetActive(true);
    }

    private void Update()
    {
        if(!isCleaningActive || targetCamera == null || Mouse.current == null)
        {
            return;
        }

        Vector2 pointerScreenPos = Mouse.current.position.ReadValue();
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

        if (other.CompareTag("Tamagotchi"))
        {
            insideTarget = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!isCleaningActive)
        {
            return;
        }

        if(other.CompareTag("Tamagotchi") && insideTarget)
        {
            insideTarget = false;
            currentPasses++;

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
        insideTarget = false;

        gameObject.SetActive(false);
        if(petMovement != null)
        {
            petMovement.SetCanMove(true);
        }
    }
}
