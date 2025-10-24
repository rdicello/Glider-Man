using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Drag your player here
    [SerializeField] private Vector3 offset;   // Distance from the player
    [SerializeField] private float damping = 0.3f;
    [SerializeField] private float minX;
    private Vector3 vel = Vector3.zero;
    void FixedUpdate()
    {

        Vector3 targetPosition = target.position + offset;

        targetPosition.x = Mathf.Max(targetPosition.x, minX);

        targetPosition.z = transform.position.z;
        if (GameManager.Instance.isFlying())
        {
            damping = 0.0f;
        }
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, damping);

    }
}
