using UnityEngine;

public class Player1 : Player
{
   public GameObject bulletPrefab;

   protected override void Attack()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.identity);
    }

    protected  override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }
}
