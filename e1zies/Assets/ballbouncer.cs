using UnityEngine;

public class ballbouncer : MonoBehaviour
{   float MovementX;
    float MovementY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody2D rb;
    [SerializeField] float bounceForce=10f; //allows to adjust value in editor
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {   if(collision.gameObject.CompareTag("ground"))
        {
            //rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        }
    }
}
