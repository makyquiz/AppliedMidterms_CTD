using UnityEngine;

public class SunTower : Tower
{
    public GameObject starTowerPrefab;

    [Header("DoT Settings")]
    public int dotDamage = 1;
    public float dotDuration = 5f;
    public float dotInterval = 1f;

    protected override void Fire()
    {
        if (target == null) return;

        if (bulletPrefab != null && firePoint != null)
        {
            TowerBullet proj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            proj.targetEnemy = target;
            proj.damage = damage;
        }

        int dotDamage = 1;
        float dotDuration = 5f;
        float dotInterval = 1f;

        target.ApplyDoT(dotDamage, dotDuration, dotInterval);
    }

    public override void Upgrade()
    {
        if (starTowerPrefab == null)
        {
            Debug.LogWarning("Prefab reference missing.");
            return;
        }

        if (!TrySpendUpgradeCost())
        {
            ShowPopup("Not enough coins!");
            return;
        }

        TowerSlot parentSlot = FindClosestSlot();
        GameObject upgraded = Instantiate(starTowerPrefab, transform.position, Quaternion.identity);
        Tower newTower = upgraded.GetComponent<Tower>();

        if (parentSlot != null)
        {
            parentSlot.currentTower = newTower;
            parentSlot.isOccupied = true;
        }

        Destroy(gameObject, 0.05f);
    }

    private TowerSlot FindClosestSlot()
    {
        TowerSelectionManager manager = TowerSelectionManager.Instance;
        TowerSlot closest = null;
        float minDist = Mathf.Infinity;

        foreach (TowerSlot slot in manager.allSlots)
        {
            float dist = Vector3.Distance(transform.position, slot.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = slot;
            }
        }

        return closest;
    }

    public override int GetNextUpgradeCost()
    {
        if (starTowerPrefab == null) return upgradeCost;
        Tower nextTower = starTowerPrefab.GetComponent<Tower>();
        return nextTower != null ? nextTower.upgradeCost : upgradeCost;
    }
}
