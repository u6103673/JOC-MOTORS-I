using UnityEngine;
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public float smoothSpeed = 6f;
    public Vector2 offset = Vector2.zero;

    [Header("Defined Space Bounds (World Space)")]
    public bool useBounds = true;
    public Vector2 minBounds = new Vector2(-10f,-5f);
    public Vector2 maxBounds = new Vector2(10f, 5f);

    private Camera cam;
    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if(target == null)
        {
            return;
        }

        float targetX = target.position.x + offset.x;
        float targetY = target.position.y + offset.y;

        if (useBounds && cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            float minX = minBounds.x + halfWidth;
            float maxX = maxBounds.x - halfWidth;

            float minY = minBounds.y + halfHeight;
            float maxY = maxBounds.y - halfHeight;

            //En el cas de que l'espai sigui més estret o baix que la vista de la càmera, el centrem
            targetX = (minX > maxX) ? (minBounds.x + maxBounds.x) * 0.5f : Mathf.Clamp(targetX, minX, maxX);
            targetY = (minY > maxY) ? (minBounds.y + maxBounds.y) * 0.5f : Mathf.Clamp(targetY, minY, maxY);
        }

        Vector3 desiredPosition = new Vector3(targetX, targetY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        if (!useBounds)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minBounds.x + maxBounds.x) * 0.5f, (minBounds.y + maxBounds.y) * 0.5f, 0f);
        Vector3 size = new Vector3(Mathf.Abs(maxBounds.x - minBounds.x), Mathf.Abs(maxBounds.y - minBounds.y), 0.1f);
        Gizmos.DrawWireCube(center, size);
    }
}
