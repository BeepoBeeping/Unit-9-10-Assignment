using UnityEngine;

public class ElevatorScript : MonoBehaviour
{

    Animator anim;
    float counter = 6f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            anim.SetBool("isTrigger", true);
            Destroy(gameObject, counter);
        }
    }
}
