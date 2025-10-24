using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public Transform player; // Drag your player here
    public Vector3 offset;   // Distance from the player

    void LateUpdate()
    {
        transform.position = player.position + offset;
    }
}
