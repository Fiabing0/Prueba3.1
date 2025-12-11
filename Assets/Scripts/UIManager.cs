using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using TMPro; 

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    [Header("HUD Elements")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ammoText;   
    [SerializeField] private Image healthBar;     
    [SerializeField] private TMP_Text healthText; 
    [SerializeField] private GameObject crosshair;

    [Header("Menus")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;

    [Header("Game Over UI")]
    [SerializeField] private TMP_Text gameOverText; 

    [SerializeField] private string menuSceneName = "Menu"; 

    private int score = 0;
    private bool isPaused = false;

    void Start()
    {
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameOverMenu != null) gameOverMenu.SetActive(false);

        if (crosshair != null) crosshair.SetActive(true);

        UpdateScoreUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && gameOverMenu != null && !gameOverMenu.activeSelf)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + score;
        }
    }

    public void UpdateAmmo(int currentAmmo, int reserveAmmo)
    {
        if (ammoText != null)
            ammoText.text = $"{currentAmmo} / {reserveAmmo}";
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (healthBar != null)
            healthBar.fillAmount = currentHealth / maxHealth;

        if (healthText != null)
            healthText.text = $"{Mathf.RoundToInt(currentHealth)}";
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pauseMenu != null) pauseMenu.SetActive(true);
        if (crosshair != null) crosshair.SetActive(false);
        
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (crosshair != null) crosshair.SetActive(true);
        
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowGameOver()
    {
        if (gameOverMenu != null)
        {
            gameOverMenu.SetActive(true);
            if (crosshair != null) crosshair.SetActive(false);

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (gameOverText != null)
            {
                gameOverText.text = "GAME OVER\nPuntuación Final: " + score;
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(menuSceneName); 
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}