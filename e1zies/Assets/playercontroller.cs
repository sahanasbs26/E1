using UnityEngine;
using UnityEngine.InputSystem;
public class playercontroller : MonoBehaviour
{   float movementX;
    float movementY;
     [SerializeField] float speed=5.0f; //allows to adjust value in editor
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        float xMoveDistance = movementX * speed * Time.fixedDeltaTime; //calculates the distance to move in the x direction based on movementX, speed, and time
        float yMoveDistance = movementY * speed * Time.fixedDeltaTime; //calculates the distance to move in the y direction based on movementY, speed, and time
        transform.position = new Vector2(transform.position.x + xMoveDistance, transform.position.y + yMoveDistance); //updates the position of the player based on the calculated distances
    }
    void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>(); //allows use to get vectro 2 from the value input and assign to v
        movementX=v.x; //assigns the x value of v to movementX
        movementY=v.y; //assigns the y value of v to movementY
        
    }
}
