using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public AudioClip coinSound;
    private AudioSource audioSource;
    public GameOverUI gameOverUI;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    void PlayDeathSound()
    {
        if (coinSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Player collided with obstacle!");
            PlayDeathSound();
            gameOverUI.TriggerGameOver();
        }
    }
}