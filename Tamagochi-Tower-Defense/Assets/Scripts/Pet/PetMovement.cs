using UnityEngine;
using UnityEngine.InputSystem;

public class PetMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3f;
    public bool canMove = true;

    [Header("Floor and x Bounds")]
    public float groundY = -3.47f;
    public float minX = -5f;
    public float maxX = 5f;

    private Vector2 targetPosition;
    private bool isMoving = false;

    void Start()
    {
        //Col·loquem el personatge a l'altura del terra i dins dels límits definits per a l'eix x
        float startX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector2(startX, groundY);
        targetPosition = transform.position;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove)
        {
            isMoving = false;
        }
    }

    void Update()
    {
        //Si no es pot moure tornem
        if (!canMove)
        {
            return;
        }

        //Detectem el clic del ratolí a la pantalla
        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(
                mousePos.x,
                mousePos.y,
                Mathf.Abs(Camera.main.transform.position.z-transform.position.z)
            ));

            //Limitem la posició en l'eix x per evitar que el no tamagotchi surti de l'habitació
            float clampedX = Mathf.Clamp(worldPos.x, minX, maxX);
            targetPosition = new Vector2(clampedX, groundY);
            isMoving = true;
        }

        //Si isMoving = true, realitzem el desplaçament horitzontal
        if(isMoving)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            //Girem el no tamagotchi cap a la direcció del moviment
            if(targetPosition.x < transform.position.x - 0.01f)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                if (targetPosition.x > transform.position.x + 0.01f)
                {
                    transform.localScale = new Vector3(1, 1, 1);
                }
            }

            //Quan arriba pràcticament a la posició para
            if(Vector2.Distance(transform.position, targetPosition) < 0.05f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }
}
