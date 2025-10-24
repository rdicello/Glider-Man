using UnityEngine;

public class Fly : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Make sure the player has the tag "Player"
        {

            GameManager.Instance.canFly = true;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
