using UnityEngine;

// Lets the player press E near a Prop to become a copy of it.
// Rules: a disguise lasts a limited time, then there is a cooldown,
// and the player only has a limited number of uses per round.
public class DisguiseController : MonoBehaviour
{
    [SerializeField] private Transform playerModel;       // drag the "Model" child here
    [SerializeField] private float disguiseRange = 3f;
    [SerializeField] private LayerMask propMask;          // set to Prop layer
    [SerializeField] private KeyCode disguiseKey = KeyCode.E;

    [Header("Limits")]
    [SerializeField] private float disguiseDuration = 8f; // seconds you can stay disguised
    [SerializeField] private float cooldown = 5f;         // seconds before you can disguise again
    [SerializeField] private int maxUses = 5;             // disguises allowed per round

    // Other scripts (the seeker, the UI) read these
    public bool IsDisguised { get; private set; }
    public bool IsMoving => playerController != null && playerController.IsMoving;
    public int UsesLeft { get; private set; }
    public float TimeRemaining { get; private set; }      // seconds left on the current disguise
    public float CooldownRemaining { get; private set; }  // seconds until the next disguise

    private PlayerController playerController;
    private GameObject currentDisguise;
    private Transform nearestProp;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        UsesLeft = maxUses;
    }

    void Update()
    {
        // Count down the cooldown
        if (CooldownRemaining > 0f) CooldownRemaining -= Time.deltaTime;

        // Count down the active disguise; when it runs out, force the player back
        if (IsDisguised)
        {
            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f) RemoveDisguise();
        }

        nearestProp = FindNearestProp();

        if (Input.GetKeyDown(disguiseKey))
        {
            if (IsDisguised)
                RemoveDisguise();
            else if (nearestProp != null && UsesLeft > 0 && CooldownRemaining <= 0f)
                ApplyDisguise(nearestProp);
        }

                // Prompt text (shown by HudManager)
        if (HudManager.Instance != null && !IsDisguised && nearestProp != null)
        {
            if (UsesLeft <= 0) HudManager.Instance.ShowPrompt("No disguises left");
            else if (CooldownRemaining > 0f) HudManager.Instance.ShowPrompt("Disguise cooling down...");
            else HudManager.Instance.ShowPrompt("Press E to disguise");
        }
        else if (HudManager.Instance != null && IsDisguised)
        {
            HudManager.Instance.ShowPrompt("Press E to drop the disguise");
        }
    }

    private Transform FindNearestProp()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, disguiseRange, propMask);
        Transform closest = null;
        float bestDist = float.MaxValue;

        foreach (Collider c in hits)
        {
            if (!c.CompareTag("Prop")) continue;
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < bestDist) { bestDist = d; closest = c.transform; }
        }
        return closest;
    }

    private void ApplyDisguise(Transform prop)
    {
        playerModel.gameObject.SetActive(false);

        currentDisguise = Instantiate(prop.gameObject, transform.position, transform.rotation, transform);

        // The copy must not act like a prop or block anything
        foreach (Collider c in currentDisguise.GetComponentsInChildren<Collider>())
            Destroy(c);
        currentDisguise.tag = "Untagged";
        currentDisguise.layer = 0;

        // Sit the copy on the floor using its bounds
        Renderer[] rends = currentDisguise.GetComponentsInChildren<Renderer>();
        if (rends.Length > 0)
        {
            Bounds b = rends[0].bounds;
            foreach (Renderer r in rends) b.Encapsulate(r.bounds);
            float lift = transform.position.y - b.min.y;
            currentDisguise.transform.position += Vector3.up * lift;
        }

        UsesLeft--;
        TimeRemaining = disguiseDuration;
        IsDisguised = true;
    }

    private void RemoveDisguise()
    {
        if (currentDisguise != null) Destroy(currentDisguise);

        playerModel.gameObject.SetActive(true);
        IsDisguised = false;
        CooldownRemaining = cooldown;   // start the cooldown when the disguise ends
    }

}