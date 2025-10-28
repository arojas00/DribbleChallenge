using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // General player movement stats
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpTime = 0.3f;
    [SerializeField] private float dashingPower = 5f;
    [SerializeField] private float dashingTime = 0.2f;
    [SerializeField] private float dashingCooldown = 1f;
    // [SerializeField] private float dashReturnDuration = 1.5f;
    [SerializeField] private float dashReturnVelocity = 0.3f;

    // Initial Position
    private Vector2 initialPosition = new Vector2(-7.07f, -3.55f);

    // Player body
    [SerializeField] private Rigidbody2D playerBody;

    // Other player variables
    private bool isGrounded = false;
    private bool isJumping = false;
    private bool isDashing = false;
    private bool canJump = true;
    private bool canDash = true;
    private float jumpTimer;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDistance = 0.2f;



    public LogicManager manager;
    public bool playerIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // Evaluates if the player is touching ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundDistance, groundLayer);

        #region JUMP

        // Starts Jump 
        if (canJump && (isGrounded || isDashing) && Input.GetButtonDown("Jump"))
        {
            isJumping = true;
            playerBody.linearVelocity = Vector2.up * jumpForce;
        }

        // If button keeps hold Jump continue
        if (isJumping && Input.GetButton("Jump"))
        {
            if (jumpTimer < jumpTime)
            {
                playerBody.linearVelocity = Vector2.up * jumpForce;
                jumpTimer += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        // Stops jumping when button unpressed
        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false;
            jumpTimer = 0;
        }

        #endregion

        #region SPRINT
        // Sprint
        if (canDash && isGrounded && Input.GetButtonDown("Sprint"))
        {
            StartCoroutine(Dash());
        }
        #endregion
    }

    private void FixedUpdate()
    {
        
    }

    private IEnumerator Dash()
    {
        canDash = false;
        canJump = false;
        isDashing = true;

        //float originalGravity = playerBody.gravityScale;
        Vector2 originalPosition = playerBody.position;
        // playerBody.gravityScale = 0f;

        playerBody.AddForce(new Vector2(transform.localScale.x * dashingPower, 0f)); //= new Vector2(transform.localScale.x * dashingPower, 0f);

        yield return new WaitUntil(() => playerBody.linearVelocity == new Vector2(0f, playerBody.linearVelocityY));

        // playerBody.linearVelocity = Vector2.zero;
        canJump = true;
        

        yield return new WaitForSeconds(0.2f);

        Vector2 startReturnPosition = playerBody.position;
        
        while (playerBody.position.x > originalPosition.x) { 
            float distance = Mathf.Abs(originalPosition.x - playerBody.position.x);
            float tempVelocity = Mathf.Pow(dashReturnVelocity, distance);

            playerBody.linearVelocity = new Vector2(-1 * tempVelocity, playerBody.linearVelocity.y);
            
            yield return null;
        }

        
        playerBody.linearVelocity = new Vector2(0, playerBody.linearVelocity.y);
        playerBody.position = new Vector2(originalPosition.x, playerBody.position.y);
       
        isDashing = false;

        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Defender"))
        {
            manager.gameOver();
            playerIsAlive = false;
        }
    }
}
