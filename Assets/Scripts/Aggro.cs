
using UnityEngine;

public class Aggro : MonoBehaviour
{
    public Transform targetPosition;

    public float aggroRange = 10f;
    public float aggroSpeed = 2f;

    public float idleSpeed = 1f;
    public float idleTimeLimit = 5f;
    public Vector3 idleDest;
    private float idleTimer;
    bool isChasing;
    Bounds wall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {// find the back wall
        wall = GameObject.Find("Backwall").GetComponent<Renderer>().bounds;
        PickIdleDest();
    }

    // Update is called once per frame
    void Update()
    {

        Follow();
    }

    void PickIdleDest()
    {
        isChasing = false;
        float randomX = Random.Range(wall.min.x, wall.max.x);
        float randomY = Random.Range(wall.min.y, wall.max.y);
        idleDest = new Vector3(randomX, randomY, 0);
    }

    public void Follow()
    {

        float distance = Vector3.Distance(transform.position, targetPosition.position);
        if (distance <= aggroRange)
        {    //chase the player
            transform.position = Vector3.MoveTowards(transform.position, targetPosition.position, aggroSpeed * Time.deltaTime);
            isChasing = true;
        }
        else
        {

            if (isChasing)
            
            {
                idleTimer = 0;
                PickIdleDest();

            }


            idleTimer += Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, idleDest, idleSpeed * Time.deltaTime);
            if (idleTimer >= idleTimeLimit)
            {
                idleTimer = 0;
                PickIdleDest();
                
            }
            
        }
    }


}

    

