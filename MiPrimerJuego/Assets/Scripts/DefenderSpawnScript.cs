using UnityEngine;

public class DefenderSpawnScript : MonoBehaviour
{

    public GameObject defenderBody;
    public float spawnRate = 2;
    private float timer = 0;
    public LogicManager logic;
    public float speedLimit = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnDefender();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate) { 
            timer += Time.deltaTime;
        } else
        {
            spawnDefender();
            timer = 0;
        }
    }

    public void spawnDefender()
    {
        Instantiate(defenderBody, transform.position, transform.rotation);
    }
}
