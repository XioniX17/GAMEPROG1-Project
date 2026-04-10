using UnityEngine;
using UnityEngine.InputSystem;


public class New_Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 400f;
    private Vector2 movement;

    private Vector2 mousePos;
    private Vector2 mDirection;

    public GameObject bulletPrefab;
    public Transform shootPoint;
    public float bVelocity = 10f;

    //public PlayerInput playerInput;
    //private InputAction shoot;
    void Update()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mDirection = mousePos - (Vector2)transform.position;
        float angle = Mathf.Atan2(mDirection.y, mDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        movement.Normalize();

        //shoot = playerInput.actions.FindAction("Shoot");

        //if (shoot.WasReleasedThisFrame())
        //{
        //    Shoot();
          
        //}

        if (Input.GetMouseButton(0))
        {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * Time.deltaTime * moveSpeed;
    }

    public void Shoot() 
    {
        GameObject smileBullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);

        smileBullet.GetComponent<Rigidbody2D>().linearVelocity = shootPoint.up * bVelocity;
        Destroy(smileBullet, 5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            Debug.Log("Hit by Enemy");
        }
    }
}
