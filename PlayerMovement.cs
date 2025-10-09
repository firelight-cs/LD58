using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float jumpForce;
    public float maxJumpHoldTime = 0.2f;
    private float jumpTimeCounter;
    private bool isJumping;
    
    public float acceleration = 10f;
    public float maxSpeed = 5f;
    
    public float fallMultiplier = 2f;
    public float fastFallMultiplier = 5f;
    private bool fastFallRequested;

    private float moveInput;
    private Rigidbody2D rb;
    private bool isGrounded;

    public Animator anim;
    // private bool facingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    private void Start()
    {
        //
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isJumping = true;
            jumpTimeCounter = maxJumpHoldTime;
            isGrounded = false;
            if (anim != null) anim.SetBool("isGrounded", false);
        }
        
        if (Input.GetKey(KeyCode.Space) && isJumping)
        {
            if (jumpTimeCounter > 0f)
            {
                // maintain upward velocity while holding
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        // Stop holding jump on release
        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }
        fastFallRequested = Input.GetKey(KeyCode.S);
        
        // if (moveInput > 0 && !facingRight)
        // {
        //     Flip();
        // }
        // else if (moveInput < 0 && facingRight)
        // {
        //     Flip();
        // }
    }

    private void FixedUpdate()
    {
        float targetSpeed = moveInput * maxSpeed;
        float newSpeed = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newSpeed, rb.linearVelocity.y);
        

        float multiplier = fastFallRequested ? fastFallMultiplier : fallMultiplier;
        // Physics2D.gravity.y is negative; this pushes velocity further downwards
        rb.velocity += Vector2.up * Physics2D.gravity.y * (multiplier - 1f) * Time.fixedDeltaTime;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("isGrounded", true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            AudioManager.Instance.Play("Jump");
            anim.SetBool("isGrounded", false);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            AudioManager.Instance.Play("Grounded");
        }
    }

    // private void Flip()
    // {
    //     facingRight = !facingRight;
    //     Vector3 scaler = transform.localScale;
    //     scaler.x *= -1;
    //     transform.localScale = scaler;
    // }

}
