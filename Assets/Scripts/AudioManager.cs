using UnityEngine;

// Footsteps, chase music while chasing, and a sound when the game ends.
public class AudioManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private DisguiseController disguise;
    [SerializeField] private SeekerAI seeker;
    [SerializeField] private GameManager gameManager;      // drag GameManager here

    [Header("Clips")]
    [SerializeField] private AudioClip footstepClip;       // SFX_Footsteps
    [SerializeField] private AudioClip chaseLoopClip;      // Music_Chase
    [SerializeField] private AudioClip caughtClip;         // SFX_ChaseSting (the scream)
    [SerializeField] private AudioClip winClip;            // optional, can stay empty

    [Header("Footsteps")]
    [SerializeField] private float walkVolume = 0.25f;
    [SerializeField] private float runVolume = 0.8f;
    [SerializeField] private float walkPitch = 1.8f;
    [SerializeField] private float runPitch = 2.6f;

    [Header("Chase music")]
    [SerializeField] private float chaseVolume = 0.6f;
    [SerializeField] private float fadeSpeed = 1.5f;

    private AudioSource footstepSource;
    private AudioSource chaseSource;
    private AudioSource sfxSource;
    private bool gameEnded;

    void Awake()
    {
        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.clip = footstepClip;
        footstepSource.loop = true;
        footstepSource.spatialBlend = 0f;

        chaseSource = gameObject.AddComponent<AudioSource>();
        chaseSource.clip = chaseLoopClip;
        chaseSource.loop = true;
        chaseSource.volume = 0f;
        chaseSource.spatialBlend = 0f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
    }

    void Start()
    {
        gameManager.OnLose += OnLose;
        gameManager.OnWin += OnWin;
    }

    void OnDestroy()
    {
        gameManager.OnLose -= OnLose;
        gameManager.OnWin -= OnWin;
    }

    private void OnLose()
    {
        gameEnded = true;
        StopAllLoops();
        if (caughtClip != null) sfxSource.PlayOneShot(caughtClip, 0.9f);
    }

    private void OnWin()
    {
        gameEnded = true;
        StopAllLoops();
        if (winClip != null) sfxSource.PlayOneShot(winClip, 0.8f);
    }

    private void StopAllLoops()
    {
        footstepSource.Stop();
        chaseSource.Stop();
        chaseSource.volume = 0f;
    }

    void Update()
    {
        if (gameEnded) return;     // nothing else plays after win or lose
        UpdateFootsteps();
        UpdateChaseMusic();
    }

    private void UpdateFootsteps()
    {
        bool walking = player.IsMoving && !disguise.IsDisguised;

        if (walking)
        {
            footstepSource.volume = player.IsSprinting ? runVolume : walkVolume;
            footstepSource.pitch = player.IsSprinting ? runPitch : walkPitch;
            if (!footstepSource.isPlaying) footstepSource.Play();
        }
        else if (footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    private void UpdateChaseMusic()
    {
        bool chasing = seeker.CurrentState == SeekerAI.State.Chase && !seeker.HasCaughtPlayer;
        float target = chasing ? chaseVolume : 0f;

        // unscaledDeltaTime keeps working even if the game is frozen
        chaseSource.volume = Mathf.MoveTowards(chaseSource.volume, target, fadeSpeed * Time.unscaledDeltaTime);

        if (chasing && !chaseSource.isPlaying) chaseSource.Play();
        if (!chasing && chaseSource.isPlaying && chaseSource.volume <= 0.01f) chaseSource.Stop();
    }
}