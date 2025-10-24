using UnityEngine;
using TMPro;

public class FloatingPopup : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float fadeDuration = 1f;

    private TMP_Text text;
    private Color originalColor;
    private float timer;

    void Awake()
    {
        text = GetComponent<TMP_Text>();

        if (text == null)
        {
            enabled = false;
            return;
        }

        originalColor = text.color;
    }

    void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.unscaledDeltaTime;

        timer += Time.unscaledDeltaTime;
        float alpha = Mathf.Lerp(originalColor.a, 0, timer / fadeDuration);
        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

        if (timer >= fadeDuration)
            Destroy(gameObject);
    }
}
