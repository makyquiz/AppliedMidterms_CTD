using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Stats")]
    public float health = 10f;
    public float timeCurrency = 0f;

    [Header("Wave Settings")]
    public EnemySpawner spawner;

    [Header("Coin Settings")]
    public GameObject coinPrefab;
    public Transform coinTargetUI; 

    [Header("UI & Camera")]
    public Camera mainCamera;
    public float shakeAmount = 0.2f;
    public float shakeDuration = 0.2f;

    [Header("Audio")]
    public AudioSource hitAudio;


    [Header("Player UI")]
    public TMP_Text healthText;

    [Header("Damage Overlay")]
    public UnityEngine.UI.Image damageOverlay;
    public float flashDuration = 0.2f;

    [Header("End Screens")]
    public GameObject winScreen;
    public GameObject loseScreen;

    private Vector3 originalCamPos;
    public bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        originalCamPos = mainCamera.transform.position;
        if (damageOverlay != null)
            damageOverlay.color = new Color(1, 0, 0, 0);
    }

    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        if (isGameOver) return;

        if (spawner != null &&
            spawner.activeEnemies.Count == 0 &&
            spawner.CurrentWaveNumber >= spawner.totalWaves)
        {
            StartCoroutine(WinDelay());
        }
    }

    public void AddTime(int amount)
    {
        timeCurrency += amount;
    }


    public bool SpendTime(float amount)
    {
        if (timeCurrency >= amount)
        {
            timeCurrency -= amount;
            return true;
        }
        return false;
    }

    public void TakeDamage(float amount)
    {
        if (isGameOver) return;

        health -= amount;
        UpdateHealthUI();
        StartCoroutine(CameraShake());

        if (hitAudio != null)
            hitAudio.Play();

        if (damageOverlay != null)
            StartCoroutine(FlashDamageOverlay());

        if (health <= 0)
        {
            GameOver();
        }
    }
    
    private IEnumerator FlashDamageOverlay()
    {
        float timer = 0f;
        while (timer < flashDuration)
        {
            float alpha = Mathf.Lerp(0f, 0.5f, timer / flashDuration);
            damageOverlay.color = new Color(1, 0, 0, alpha);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        timer = 0f;
        while (timer < flashDuration)
        {
            float alpha = Mathf.Lerp(0.5f, 0f, timer / flashDuration);
            damageOverlay.color = new Color(1, 0, 0, alpha);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        damageOverlay.color = new Color(1, 0, 0, 0);
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = $"Health: {Mathf.Max(0, health)}";
    }

    private void GameOver()
    {
        isGameOver = true;

        TowerSelectionManager.inputLocked = true;
        BlockAllTowers();
        if (loseScreen != null)
            loseScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    private IEnumerator WinDelay()
    {
        isGameOver = true;

        TowerSelectionManager.inputLocked = true;
        BlockAllTowers();
        yield return new WaitForSeconds(2f);

        if (winScreen != null)
            winScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    private void BlockAllTowers()
    {
        if (TowerSelectionManager.Instance != null)
        {
            foreach (var slot in TowerSelectionManager.Instance.allSlots)
            {
                slot.canInteract = false;
            }
        }
    }

    private IEnumerator CameraShake()
    {
        float timer = 0f;
        while (timer < shakeDuration)
        {
            mainCamera.transform.position = originalCamPos + Random.insideUnitSphere * shakeAmount;
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        mainCamera.transform.position = originalCamPos;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }

}
