using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    public static bool gameOver;
    public GameObject gameOverPanel;

    public static bool isGameStarted;
    public GameObject startingText;
    public GameObject newRecordPanel;

    public static int score;
    public Text scoreText;
    public TextMeshProUGUI gemsText;
    public TextMeshProUGUI newRecordText;

    public static bool isGamePaused;
    public GameObject[] characterPrefabs;

    private AdManager adManager;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        int index = PlayerPrefs.GetInt("SelectedCharacter");
        GameObject go = Instantiate(characterPrefabs[index], transform.position, Quaternion.identity);
        playerHealth = go.GetComponent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.OnDeath += HandlePlayerDeath;

        adManager = FindObjectOfType<AdManager>();
    }

    void Start()
    {
        score = 0;
        Time.timeScale = 1;
        gameOver = isGameStarted = isGamePaused = false;

        adManager.RequestBanner();
        adManager.RequestInterstitial();
        adManager.RequestRewardBasedVideo();
    }

    void Update()
    {
        // UI updates
        gemsText.text = PlayerPrefs.GetInt("TotalGems", 0).ToString();
        scoreText.text = score.ToString();

        // Start Game
        if (SwipeManager.tap && !isGameStarted)
        {
            isGameStarted = true;
            Destroy(startingText);
        }

        // Game Over check (if HP = 0)
        if (gameOver)
        {
            Time.timeScale = 0;
            if (score > PlayerPrefs.GetInt("HighScore", 0))
            {
                newRecordPanel.SetActive(true);
                newRecordText.text = "New \nRecord\n" + score;
                PlayerPrefs.SetInt("HighScore", score);
            }
            else
            {
                int i = Random.Range(0, 6);
                if (i == 0)
                    adManager.ShowInterstitial();
                else if (i == 3)
                    adManager.ShowRewardBasedVideo();
            }

            gameOverPanel.SetActive(true);
        }
    }

    private void HandlePlayerDeath()
    {
        gameOver = true;
        Debug.Log("[PlayerManager] Game Over triggered by PlayerHealth");
    }
}