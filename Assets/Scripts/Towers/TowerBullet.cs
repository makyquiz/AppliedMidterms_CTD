using UnityEngine;

public class TowerBullet : MonoBehaviour
{
    public float speed = 8f;
    public float hitRange = 0.4f;
    public int damage = 1;
    [HideInInspector] public Enemy targetEnemy;

    void Update()
    {
        if (targetEnemy == null)
        {
            Destroy(gameObject, 1.5f);
            return;
        }

        Vector3 dir = (targetEnemy.transform.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        transform.up = dir;

        float distance = Vector3.Distance(transform.position, targetEnemy.transform.position);
        if (distance < hitRange)
        {
            targetEnemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
