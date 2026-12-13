using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Updates the HUD every frame and shows the win/lose screens.
// It only READS data from GameManager and SeekerAI; it never changes game logic.
public class UIManager : MonoBehaviour
{
    [Header("Game references")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SeekerAI seeker;

    [Header("HUD")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private Slider detectionBar;
    [SerializeField] private Image barFill;          // the "Fill" image inside the slider

    [Header("End screens")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        // Subscribe to the events GameManager fires when the game ends
        gameManager.OnWin += ShowWin;
        gameManager.OnLose += ShowLose;
    }

    void OnDestroy()
    {
        // Always unsubscribe so a destroyed UI is not called later
        gameManager.OnWin -= ShowWin;
        gameManager.OnLose -= ShowLose;
    }

    void Update()
    {
        // Timer as minutes:seconds
        int t = Mathf.CeilToInt(gameManager.TimeLeft);
        timerText.text = (t / 60) + ":" + (t % 60).ToString("00");

        if (stateText != null)
            stateText.text = "Seeker: " + seeker.CurrentState;

        // Detection bar: fill amount and colour (green -> yellow -> red)
        float meter = seeker.DetectionMeter;
        detectionBar.value = meter;

        float n = meter / 100f;   // 0 to 1
        barFill.color = n < 0.5f
            ? Color.Lerp(Color.green, Color.yellow, n * 2f)
            : Color.Lerp(Color.yellow, Color.red, (n - 0.5f) * 2f);
    }

    private void ShowWin()
    {
        winPanel.SetActive(true);
        detectionBar.gameObject.SetActive(false);
        if (stateText != null) stateText.gameObject.SetActive(false);
    }

    private void ShowLose()
    {
        losePanel.SetActive(true);
        detectionBar.gameObject.SetActive(false);
        if (stateText != null) stateText.gameObject.SetActive(false);
    }

    // ---- Called by the buttons (set in each Button's OnClick list) ----
    public void OnRestartPressed()
    {
        gameManager.Restart();       // reloads the scene
    }

    public void OnMenuPressed()
    {
        Time.timeScale = 1f;         // un-freeze before leaving
        SceneManager.LoadScene("MainMenu");
    }
}