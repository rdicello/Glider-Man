using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float minX = 0f;

    [Header("Flying")]
    [SerializeField] private float boostAmount = 10f;
    [SerializeField] private float normalGravity = 1f;
    [SerializeField] private float flyingGravity = 0.3f;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;

    [Header("Audio")]
    [SerializeField] private AudioSource walkAudio;
    [SerializeField] private AudioSource flyAudio;

    [Header("Respawn")]
    public Transform spawnPoint;

    private Rigidbody2D rb;
    private Animator animator;
    private float moveInput;
    private string currentAnim = "Idle";

    private float airTime = 0f;

    private bool hasBoosted = false; // new flag

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Start flying if allowed
        if (Input.GetKeyDown(jumpKey) && GameManager.Instance.canFly)
        {
            GameManager.Instance.CurrentState = GameManager.State.Flying;
            GameManager.Instance.canFly = false;

            Vector2 boostDir = new Vector2(moveInput, 1).normalized;
            rb.AddForce(boostDir * boostAmount, ForceMode2D.Impulse);
            hasBoosted = true; // mark boost used
        }

        // Prevent second boost
        if (Input.GetKeyDown(jumpKey) && GameManager.Instance.isFlying() && !hasBoosted)
        {
            Vector2 boostDir = new Vector2(moveInput, 1).normalized;
            rb.AddForce(boostDir * boostAmount, ForceMode2D.Impulse);
            hasBoosted = true;
        }

        // Track air time
        if (GameManager.Instance.isFlying())
            airTime += Time.deltaTime;

        UpdateAnimation();
        UpdateAudio();
        AdjustGravity();
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.isFlying())
        {
            float deltaX = moveInput * speed * Time.fixedDeltaTime;
            float newX = Mathf.Max(rb.position.x + deltaX, minX);
            rb.linearVelocity = new Vector2((newX - rb.position.x) / Time.fixedDeltaTime, rb.linearVelocity.y);
        }

        if (moveInput != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = moveInput > 0 ? 1 : -1;
            transform.localScale = scale;
        }
    }

    #region Gravity
    private void AdjustGravity()
    {
        float targetGravity = GameManager.Instance.isFlying() ? flyingGravity : normalGravity;
        rb.gravityScale = Mathf.Lerp(rb.gravityScale, targetGravity, Time.deltaTime * 5f);
    }
    #endregion

    #region Animation
    private void UpdateAnimation()
    {
        if (currentAnim == "Dead") return;

        if (GameManager.Instance.isFlying())
            PlayAnim("Fly");
        else if (moveInput != 0)
            PlayAnim("Walk");
        else
            PlayAnim("Idle");
    }

    private void PlayAnim(string anim)
    {
        if (currentAnim == anim) return;
        animator.Play(anim, 0);
        currentAnim = anim;
    }
    #endregion

    #region Audio
    private void UpdateAudio()
    {
        if (currentAnim == "Walk")
        {
            if (!walkAudio.isPlaying)
            {
                flyAudio.Stop();
                walkAudio.Play();
            }
        }
        else if (currentAnim == "Fly")
        {
            if (!flyAudio.isPlaying)
            {
                walkAudio.Stop();
                flyAudio.Play();
            }
        }
        else
        {
            walkAudio.Stop();
            flyAudio.Stop();
        }
    }
    #endregion

    #region Triggers & Collisions
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FlyZone"))
            GameManager.Instance.canFly = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Player lands → reset flying and boost
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (GameManager.Instance.isFlying())
            {
                StartCoroutine(DieAndRespawn());
            }
            else
            {
                hasBoosted = false; // reset boost when landing normally
            }
        }
    }
    #endregion

    #region Death & Respawn
    private IEnumerator DieAndRespawn()
    {
        rb.linearVelocity = Vector2.zero;
        PlayAnim("Dead");

        GameManager.Instance.AddScoreFromAirTime();
        airTime = 0f;

        yield return new WaitForSecondsRealtime(1f);

        transform.position = spawnPoint.position;
        rb.linearVelocity = Vector2.zero;
        PlayAnim("Idle");

        hasBoosted = false; // reset boost for next flight
        GameManager.Instance.CurrentState = GameManager.State.Playing;
        GameManager.Instance.canFly = false;
    }
    #endregion
}
