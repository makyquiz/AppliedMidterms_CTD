using UnityEngine;

public class CubicLerp : MonoBehaviour
{
    private Enemy enemy;

    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public Transform pointD;

    public float timeStart = 5f;
    public float timeToEnd = 5f;
    public bool useCubic = true;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        timeStart = 0f;
    }

    void Update()
    {
        float t = Mathf.Clamp01(timeStart / timeToEnd);

        float speedMultiplier = enemy != null ? enemy.speed : 1f;
        timeStart += Time.deltaTime * speedMultiplier;

        if (!useCubic)
            transform.position = QuadraticCurve(pointA.position, pointB.position, pointC.position, t);
        else
            transform.position = CubicCurve(pointA.position, pointB.position, pointD.position, pointC.position, t);

        if (t >= 1f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.TakeDamage(1f); 

            Destroy(gameObject);
        }
    }

    Vector3 QuadraticCurve(Vector3 start, Vector3 control, Vector3 end, float t)
    {
        return Mathf.Pow(1 - t, 2) * start + 2 * (1 - t) * control * t + t * t * end;
    }

    Vector3 CubicCurve(Vector3 start, Vector3 controlA, Vector3 controlB, Vector3 end, float t)
    {
        return Mathf.Pow(1 - t, 3) * start +
               3 * Mathf.Pow(1 - t, 2) * t * controlA +
               3 * (1 - t) * t * t * controlB +
               t * t * t * end;
    }
}
