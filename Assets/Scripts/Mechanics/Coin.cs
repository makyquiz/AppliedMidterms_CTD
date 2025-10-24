using UnityEngine;

public class Coin : MonoBehaviour
{
    public float baseSpeed = 5f;
    private float speedMultiplier;
    public float popScale = 1.5f;
    public float bounceAmplitude = 0.2f;
    public float bounceFrequency = 5f;
    private bool hasAdded = false;

    private Transform targetUI;
    private int value;
    private Vector3 originalScale;

    public void Init(Transform uiTarget, float coinValue)
    {
        targetUI = uiTarget;
        value = Mathf.RoundToInt(coinValue);
        originalScale = transform.localScale;
        transform.localScale = originalScale * 0.5f;

        speedMultiplier = Random.Range(0.8f, 1.2f);
    }

    void Update()
    {
        if (targetUI == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = Camera.main.ScreenToWorldPoint(new Vector3(
            targetUI.position.x,
            targetUI.position.y,
            Camera.main.nearClipPlane + 5f
        ));
        targetPos.z = 0f;

        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * baseSpeed * speedMultiplier);

        float dist = Vector3.Distance(transform.position, targetPos);
        float t = Mathf.Clamp01(dist / 5f);
        transform.localScale = Vector3.Lerp(originalScale, originalScale * popScale, t);
        transform.position += Vector3.up * Mathf.Sin(Time.time * bounceFrequency) * bounceAmplitude * Time.deltaTime;
        transform.Rotate(Vector3.forward, 360f * Time.deltaTime);

        if (dist < 0.2f && !hasAdded) 
        {
            AddCurrency();
            hasAdded = true;
            Destroy(gameObject, 0.05f);
        }
    }

    void AddCurrency()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddTime(value);
        }
    }
}
