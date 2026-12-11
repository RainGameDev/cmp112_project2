using UnityEngine;

public class Floor : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pig"))
        {
            Destroy(collision.gameObject);
        }
    }
}
