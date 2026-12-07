
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Camera Target")]
    public Transform target;

    [Header("Camera Follow")]
    public float smoothSpeed = 5f;
    public Vector2 offset = new Vector2(0f, 1f);

    [Header("Camera Bounds")]
    public Vector2 minBounds = new Vector2(-20f, -5f);
    public Vector2 maxBounds = new Vector2(20f, 13f);

    private float cameraZ;

    void Start()
    {
        cameraZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            cameraZ
        );

        float clampedX = Mathf.Clamp(
            desiredPosition.x,
            minBounds.x,
            maxBounds.x
        );

        float clampedY = Mathf.Clamp(
            desiredPosition.y,
            minBounds.y,
            maxBounds.y
        );

        Vector3 finalPosition = new Vector3(
            clampedX,
            clampedY,
            cameraZ
        );

        transform.position = Vector3.Lerp(
            transform.position,
            finalPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
