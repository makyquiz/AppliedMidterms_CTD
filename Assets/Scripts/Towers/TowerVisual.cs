using UnityEngine;

public class TowerVisual : MonoBehaviour
{
    public Color moonColor = Color.gray;
    public Color sunColor = Color.yellow;
    public Color starColor = Color.cyan;
    public Vector3 selectedScale = new Vector3(1.3f, 1.3f, 1);

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    private bool isSelected = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, isSelected ? selectedScale : originalScale, Time.deltaTime * 8f);
        UpdateColor();
    }

    private void UpdateColor()
    {
        Color targetColor = Color.white;

        if (GetComponent<MoonTower>() != null) targetColor = moonColor;
        else if (GetComponent<SunTower>() != null) targetColor = sunColor;
        else if (GetComponent<StarTower>() != null) targetColor = starColor;

        spriteRenderer.color = Color.Lerp(spriteRenderer.color, targetColor, Time.deltaTime * 5f);
    }

    public void Select(bool value)
    {
        isSelected = value;
    }
}
