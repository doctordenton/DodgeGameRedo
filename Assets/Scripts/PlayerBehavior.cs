
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerBehavior: MonoBehaviour
{


    InputAction upButton;
    InputAction downButton;
    AudioSource myCDPlayer;
    InputAction leftButton;
    InputAction rightButton;
    public float defaultSpeed = 4;
    public float speed;
    public float powerUpSpeed = 8;
    public GameObject powerUp;

    private Vector3 playerStart;

    // edges of the play area - the player can't move past these
    // set in Start from the corners of the Backwall
    float minX;
    float maxX;
    float minY;
    float maxY;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = defaultSpeed;
        upButton = InputSystem.actions.FindAction("Up");
        downButton = InputSystem.actions.FindAction("Down");
        leftButton = InputSystem.actions.FindAction("Left");
        rightButton = InputSystem.actions.FindAction("Right");
        playerStart = transform.position;

        // find the corners of the Backwall and use them as the bounds
        // (pulled in by half the player's size so the player stays fully on the wall)
        Bounds wall = GameObject.Find("Backwall").GetComponent<Renderer>().bounds;
        Vector3 halfPlayer = GetComponent<Renderer>().bounds.extents;
        minX = wall.min.x + halfPlayer.x;
        maxX = wall.max.x - halfPlayer.x;
        minY = wall.min.y + halfPlayer.y;
        maxY = wall.max.y - halfPlayer.y;
        


        myCDPlayer = GetComponent<AudioSource>();

            }

    // Update is called once per frame
    void Update()
    {
        //taking the players xyz
        Vector3 playerPosition = transform.position;
        if (upButton.IsPressed())
        {
            MoveUp();

        }

        if (downButton.IsPressed())
        {
            MoveDown();
        }
   
        if (rightButton.IsPressed())
        {
                MoveRight();
        }
        
        if (leftButton.IsPressed())
        {
                MoveLeft();
        }

        // keep the player inside the screen
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
        transform.position = clampedPosition;


    }
    

   //event function that begins at the first frame of a collider meeting a trigger
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Powerup"))
        {
            Debug.Log("Got power-up");
            speed = powerUpSpeed;
            powerUp.SetActive(false);

        }
        else if (other.CompareTag("Endzone"))

        {
            Debug.Log("Score!");
            ResetPlayer();
        }
        else
        {
            myCDPlayer.Play();
            Debug.Log("Touched Something");
            ResetPlayer();
        }
    }


    void MoveUp ()
    { Vector3 playerPosition = transform.position;
        playerPosition.y += speed * Time.deltaTime;
        Debug.Log("go up");
        transform.position = playerPosition;
    }

 
void MoveDown()
    {
    Vector3 playerPosition = transform.position;
        playerPosition.y -= speed * Time.deltaTime;
       Debug.Log("go down");
        transform.position = playerPosition;
    }



    void MoveRight()
    {
        Vector3 playerPosition = transform.position;
        playerPosition.x += speed * Time.deltaTime;
        Debug.Log("go right");
        transform.position = playerPosition;
    }


    void MoveLeft()
    {
        Vector3 playerPosition = transform.position;
        playerPosition.x -= speed * Time.deltaTime;
        Debug.Log("go left"); ;
        transform.position = playerPosition;
    }


    void ResetPlayer()
    {
        transform.position = playerStart;
        speed = defaultSpeed;
        powerUp.SetActive(true);
    }



}

