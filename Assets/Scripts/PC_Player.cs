using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PC_Player : MonoBehaviour
{
    public Animator animator;
    public PlayerInput pcInput;
    private InputAction actionA;
    private InputAction actionB;
    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction mouseAction;

    private int PC_Lives = 3;
    bool PC_GameOver = false;

    //This is to flip the Sprite
    [SerializeField] private SpriteRenderer spRenderer;
    private float xPosLastFrame;

    public float speed = 5.0f;
    private Vector2 direction;
    protected Vector2 lastDirection = Vector2.right;
    private Vector2 velocity;

    //[Header("Dash Settings")]
    private float dashSpeed = 20.0f;

    void Start()
    {
        pcInput = GetComponent<PlayerInput>();
        actionA = pcInput.actions.FindAction("Action_A"); //Space [Keyboard]
        actionB = pcInput.actions.FindAction("Action_B"); //Q, E [Keyboard]
        moveAction = pcInput.actions.FindAction("Move");
        attackAction = pcInput.actions.FindAction("Shoot");
        mouseAction = pcInput.actions.FindAction("Look");
    }

    // Update is called once per frame
    void Update()
    {
        
        Attack();
        Movement();
        flipCharacterX();
        
    }

    private void flipCharacterX()
    {
        if(transform.position.x > xPosLastFrame)
        {
            spRenderer.flipX = false;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            spRenderer.flipX = true;
        }

        xPosLastFrame = transform.position.x;
    }

    private void Dash()
    {
        lastDirection = direction;
        animator.SetBool("IsDashing", true);
        velocity = dashSpeed * direction * Time.deltaTime;
        transform.Translate(velocity);
        animator.SetBool("IsDashing", false);
    }

    private void Movement()
    {
        direction = moveAction.ReadValue<Vector2>();

        if(moveAction.IsPressed() == true)
        {
            lastDirection = direction;
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }

        //if (actionA.IsPressed() == true)
        //{
        //    Dash();
        //}

        velocity = speed * direction*Time.deltaTime;
        transform.Translate(velocity);
    }

    private void Die()
    {

    }

    private void Respawn()
    {

    }

    protected void Attack()
    {

    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Wall")
        {
            //velocity -= velocity;
            //direction -= direction;
            Destroy(collision);
        }
    }
}
