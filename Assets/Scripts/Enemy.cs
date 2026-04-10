using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float en_moveSpeed = 3.0f;
    private Transform target;


    protected virtual void start () 
    {
        //target = GameObject.FindGameObjectWithTag("Player").transform;
    
    }

    protected virtual void update() 
    {
        if (target != null) 
        {
            float step = en_moveSpeed * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, target.position, step);
            //Vector2 dir = (target.position - transform.position).normalized;
            //transform.Translate(dir * en_moveSpeed * Time.deltaTime);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            target = other.transform;
            Debug.Log("Player within Range");
        }

        if(other.gameObject.tag == "Bullet")
        {
            Destroy(gameObject);
            Debug.Log("Enemy Hit by Bullet");
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            target = null;
            Debug.Log("Target Left Range");
            Debug.Log(target);
        }
        
    }
}
