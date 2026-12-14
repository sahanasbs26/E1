using UnityEngine;
using UnityEngine.InputSystem;
public class controller : MonoBehaviour
{   public float movespeed=5.0f; //allows to adjust value in editor
    Rigidbody2D rb;
    private Vector2 movedir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
       rb.linearVelocity = movedir* movespeed;
    }
    void OnMove(InputValue value)
    {
        movedir=value.Get<Vector2>();
    }
}
