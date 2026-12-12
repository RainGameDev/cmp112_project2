using UnityEngine;

public class Wall : MonoBehaviour
{
    public GameObject breakEffect;
    public SoundPlayer soundPlayer;
    public GameObject audioPlayerPrefab;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (
            collision.gameObject.CompareTag("Player")
            || gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude > 2f
        )
        {
            if (breakEffect != null)
            {
                Instantiate(breakEffect, transform.position, Quaternion.identity);
            }

            GameObject audioPlayer = Instantiate(
                audioPlayerPrefab,
                transform.position,
                Quaternion.identity
            );
            audioPlayer.GetComponent<AudioSource>().clip = soundPlayer.GetRandomClip();
            audioPlayer.GetComponent<AudioSource>().Play();

            Destroy(gameObject);

            Destroy(this.gameObject);
        }
    }
}
