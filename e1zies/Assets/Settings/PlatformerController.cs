using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerController : MonoBehaviour
{
    public float movespeed=5.0f; //allows to adjust value in editor
    Rigidbody2D rb;
    public float moveX;
    private bool isGrounded;
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip jumpSound;

    Animator playerAnim;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
        playerAnim= GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Mathf.Approximately(Mathf.Abs(moveX), 0.0f))
        {
            playerAnim.SetBool("isRunning", false);
        }
        else
        {
            playerAnim.SetBool("isRunning", true);
        }
        

        if(moveX>0.0f)
        {
            transform.localScale = new Vector2(1.0f, 1.0f);
        }
        else if(moveX<0.0f)
        {
            transform.localScale = new Vector2(-1.0f, 1.0f);
        }
        playerAnim.SetFloat("Speed", Mathf.Abs(moveX));
        playerAnim.SetBool("isGrounded", isGrounded);
    }
    void FixedUpdate()
    {
       rb.linearVelocityX = moveX * movespeed;
    }
    void OnMove(InputValue value)
    {
        moveX=value.Get<Vector2>().x;
    }
        
    void OnJump()
    {
        if (isGrounded)
        {
          rb.AddForce(Vector2.up * 5, ForceMode2D.Impulse);  
          source.PlayOneShot(jumpSound);
        }

        

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("ground"))
        {
            isGrounded = true;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("ground"))
        {
            isGrounded = false;
        }
    }
    
}