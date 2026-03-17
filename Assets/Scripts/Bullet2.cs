using UnityEngine;

public class Bullet2 : Bullet
{
    [Header("Homing settings")]
    public string targetTag = "Enemy1";
    public float homingRange = 10f;
    public float turnSpeed = 360f;

    private Transform currentTarget;

    private void LateUpdate()
    {
        
        if (currentTarget == null)
            currentTarget = FindNearestTarget();

        if (currentTarget == null)
            return;

        
        Vector2 toTarget = (currentTarget.position - transform.position);
        if (toTarget.sqrMagnitude > homingRange * homingRange)
            return;

       
        float currentAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, turnSpeed * Time.deltaTime);

        float rad = newAngle * Mathf.Deg2Rad;
        direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
    }

    private Transform FindNearestTarget()
    {
        GameObject[] candidates = GameObject.FindGameObjectsWithTag(targetTag);
        Transform best = null;
        float bestSqr = float.MaxValue;
        Vector3 pos = transform.position;
        foreach (var go in candidates)
        {
            if (go == null) continue;
            float sqr = (go.transform.position - pos).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = go.transform;
            }
        }
        return best;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy1"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
