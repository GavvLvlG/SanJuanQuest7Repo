using UnityEngine;

public class Player2 : Player
{
    public Bullet bulletPrefab;

    protected override void Attack()
    {
        
        Vector2 fireDir = lastDirection;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            fireDir = rb.linearVelocity.normalized;
        }
        if (fireDir.sqrMagnitude < 0.0001f)
        {
            fireDir = Vector2.right;
        }

        
        Vector3 spawnPos = transform.position + (Vector3)(fireDir * 0.6f);

        
        float angle = Mathf.Atan2(fireDir.y, fireDir.x) * Mathf.Rad2Deg;
        Bullet newBullet = Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));

        
        Rigidbody2D bulletRb = newBullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            
            float speed = bulletRb.linearVelocity.magnitude;
            if (speed < 0.0001f) speed = 10f;
            bulletRb.linearVelocity = fireDir.normalized * speed;
        }

        
        newBullet.SetDirection(fireDir);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy2")
        {
            Destroy(gameObject);
        }
    }

}
