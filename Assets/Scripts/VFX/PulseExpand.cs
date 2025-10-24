using UnityEngine;

public class PulseExpand : MonoBehaviour
{
    public float maxScale = 6f;
    public float duration = 0.5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / duration;
        transform.localScale = Vector3.one * Mathf.Lerp(0.1f, maxScale, t);
        Color c = GetComponent<SpriteRenderer>().color;
        c.a = Mathf.Lerp(1f, 0f, t);
        GetComponent<SpriteRenderer>().color = c;

        if (timer >= duration)
            Destroy(gameObject);
    }
}