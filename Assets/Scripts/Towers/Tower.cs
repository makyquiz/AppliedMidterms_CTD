using UnityEngine;
using TMPro;

public abstract class Tower : MonoBehaviour
{
    [Header("Tower Settings")]
    public float range = 5f;
    public float fireRate = 1f;
    public int damage = 1;
    public float rotSpeed = 5f;
    public float aimThreshold = 0.95f;

    [Header("Dragables")]
    public Transform firePoint;
    public TowerBullet bulletPrefab;
    public GameObject popupPrefab;


    [Header("Upgrade Settings")]
    public int upgradeCost = 10; 

    protected float fireCooldown;
    protected Enemy target;

    protected virtual void Update()
    {
        fireCooldown -= Time.deltaTime;
        FindTarget();

        if (target != null)
        {
            RotateTowardTarget();

            Vector3 dir = (target.transform.position - transform.position).normalized;
            float alignment = Vector3.Dot(transform.up, dir);

            if (fireCooldown <= 0f && alignment > aimThreshold)
            {
                Fire();
                fireCooldown = 1f / fireRate;
            }
        }
    }

    protected void RotateTowardTarget()
    {
        if (target == null) return;

        Vector3 dir = (target.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        Quaternion desiredRot = Quaternion.Euler(0, 0, -angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, desiredRot, rotSpeed * Time.deltaTime);
    }

    protected void FindTarget()
    {
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (!spawner) return;

        Enemy nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var e in spawner.activeEnemies)
        {
            if (e == null) continue;
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist < range && dist < minDist)
            {
                minDist = dist;
                nearest = e;
            }
        }

        target = nearest;
    }

    protected abstract void Fire();

    public virtual void Upgrade()
    {
        
    }

    protected void ShowPopup(string message)
    {
        if (popupPrefab == null) return;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);

        GameObject popup = Instantiate(popupPrefab, canvas.transform);
        popup.transform.position = screenPos;

        var text = popup.GetComponent<TMP_Text>();
        if (text != null)
            text.text = message;
    }

    public virtual int GetNextUpgradeCost()
    {
        return upgradeCost;
    }

    
    public bool TrySpendUpgradeCost()
    {
        int cost = GetNextUpgradeCost();
        if (GameManager.Instance != null && GameManager.Instance.SpendTime(cost))
            return true;
        return false;
    }

}
