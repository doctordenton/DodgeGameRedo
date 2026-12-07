
using UnityEngine;

public class Manager : MonoBehaviour
{
    public GameObject[] hazardsArray;
    public GameObject bounceObj;
    public GameObject teleObj;

    // edges of the Backwall - meteors and their targets are placed inside these
    Bounds wall;
    // how far in from the wall's edges things are placed
    public float edgeMargin = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // find the corners of the Backwall
        wall = GameObject.Find("Backwall").GetComponent<Renderer>().bounds;

        hazardsArray = new GameObject[10];
        for (int i = 0; i < 5; i++)
        {
            Vector3 newPosition = RandomPointOnWall();
            //create the new object
            GameObject newBounce = Instantiate(bounceObj, newPosition, Quaternion.identity);
            //store them in the array
            hazardsArray[i] = newBounce;

            // on the meteors behavior set its target position 
            newBounce.GetComponent<MeteorBehavior>().targetPosition = RandomPointOnWall();
           
        }

        for (int i = 0; i < 5; i++)
        {
            Vector3 newPosition = RandomPointOnWall();
            GameObject newTele = Instantiate(teleObj, newPosition, Quaternion.identity);
            hazardsArray[i +5] = newTele;



            // on the meteors behavior set its target position 
            newTele.GetComponent<MeteorBehavior>().targetPosition = RandomPointOnWall();
            

        }
    }




    // random spot on the edge of the wall
    Vector3 RandomPointOnWall()
    {
        Vector3 point = Vector3.zero;
        point.x = Random.Range(wall.min.x + edgeMargin, wall.max.x - edgeMargin);
        point.y = Random.Range(wall.min.y + edgeMargin, wall.max.y - edgeMargin);
        return point;
    }
    void Update()
    {
         
    }
}
