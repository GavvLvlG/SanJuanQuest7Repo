using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 3f;
    public float speed = 15.0f;
    protected Vector2 direction = Vector2.right;
    protected Vector2 velocity;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
    private void Update()
    {
        Movement();
    }

    private void Movement()
    {
        velocity = speed * direction * Time.deltaTime;
        transform.Translate(velocity);
    }
    
    public void SetDirection(Vector2 direction)
    {
        this.direction = direction;
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
