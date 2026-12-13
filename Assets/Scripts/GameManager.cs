using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controls the whole game: timer, win, lose and restart.
// It checks the other scripts every frame; nothing else needs to call it.
public class GameManager : MonoBehaviour
{
    // The three states the game can be in
    public enum GameState { Playing, Won, Lost }

    [SerializeField] private float roundTime = 90f;        // seconds the player must survive
    [SerializeField] private SeekerAI seeker;              // drag Seeker here
    [SerializeField] private Transform player;             // drag Player here
    [SerializeField] private Collider safeZone;            // drag SafeZone here (optional)

    public GameState State { get; private set; } = GameState.Playing;
    public float TimeLeft { get; private set; }

    // Other scripts (the UI in Phase 3) can subscribe to these
    public event Action OnWin;
    public event Action OnLose;

    void Awake()
    {
        Time.timeScale = 1f;      // important: restart must un-freeze the game
        TimeLeft = roundTime;
    }

    void Update()
    {
        if (State != GameState.Playing)
        {
            // After the game ends, press R to restart
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            return;
        }


        // 2. Lose: the seeker caught the player
        if (seeker.HasCaughtPlayer)
        {
            EndGame(GameState.Lost);
            return;
        }

        // 3. Win: reached the safe zone, or survived until the timer hit zero
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndGame(GameState.Won);
        }
    }

    // Flat (X and Z only) check: is the player's position inside the safe zone's box?
    private bool PlayerInSafeZone()
    {
        if (safeZone == null) return false;
        Bounds b = safeZone.bounds;
        Vector3 p = player.position;
        return p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z;
    }

    private void EndGame(GameState result)
    {
        State = result;
        Time.timeScale = 0f;                 // freeze everything
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (result == GameState.Won) OnWin?.Invoke();
        else OnLose?.Invoke();
    }

    // Called by the hatch when the real key is used
    public void WinByEscape()
    {
        if (State == GameState.Playing) EndGame(GameState.Won);
    }

    public void Restart()
    {
        // Reloading the scene resets every object and script to its starting state
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}