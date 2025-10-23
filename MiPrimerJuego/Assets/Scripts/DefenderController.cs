
using UnityEngine;

public class DefenderController : MonoBehaviour
{
    public float moveSpeed = 2;
    public Rigidbody2D defenderBody;
    public float deadzone = -19;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defenderBody = GetComponent<Rigidbody2D>();
        int randomNumber = Random.Range(1, 3);
        int randomForce = Random.Range(1, 500);
        
        defenderBody.linearVelocity = Vector2.left * moveSpeed;

        if (randomNumber % 2 == 0) {
            defenderBody.AddForceY(randomForce);
        }

    }

    // Update is called once per frame
    void Update()
    {
        moveSpeed = moveSpeed + (Time.timeSinceLevelLoad * 0.02f);

        //transform.position = transform.position + ((Vector3.left * moveSpeed) * Time.deltaTime) + ((Vector3.up * 1) * Time.deltaTime);
        

        if (transform.position.x < deadzone)
        {
            Debug.Log("Defender deleted.");
            Destroy(gameObject);
        }
    }

}
