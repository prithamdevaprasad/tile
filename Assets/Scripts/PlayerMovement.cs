using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator animator;

    public CoinManager cm;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void OnMovement(InputValue value)
    {
        movement = value.Get<Vector2>();

        if (movement.x != 0 || movement.y != 0)
        {
            animator.SetFloat("X", movement.x);
            animator.SetFloat("Y", movement.y);

            animator.SetBool("IsWalking", true);
        }
        else{
            animator.SetBool("IsWalking", false);
        }

    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            cm.coinCount++;
        }
    }

    private void FixedUpdate()
    {
        // Variant 1: MovePosition
         rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);

        // Variant 2: Velocity (recommended for most 2D games)
        // if (movement.x != 0 || movement.y != 0)
        // {
            // rb.velocity = movement * speed;
        //}
        // else
        //{
            // rb.velocity = Vector2.zero; // Stop the player when there is no input
        // }

        // Variant 3: AddForce
        // rb.AddForce(movement * speed);
    }

}