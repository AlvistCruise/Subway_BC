using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    
    public TextMeshProUGUI gameOverText;
    private bool isGameOver = false;
    public void TriggerGameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        if (gameOverText != null)
        {

            gameOverText.gameObject.SetActive(true);
        }

        Time.timeScale = 0f;
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }
}