using UnityEngine;
using TMPro;

// Shows the HUD (disguise info, key) and a prompt line near the bottom.
// Other scripts call HudManager.ShowPrompt(...) instead of drawing OnGUI text.
public class HudManager : MonoBehaviour
{
    [SerializeField] private TMP_Text hudText;       // top-left
    [SerializeField] private TMP_Text promptText;    // bottom-centre
    [SerializeField] private DisguiseController disguise;
    [SerializeField] private GameManager gameManager;   // drag GameManager here

    public static HudManager Instance { get; private set; }

    private float messageTimer;
    private string message = "";
    private string prompt = "";
    private bool gameEnded;

    void Awake() { Instance = this; }

    void Start()
    {
        gameManager.OnWin += HideHud;
        gameManager.OnLose += HideHud;
    }

    void OnDestroy()
    {
        gameManager.OnWin -= HideHud;
        gameManager.OnLose -= HideHud;
    }

    private void HideHud()
    {
        gameEnded = true;
        hudText.gameObject.SetActive(false);
        promptText.gameObject.SetActive(false);
    }

    // A prompt that lasts only while the player is near something (call every frame)
    public void ShowPrompt(string text) { prompt = text; }

    // A message that stays for a few seconds (for example "Wrong key")
    public void ShowMessage(string text, float seconds = 3f)
    {
        message = text;
        messageTimer = seconds;
    }

    void LateUpdate()
    {
        if (gameEnded) return;
        // HUD lines
        string hud = "Disguises left: " + disguise.UsesLeft;
        if (disguise.IsDisguised)
            hud += "\nDisguised: " + Mathf.CeilToInt(disguise.TimeRemaining) + "s";
        else if (disguise.CooldownRemaining > 0f)
            hud += "\nCooldown: " + Mathf.CeilToInt(disguise.CooldownRemaining) + "s";
        hud += "\nKey: " + (KeyPickup.Carried != null ? "carrying one" : "none");
        hudText.text = hud;

        // Prompt: a timed message wins over the nearby-object prompt
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            promptText.text = message;
        }
        else
        {
            promptText.text = prompt;
        }
        prompt = "";   // cleared every frame; scripts set it again while the player is near
    }
}