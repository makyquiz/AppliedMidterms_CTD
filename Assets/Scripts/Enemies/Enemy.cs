using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public enum EnemyType { Asteroid, Comet, Meteor }

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public EnemyType enemyType;
    public float speed = 1f;
    public int maxHealth = 1;
    private int currentHealth;
    private bool isDead = false;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Canvas healthCanvas;
    public Image healthBar;

    [Header("Coin Drop Settings")]
    public int coinReward = 1;

    void Awake()
    {
        switch (enemyType)
        {
            case EnemyType.Asteroid:
                if (maxHealth <= 0) maxHealth = 1;
                if (speed <= 0f) speed = 1f;
                if (coinReward <= 0) coinReward = 2;
                break;

            case EnemyType.Comet:
                if (maxHealth <= 0) maxHealth = 3;
                if (speed <= 0f) speed = 0.5f;
                if (coinReward <= 0) coinReward = 3;
                break;

            case EnemyType.Meteor:
                if (maxHealth <= 0) maxHealth = 2;
                if (speed <= 0f) speed = 2f;
                if (coinReward <= 0) coinReward = 1;
                break;
        }

        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.fillAmount = (float)currentHealth / maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();
        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
            Die();
    }

    public void ApplyDoT(int damagePerTick, float duration, float tickInterval)
    {
        StartCoroutine(DoTCoroutine(damagePerTick, duration, tickInterval));
    }

    private IEnumerator DoTCoroutine(int damagePerTick, float duration, float tickInterval)
    {
        float elapsed = 0f;
        while (elapsed < duration && !isDead)
        {
            TakeDamage(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;
        }
    }

    IEnumerator HitFlash()
    {
        if (spriteRenderer == null) yield break;

        Color original = spriteRenderer.color;
        Color target = Color.red;
        float flashDuration = 0.2f;
        float timer = 0f;

        while (timer < flashDuration)
        {
            float t = timer / flashDuration;
            spriteRenderer.color = Color.Lerp(target, original, t);
            timer += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.color = original;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        DropCoins();
        Destroy(gameObject);
    }

    void DropCoins()
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.coinPrefab == null ||
            GameManager.Instance.coinTargetUI == null)
            return;

        GameObject coinObj = Instantiate(GameManager.Instance.coinPrefab, transform.position, Quaternion.identity);
        coinObj.GetComponent<Coin>().Init(GameManager.Instance.coinTargetUI, coinReward);

    }

}
