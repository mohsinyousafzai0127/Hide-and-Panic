using UnityEngine;
using UnityEngine.AI;

// The seeker's brain: a state machine with a vision check and a detection meter.
// States: Patrol -> (sees player) -> Chase -> (loses player) -> Investigate -> Return -> Patrol
[RequireComponent(typeof(NavMeshAgent))]
public class SeekerAI : MonoBehaviour
{
    // Every state the seeker can be in. Only one is active at a time.
    public enum State { Patrol, Investigate, Chase, Return }

    [Header("References")]
    [SerializeField] private WaypointPath path;        // drag WaypointPath here
    [SerializeField] private Transform player;         // drag Player here
    [SerializeField] private Transform eye;            // an empty child of Seeker at head height
    [SerializeField] private Animator animator;   // drag Seeker > Model here

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float waitTime = 2f;      // pause at each waypoint

    [Header("Vision")]
    [SerializeField] private float viewDistance = 12f;
    [SerializeField] private float viewAngle = 90f;    // total angle of the cone
    [SerializeField] private LayerMask obstacleMask;   // set to Obstacle (walls block sight)
    [SerializeField] private float closeSenseRadius = 3f;     // inside this, the seeker notices you even from the side/behind
    [SerializeField] private float disguiseNoticeRadius = 2.5f; // inside this, a still disguised player is suspicious
    [SerializeField] private float sweepAngle = 40f;   // how far his head turns left and right
    [SerializeField] private float sweepSpeed = 1.2f;  // how fast it turns
    [SerializeField] private float huntChance = 0.35f; // chance he checks the room you are in  

    [Header("Detection")]
    [SerializeField] private float fillRate = 40f;     // meter points per second when seen
    [SerializeField] private float drainRate = 20f;    // meter points per second when not seen
    [SerializeField] private float investigateAt = 40f;// meter value that triggers Investigate
    [SerializeField] private float chaseAt = 100f;     // meter value that triggers Chase

    [Header("Catch / Search")]
    [SerializeField] private float catchDistance = 1.2f;
    [SerializeField] private float lookAroundTime = 4f;
    [SerializeField] private float loseSightTime = 3f; // seconds of not seeing before giving up the chase

    [Header("Hearing")]
    [SerializeField] private float hearingRadius = 10f;   // how far sprinting can be heard

    public State CurrentState { get; private set; } = State.Patrol;
    public float DetectionMeter { get; private set; }  // 0 to 100, UI reads this
    public bool HasCaughtPlayer { get; private set; }

    private NavMeshAgent agent;
    private PlayerController playerController;
    private DisguiseController disguise;

