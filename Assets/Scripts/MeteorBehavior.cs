
using UnityEngine;

public class MeteorBehavior : MonoBehaviour
{

    // Variables
    public float speed = 0.1f;
    public Vector3 targetPosition;
    // do you want this object to move between two points
    public bool InitialPath = false;
    // is this going straight (towards the end)
    private bool InMotion = false;
    public bool teleportType;
    public bool backForth = false;


    private Vector3 strt;
    private Vector3 end;
    private bool GoingRight = true;
    private bool GoingDown = true;


    Vector2 twoDeePosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        strt = transform.position;
        
        //ending x value (ending point)
      
        end = targetPosition;
        //if this object is supposede to move between two points
        if (InitialPath)
        {
            InMotion = true;
        }

    }
    void Update() 
    {
        if (teleportType == true)
        //move object towards target position
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        //checking if an object is on it's initial path
            if (InitialPath)
            {
                    //if it's going straight (towards the end position)
                    if (InMotion == true)
                    {
                        //if the current x position is equal to the target position x value (end position x)
                        if (transform.position.x == targetPosition.x)
                        {
                            //change the target x position to the start x position value
                            transform.position = strt;

                            //change from going to end position to going to start position
                            GoingRight = false;
                        }

                    }
             }
        }
        else 
        {
            //move object towards target position
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            //checking if an object is supposed to be going back and forth
            if (backForth)
            {
                //if it's going straight (towards the end position)
                if (GoingRight)
                {
                    //if the current x position is equal to the target position x value (end position x)
                    if (transform.position.x == targetPosition.x)
                    {
                        //change the target x position to the start x position value
                        targetPosition.x = strt.x;

                        //change from going to end position to going to start position
                        GoingRight = false;


                    }


                }

                if (GoingDown)
                {
                    //if the current y position is equal to the target position x value (end position y)
                    if (transform.position.y == targetPosition.y)
                    {
                        //change the target y position to the start x position value
                        targetPosition.y = strt.y;

                        //change from going to end position to going to start position
                        GoingDown = false;


                    }


                }

                //if it is not going straight (straight = false)
                else
                {
                    //if the current x position is equal to the target position x value (start position x)
                    if (transform.position.x == strt.x)
                    {
                        //change the target x position to the end x position value
                        targetPosition.x = end.x;

                        //change from going to start position to going to end position
                        GoingRight = true;

                    }

                    if (transform.position.y == strt.y)
                    {
                        //change the target y position to the end y position value
                        targetPosition.y = end.y;

                        //change from going to start position to going to end position
                        GoingDown = true;

                    }
                }
            }
        }
    }
}
