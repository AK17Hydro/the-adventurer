using UnityEngine;

public class PlayerMouvement : MonoBehaviour
{
    public float PlayerSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer SR;
    public float dashpower = 3f;
    public float dashTime = 0.2f;
    public float dashCooldown = 1f;

    private float dashTimer;
    private float cooldownTimer;
    private Vector2 moveInput;
    private Vector2 dashDir;

    void Update()
    {
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawY = Input.GetAxisRaw("Vertical");

        // Normalized so diagonal speed equals straight speed
        moveInput = new Vector2(rawX, rawY).normalized;

        // Raw -1, 0, 1 for exact Blend Tree positions
        animator.SetFloat("Xinput", rawX);
        animator.SetFloat("Yinput", rawY);

        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        if (Input.GetButtonDown("Jump") && cooldownTimer <= 0 && moveInput != Vector2.zero)
        {
            dashDir = moveInput; // Lock direction for the full dash
            animator.SetTrigger("Space");
            dashTimer = dashTime;
            cooldownTimer = dashCooldown;
        }

        // Only flip sprite when not mid-dash
        if (dashTimer <= 0)
        {
            if (rawX < 0) SR.flipX = true;
            else if (rawX > 0) SR.flipX = false;
        }
    }

    void FixedUpdate()
    {
        if (dashTimer > 0)
        {
            rb.linearVelocity = dashDir * PlayerSpeed * dashpower;
            dashTimer -= Time.fixedDeltaTime;
        }
        else
        {
            rb.linearVelocity = moveInput * PlayerSpeed;
        }
    }
}