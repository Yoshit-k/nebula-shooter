using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Get the AudioSource component attached to this potion
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collider.gameObject.GetComponent<Health>();

            if (playerHealth != null)
            {
                if (playerHealth.currentLives < playerHealth.maximumLives)
                {
                    playerHealth.currentLives += 1;
                }

                // Notify spawner
                PotionSpawner spawner = FindObjectOfType<PotionSpawner>();
                if (spawner != null)
                {
                    spawner.PotionCollected();
                }

                if (audioSource != null && audioSource.clip != null)
                {
                    audioSource.Play();
                }

                if (GetComponent<SpriteRenderer>() != null)
                    GetComponent<SpriteRenderer>().enabled = false;

                if (GetComponent<Collider2D>() != null)
                    GetComponent<Collider2D>().enabled = false;

                Destroy(gameObject, audioSource.clip.length);
            }
        }
    }
}
