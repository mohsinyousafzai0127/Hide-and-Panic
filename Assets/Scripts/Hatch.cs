using UnityEngine;

// The cellar hatch in the exit room.
// Press E next to it while holding a key.
// Real key: the game is won. Fake key: it does not fit and the key is lost.
public class Hatch : MonoBehaviour
{
    [SerializeField] private float useRange = 2.5f;
    [SerializeField] private KeyCode useKey = KeyCode.E;
    [SerializeField] private GameManager gameManager;

    private Transform player;
    private string message = "";
    private float messageTimer;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;
        if (Vector3.Distance(player.position, transform.position) > useRange) return;

        if (HudManager.Instance != null)
            HudManager.Instance.ShowPrompt("Press E to use the hatch");

        if (Input.GetKeyDown(useKey))
        {
            if (KeyPickup.Carried == null)
                Say("The hatch is locked. Find a key.");
            else if (KeyPickup.Carried.IsRealKey)
            {
                Say("The key fits! You escape...");
                gameManager.WinByEscape();
            }
            else
            {
                Say("Wrong key. It snaps in the lock.");
                KeyPickup.DropCarried();
            }
        }
    }

    private void Say(string text)
    {
        if (HudManager.Instance != null) HudManager.Instance.ShowMessage(text, 3f);
    }

}