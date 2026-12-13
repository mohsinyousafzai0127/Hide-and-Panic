using UnityEngine;

// A key lying in a room. Press E near it to pick it up.
// Only ONE key in the house is the real one (isRealKey).
public class KeyPickup : MonoBehaviour
{
    [SerializeField] private bool isRealKey = false;     // tick this on exactly one key
    [SerializeField] private float pickupRange = 2f;
    [SerializeField] private KeyCode pickupKey = KeyCode.E;

    // The key the player is carrying right now (shared by all keys and the hatch)
    public static KeyPickup Carried { get; private set; }

    public bool IsRealKey => isRealKey;

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // Reset between restarts (static values survive a scene reload)
        Carried = null;
    }

    void Update()
    {
        if (player == null || !gameObject.activeSelf) return;

        float dist = Vector3.Distance(player.position, transform.position);
        if (dist <= pickupRange && HudManager.Instance != null)
            HudManager.Instance.ShowPrompt("Press E to pick up the key");

        if (dist <= pickupRange && Input.GetKeyDown(pickupKey))
        {
            Carried = this;
            gameObject.SetActive(false);
            Debug.Log("Picked up a key. Real? " + isRealKey);
        }
    }

    // Called by the hatch when a wrong key is used
    public static void DropCarried()
    {
        Carried = null;
    }

}