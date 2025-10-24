using UnityEngine;

public class StarTower : Tower
{
    public override void Upgrade()
    {
        
    }

    protected override void Fire()
    {
        if (target == null || bulletPrefab == null || firePoint == null) return;

        TowerBullet proj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        proj.targetEnemy = target;
        proj.damage = damage;
    }

    public override int GetNextUpgradeCost()
    {
        return upgradeCost;
    }
}
