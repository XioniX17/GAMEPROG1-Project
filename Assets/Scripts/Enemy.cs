using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float en_moveSpeed = 2f;
    protected Transform player;


    protected virtual void start () 
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    
    }

    protected virtual void update() 
    {
        if (player != null) 
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.Translate(dir * en_moveSpeed * Time.deltaTime);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            Debug.Log("Player hit by Enemy");
        }

        if(collision.CompareTag("Bullet"))
        {
            Destroy(gameObject);
            Debug.Log("Enemy Hit by Bullet");
        }
    }
}
