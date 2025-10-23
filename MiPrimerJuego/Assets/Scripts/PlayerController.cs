using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpSpeed = 100;
    public float moveXSpeed = 2;
    public Rigidbody2D playerBody;
    public bool isTouchingGrass;
    public Transform groundCheck;
    public LayerMask groundLayer;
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

        isTouchingGrass = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space) && isTouchingGrass && playerIsAlive) {
            playerBody.AddForce(Vector2.up * jumpSpeed);
            isTouchingGrass = false;
            Debug.Log("Jump?");
        }
        if (Input.GetKeyDown(KeyCode.D) && playerIsAlive)
        {
            playerBody.linearVelocity += (Vector2.right * (moveXSpeed));
            Debug.Log("Right?");
        }
        if (Input.GetKeyDown(KeyCode.A) && playerIsAlive)
        {
            playerBody.linearVelocity += (Vector2.left * (moveXSpeed));
            Debug.Log("Left?");
        }


    }

    private void FixedUpdate()
    {
        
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
