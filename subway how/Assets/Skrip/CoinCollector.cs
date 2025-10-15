using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    public AudioClip coinSound;
    private AudioSource audioSource;
    public int score = 0;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateScoreText();
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Coin"))
        {
            score += 1;
            Destroy(other.gameObject);
            UpdateScoreText();
            PlayCoinSound();
        }
    }
    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
    void PlayCoinSound()
    {
        if (coinSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
    }
}