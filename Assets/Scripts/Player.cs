using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    private Vector2 direction;
    protected Vector2 lastDirection = Vector2.right;
    private Vector2 velocity;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction shootAction;
    private Rigidbody2D rb; 


    private void Awake()
    {
        
        playerInput = GetComponent<PlayerInput>();

       
        rb = GetComponent<Rigidbody2D>();

        
        if (playerInput == null)
        {
            Debug.LogError("PlayerInput component not found! Please add one to this GameObject.");
            enabled = false; 
            return;
        }

       
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component not found! Please add one to this GameObject.");
            enabled = false; 
            return;
        }
    }

    void Start()
    {
        
        moveAction = playerInput.actions.FindAction("Move");
        shootAction = playerInput.actions.FindAction("Shoot");

    }


    void Update()
    {
        if (shootAction.WasPressedThisFrame())
        {
            Attack();
        }
    }

    
    void FixedUpdate()
    {
      
        Vector2 direction = moveAction.ReadValue<Vector2>();
        Move(direction);
    }

    private void Move(Vector2 direction)
    {
        
        Vector2 normalizedDirection = direction.normalized;

        
        Vector2 velocity = normalizedDirection * speed;

        
        rb.linearVelocity = velocity;
    }

   protected virtual void Attack()
    {
       
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
    
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Exit");
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("Stay");
    }
}