    private int waypointIndex = 0;
    private float waitTimer;
    private bool waiting;
    private Vector3 lastKnownPosition;
    private float lookTimer;
    private float lostSightTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        playerController = player.GetComponent<PlayerController>();
        disguise = player.GetComponent<DisguiseController>();
        if (eye == null) eye = transform; // fallback
    }

    void Start()
    {
        EnterState(State.Patrol);
    }

    void Update()
    {
        if (!agent.isOnNavMesh) return;
        if (HasCaughtPlayer) { animator?.SetFloat("Speed", 0f); return; }
        UpdateAnimator();

        // 1. Sense: can we see the player, and how visible are they (0 to 1)?
        bool canSee = CanSeePlayer(out float visibility);

        bool heard = HearsPlayer();
        if (heard && !canSee)
        {
            // Heard but not seen: the meter rises slowly, enough to trigger Investigate
            DetectionMeter = Mathf.Min(100f, DetectionMeter + fillRate * 0.5f * Time.deltaTime);
            if (CurrentState == State.Patrol || CurrentState == State.Return)
            {
                if (DetectionMeter >= investigateAt) EnterState(State.Investigate);
            }
        }

        // 2. Update the detection meter
        UpdateMeter(canSee, visibility);

        // 3. Do the behaviour of the current state
        switch (CurrentState)
        {
            case State.Patrol:      DoPatrol(canSee);      break;
            case State.Investigate: DoInvestigate(canSee); break;
            case State.Chase:       DoChase(canSee);       break;
            case State.Return:      DoReturn(canSee);      break;
        }
    }

    // Sends the seeker's current speed and "looking" flag to the Animator
    private void UpdateAnimator()
    {
        if (animator == null) return;

        // agent.velocity.magnitude = how fast the seeker is really moving (m/s)
        animator.SetFloat("Speed", agent.velocity.magnitude);

        // LookAround plays while investigating and standing at the last known spot
        bool looking = CurrentState == State.Investigate
                       && !agent.pathPending
                       && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
        animator.SetBool("Looking", looking);
    }

    // ---------- SENSING ----------

    // Vision check: distance, then angle (dot product), then line of sight (raycast).
    private bool CanSeePlayer(out float visibility)
    {
        visibility = 0f;
        Vector3 center = player.position + Vector3.up * 1f;
        Vector3 toPlayer = center - eye.position;
        float dist = toPlayer.magnitude;

        // a) too far away?
        if (dist > viewDistance) return false;

        // b) angle check. The cone sweeps left and right, so he is not looking
        //    straight ahead all the time. Very close players are noticed anyway.
        float sweep = Mathf.Sin(Time.time * sweepSpeed) * sweepAngle;
        Vector3 lookDir = Quaternion.Euler(0f, sweep, 0f) * transform.forward;
        float angle = Vector3.Angle(lookDir, toPlayer);
        if (angle > viewAngle * 0.5f && dist > closeSenseRadius) return false;

        // c) line of sight to the head, chest or feet: any one is enough
        bool visible = false;
        float[] heights = { 1.6f, 1.0f, 0.2f };
        foreach (float h in heights)
        {
            Vector3 point = player.position + Vector3.up * h;
            Vector3 dir = point - eye.position;
            if (!Physics.Raycast(eye.position, dir.normalized, dir.magnitude, obstacleMask))
            {
                visible = true;
                break;
            }
        }
        if (!visible) return false;

        // How visible? Closer = more visible.
        visibility = Mathf.Max(1f - (dist / viewDistance), 0.25f);

        if (disguise != null && disguise.IsDisguised)
        {
            if (playerController.IsMoving) visibility *= 1.0f;
            else if (dist <= disguiseNoticeRadius) visibility *= 0.35f;
            else visibility *= 0.05f;
        }
        else if (playerController.IsMoving)
        {
            visibility *= playerController.IsSprinting ? 1.6f : 1.4f;   // walking is now risky too
        }
        else
        {
            visibility *= 0.8f;
        }
        return true;
    }

    // Picks the next waypoint at random. Sometimes he heads for the waypoint nearest
    // to the player (a "hunch"), but never when the player is disguised.
    private int PickNextWaypoint()
    {
        bool hidden = disguise != null && disguise.IsDisguised;

        if (!hidden && Random.value < huntChance)
        {
            int best = waypointIndex;
            float bestDist = float.MaxValue;
            for (int i = 0; i < path.Count; i++)
            {
                if (i == waypointIndex) continue;
                float d = Vector3.Distance(path.GetPoint(i).position, player.position);
                if (d < bestDist) { bestDist = d; best = i; }
            }
            return best;
        }

        int next = waypointIndex;
        while (next == waypointIndex && path.Count > 1)
            next = Random.Range(0, path.Count);
        return next;
    }

    private void UpdateMeter(bool canSee, float visibility)
    {
        if (canSee)
            DetectionMeter += fillRate * visibility * 2f * Time.deltaTime;
        else
            DetectionMeter -= drainRate * Time.deltaTime;

        DetectionMeter = Mathf.Clamp(DetectionMeter, 0f, 100f);
    }

    // Hearing: if the player sprints within the radius, the seeker notices the noise.
    // It raises the detection meter a little and remembers where the noise came from.
    private bool HearsPlayer()
    {
        if (!playerController.IsSprinting) return false;
        if (disguise != null && disguise.IsDisguised) return false;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > hearingRadius) return false;

        lastKnownPosition = player.position;
        return true;
    }

    // ---------- STATES ----------

    // Called once whenever the state changes (set up speed and destination)
    private void EnterState(State newState)
    {
        CurrentState = newState;
        waiting = false;

        switch (newState)
        {
            case State.Patrol:
                agent.speed = patrolSpeed;
                agent.SetDestination(path.GetPoint(waypointIndex).position);
                break;
            case State.Investigate:
                agent.speed = patrolSpeed;
                agent.SetDestination(lastKnownPosition);
                lookTimer = 0f;
                break;
            case State.Chase:
                agent.speed = chaseSpeed;
                lostSightTimer = 0f;
                break;
            case State.Return:
                agent.speed = patrolSpeed;
                agent.SetDestination(path.GetPoint(waypointIndex).position);
                break;
        }
    }

    private void DoPatrol(bool canSee)
    {
        // Seen enough? Start chasing. Noticed something? Go and check.
        if (DetectionMeter >= chaseAt) { lastKnownPosition = player.position; EnterState(State.Chase); return; }
        if (canSee && DetectionMeter >= investigateAt) { lastKnownPosition = player.position; EnterState(State.Investigate); return; }

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                waypointIndex = PickNextWaypoint();
                agent.SetDestination(path.GetPoint(waypointIndex).position);
            }
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    private void DoInvestigate(bool canSee)
    {
        if (DetectionMeter >= chaseAt) { EnterState(State.Chase); return; }
        if (canSee) lastKnownPosition = player.position;

        // Walk to the last known position, then stand and look around
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            lookTimer += Time.deltaTime;
            transform.Rotate(0f, 90f * Time.deltaTime, 0f);   // spin slowly = "looking around"

            if (lookTimer >= lookAroundTime)
                EnterState(State.Return);
        }
    }

    private void DoChase(bool canSee)
    {
        agent.SetDestination(player.position);

        if (canSee)
        {
            lostSightTimer = 0f;
            lastKnownPosition = player.position;
        }
        else
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= loseSightTime)
            {
                EnterState(State.Investigate);   // lost them: go to where they were last seen
                return;
            }
        }

        // Caught?
        if (Vector3.Distance(transform.position, player.position) <= catchDistance)
        {
            HasCaughtPlayer = true;
            agent.ResetPath();
            Debug.Log("PLAYER CAUGHT");   // GameManager will handle this in Phase 2d
        }
    }

    private void DoReturn(bool canSee)
    {
        // Noticed the player again on the way back?
        if (canSee && DetectionMeter >= investigateAt)
        {
            lastKnownPosition = player.position;
            EnterState(State.Investigate);
            return;
        }

        // Back at the waypoint? Resume patrol.
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            EnterState(State.Patrol);
    }

    // ---------- DEBUG DRAWING ----------

    // Draws the vision cone in the Scene view (select the Seeker to see it)
    void OnDrawGizmosSelected()
    {
        Transform origin = eye != null ? eye : transform;
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.DrawLine(origin.position, origin.position + left * viewDistance);
        Gizmos.DrawLine(origin.position, origin.position + right * viewDistance);
        Gizmos.DrawWireSphere(origin.position, 0.2f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, closeSenseRadius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
    }
}