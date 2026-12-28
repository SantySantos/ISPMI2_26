using Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private HPSystemComponent playerHealth;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gameOverSound;

    private void Start()
    {
        panel.SetActive(false);
        playerHealth.OnDeath += Show;
        GameManager.Instance.StartRun(playerHealth.gameObject);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnDeath -= Show;
    }

    private void Show()
    {
        panel.SetActive(true);

        audioSource.volume = AudioManager.AudioInstance.SFXVolume;
        audioSource.clip = gameOverSound;
        audioSource.PlayDelayed(0.5f);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        GameManager.gameState = Enums.GameState.MainMenu;

        if (TimeManager.Instance != null)
            TimeManager.Instance.isGameRunning = false;

        SceneManager.LoadScene(mainMenuScene);
    }
}