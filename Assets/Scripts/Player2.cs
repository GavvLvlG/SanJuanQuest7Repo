using UnityEngine;

public class Player2 : Player
{
    public Bullet bulletPrefab;

    protected override void Attack()
    {
        Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        newBullet.SetDirection(lastDirection);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy2")
        {
            Destroy(gameObject);
        }
    }

}
