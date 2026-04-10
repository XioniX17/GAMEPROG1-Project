using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerInput playerInput;

    private InputAction action_A;
    private InputAction action_B;
    private InputAction moveAction;
    private InputAction click;
    private Vector2 mouse;

    public float speed;
    private Vector2 direction;
    private Vector2 velocity;

    //public Rigidbody2D rb;
    //public float moveSpeed = 400f;

    private Vector2 movement;
    

    void Start()
    {
        action_A = playerInput.actions.FindAction("Action_A");
        action_B = playerInput.actions.FindAction("Action_B");
        moveAction = playerInput.actions.FindAction("Move");
        click = playerInput.actions.FindAction("Shoot");
    }

    
    void Update()
    {



        direction = moveAction.ReadValue<Vector2>();

        Debug.Log(direction);

        velocity = speed * direction * Time.deltaTime;

        transform.Translate(velocity);


        if (click.WasPressedThisFrame())
        {
            LogHiWorld();
        }

        //Debug.Log(moveAction.ReadValue<Vector2>());
    }

    private void FixedUpdate()
    {
        //rb.linearVelocity = movement * Time.deltaTime * moveSpeed;
    }

    void LogHelloWorld()
    {
        Debug.Log("Hello World");
    }

    void LogHiWorld()
    {
        Debug.Log("Hi World");
    }

    
}
