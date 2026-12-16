using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PigCounter : MonoBehaviour
{
    public int pigCount = 0;
    public GameObject winScreen;
    public TMP_Text outcomeText;
    public Button tryAgainButton;
    public Button mainMenuButton;
    public float settledTimeToLose = 2f;

    private SlingshotBird bird;
    private float settledTime;
    private bool gameEnded;

    void Awake()
    {
        bird = FindFirstObjectByType<SlingshotBird>();
        if (winScreen != null)
            winScreen.SetActive(false);
    }

    void Update()
    {
        if (gameEnded)
            return;

        pigCount = GameObject.FindGameObjectsWithTag("Pig").Length;

        if (pigCount <= 0)
        {
            EndGame(true);
            return;
        }

        if (bird == null || !bird.HasLaunched)
        {
            settledTime = 0f;
            return;
        }

        if (bird.transform.position.y < -20f)
        {
            EndGame(false);
            return;
        }

        settledTime = bird.IsSettled ? settledTime + Time.deltaTime : 0f;
        if (settledTime >= settledTimeToLose)
            EndGame(false);
    }

    void EndGame(bool won)
    {
        gameEnded = true;
        if (outcomeText != null)
            outcomeText.text = won ? "You Win" : "You Lose";
        if (winScreen != null)
            winScreen.SetActive(true);
        if (tryAgainButton != null)
            tryAgainButton.onClick.AddListener(TryAgain);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1");
    }

    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
