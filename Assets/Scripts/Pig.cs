using UnityEngine;

public class Pig : MonoBehaviour
{
    public GameObject deathEffect;
    public SoundPlayer soundPlayer;
    public GameObject audioPlayerPrefab;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Player"))
        {
            if (deathEffect != null)
            {
                Instantiate(deathEffect, transform.position, Quaternion.identity);
            }

            GameObject audioPlayer = Instantiate(
                audioPlayerPrefab,
                transform.position,
                Quaternion.identity
            );
            audioPlayer.GetComponent<AudioSource>().clip = soundPlayer.GetRandomClip();
            audioPlayer.GetComponent<AudioSource>().Play();

            Destroy(gameObject);
        }
    }
}
