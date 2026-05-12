using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float walkSpeed  = 3f;
    [SerializeField] float runSpeed   = 7f;
    [SerializeField] float turnSpeed  = 600f;
    [SerializeField] KeyCode runKey   = KeyCode.LeftShift;

    [Header("Jump")]
    [SerializeField] float  jumpHeight  = 1.2f;
    [SerializeField] string jumpButton  = "Jump";

    [Header("Camera")]
    [SerializeField] Transform cameraTransform;

    [Header("Animator Parameters")]
    [SerializeField] string vertParam  = "Vert";
    [SerializeField] string stateParam = "State";
    [SerializeField] float  animDamp   = 0.08f;

    [Header("Poo")]
    [SerializeField] ParticleSystem pooParticle;
    [SerializeField] AudioClip pooSound;
    [SerializeField] GameObject pooPrefab;
    [SerializeField] Transform pooSpawnPoint;

    [Header("Puke")]
    [SerializeField] ParticleSystem pukeParticle;
    [SerializeField] AudioClip pukeSound;
    [SerializeField] GameObject pukePrefab;
    [SerializeField] Transform pukeSpawnPoint;

    [Header("Shared Ability Settings")]
    [SerializeField] float abilityCooldown = 0.5f;

    [Header("Limits")]
    [SerializeField] int maxPoos  = 10;
    [SerializeField] int maxPukes = 10;

    CharacterController cc;
    Animator            anim;
    AudioSource         audioSource;

    float verticalVelocity;
    float nextPooTime;
    float nextPukeTime;
    int   pooCount;
    int   pukeCount;

    bool controlsLocked;


    // ─────────────────────────────────────────────────────────────────────────

    void Awake()
    {
        cc          = GetComponent<CharacterController>();
        anim        = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        // Disable Play On Awake in code — particles only fire on click
        StopParticle(pooParticle);
        StopParticle(pukeParticle);
    }

    void Update()
    {
        if (controlsLocked) return;


        // ── Input ─────────────────────────────────────────────────────────────
        float h       = Input.GetAxisRaw("Horizontal");
        float v       = Input.GetAxisRaw("Vertical");
        bool  running = Input.GetKey(runKey);
        bool  jump    = Input.GetButtonDown(jumpButton);

        if (Input.GetMouseButtonDown(0)) TryPoo();
        if (Input.GetMouseButtonDown(1)) TryPuke();

        // ── Camera-relative movement ──────────────────────────────────────────
        Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 camRight   = Vector3.ProjectOnPlane(cameraTransform.right,   Vector3.up).normalized;
        Vector3 moveDir    = camForward * v + camRight * h;

        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        // ── Rotation ──────────────────────────────────────────────────────────
        if (moveDir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(moveDir),
                turnSpeed * Time.deltaTime);
        }

        // ── Gravity + Jump ────────────────────────────────────────────────────
        if (cc.isGrounded)
        {
            verticalVelocity = -2f;
            if (jump)
                verticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * jumpHeight);
        }
        else
        {
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }

        // ── Apply movement ────────────────────────────────────────────────────
        float   speed        = running ? runSpeed : walkSpeed;
        Vector3 displacement = moveDir * speed + Vector3.up * verticalVelocity;
        cc.Move(displacement * Time.deltaTime);

        // ── Animator ──────────────────────────────────────────────────────────
        anim.SetFloat(vertParam,  moveDir.magnitude,  animDamp, Time.deltaTime);
        anim.SetFloat(stateParam, running ? 1f : 0f,  animDamp, Time.deltaTime);
    }

    // ── POO ───────────────────────────────────────────────────────────────────

    void TryPoo()
    {
        if (controlsLocked) return;
        if (GameManager.Instance.Remaining <= 0f) { controlsLocked = true; return; }
        if (GameManager.Instance.IsGameOver) { controlsLocked = true; return; }
        if (Time.time < nextPooTime) return;
        nextPooTime = Time.time + abilityCooldown;
        pooCount++;
        Debug.Log("POO COUNT: " + pooCount);

        PlayParticle(pooParticle);
        PlaySound(pooSound);
        SpawnObject(pooPrefab, pooSpawnPoint);
        CheckLimits();
    }

    // ── PUKE ──────────────────────────────────────────────────────────────────

    void TryPuke()
    {
        if (controlsLocked) return;
        if (GameManager.Instance.Remaining <= 0f) { controlsLocked = true; return; }
        if (GameManager.Instance.IsGameOver) { controlsLocked = true; return; }
        if (Time.time < nextPukeTime) return;
        nextPukeTime = Time.time + abilityCooldown;
        pukeCount++;
        Debug.Log("PUKE COUNT: " + pukeCount);

        PlayParticle(pukeParticle);
        PlaySound(pukeSound);
        SpawnObject(pukePrefab, pukeSpawnPoint);
        CheckLimits();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    void SpawnObject(GameObject prefab, Transform spawnPoint)
    {
        if (prefab == null || spawnPoint == null) return;
        GameObject obj = Instantiate(prefab, spawnPoint.position, Quaternion.Euler(-90f, 0f, 0f));

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null) rb.sleepThreshold = 0f;

        Collider[] playerColliders = GetComponentsInChildren<Collider>();
        Collider[] objColliders = obj.GetComponentsInChildren<Collider>();

        foreach (Collider pc in playerColliders)
            foreach (Collider oc in objColliders)
                Physics.IgnoreCollision(pc, oc);
    }

    void PlayParticle(ParticleSystem ps)
    {
        if (ps == null) return;
        ps.Clear();
        ps.Play();
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip);
    }

    void StopParticle(ParticleSystem ps)
    {
        if (ps == null) return;
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    // ── Limit check ───────────────────────────────────────────────────────────

    void CheckLimits()
    {
        if (pooCount >= maxPoos)
        {
            controlsLocked = true;
            GameManager.Instance.TriggerGameOver("Poo");
        }
        else if (pukeCount >= maxPukes)
        {
            controlsLocked = true;
            GameManager.Instance.TriggerGameOver("Puke");
        }
    }

    // ── IK ────────────────────────────────────────────────────────────────────

    void OnAnimatorIK(int layerIndex)
    {
        if (cameraTransform == null) return;
        anim.SetLookAtPosition(transform.position + cameraTransform.forward * 10f);
        anim.SetLookAtWeight(1f, 0.3f, 0.7f, 1f);
    }

    // ── Public access (for UI etc.) ───────────────────────────────────────────

    public int PooCount  => pooCount;
    public int PukeCount => pukeCount;
}
