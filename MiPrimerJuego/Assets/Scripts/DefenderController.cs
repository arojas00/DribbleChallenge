
using UnityEngine;

public class DefenderController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2;
    private Rigidbody2D defenderBody;
    private float deadzone = -19;

    private float tacklePositionX;
    private Vector2 startPosition;

    private enum defenderState
    {
        RUNNING,
        AIR_TACKLE,
        SLIDE_TACKLE
    }

    private defenderState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defenderBody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        state = defenderState.RUNNING;


        tacklePositionX = Random.Range(9, 6);
        defenderBody.linearVelocity = Vector2.left * moveSpeed;

        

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

        switch (state)
        {
            
            case defenderState.RUNNING:
               if (transform.position.x < (startPosition.x - tacklePositionX))
                {
                    int randomNumber = Random.Range(1, 3);
                    

                    if (randomNumber % 2 == 0)
                    {
                        state = defenderState.AIR_TACKLE;
                    } else
                    {
                        state = defenderState.SLIDE_TACKLE;
                    }


                }
                break;
            case defenderState.AIR_TACKLE:
                int randomForce = Random.Range(100, 300);
                defenderBody.AddForceY(randomForce);
                defenderBody.gravityScale = 0.5f;

                state = defenderState.SLIDE_TACKLE;
                break;
            case defenderState.SLIDE_TACKLE:
                break;
        }
    }

}
