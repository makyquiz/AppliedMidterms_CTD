using UnityEngine;

public class MoonTower : Tower
{
    [Header("Moon (AOE) settings")]
    public float aoeRadius = 3f;
    public int aoeDamage = 1;
    public GameObject pulseEffectPrefab;
    public GameObject sunTowerPrefab;

    protected override void Fire()
    {
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (!spawner) return;

        foreach (var e in spawner.activeEnemies)
        {
            if (e == null) continue;
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist <= aoeRadius)
            {
                e.TakeDamage(aoeDamage);
            }
        }

        if (pulseEffectPrefab)
        {
            GameObject fx = Instantiate(pulseEffectPrefab, transform.position, Quaternion.identity);
            var pulse = fx.GetComponent<PulseExpand>();
            if (pulse != null) pulse.maxScale = aoeRadius * 2f;
        }
    }

    public override void Upgrade()
    {
        if (sunTowerPrefab == null)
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
        GameObject upgraded = Instantiate(sunTowerPrefab, transform.position, Quaternion.identity);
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
        var manager = TowerSelectionManager.Instance;
        if (manager == null) return null;

        TowerSlot closest = null;
        float minDist = Mathf.Infinity;
        foreach (var s in manager.allSlots)
        {
            float d = Vector3.Distance(transform.position, s.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = s;
            }
        }
        return closest;
    }

    public override int GetNextUpgradeCost()
    {
        if (sunTowerPrefab == null) return upgradeCost;
        Tower prefabTower = sunTowerPrefab.GetComponent<Tower>();
        return prefabTower != null ? prefabTower.upgradeCost : upgradeCost;
    }
}
