using UnityEngine;

public class coin : MonoBehaviour
{   static int score=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       score=0; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            score++;
            Debug.Log("Score: " + score);
        }
    }
}
