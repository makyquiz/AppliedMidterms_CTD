using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinText;

    void Update()
    {
        coinText.text = Mathf.FloorToInt(GameManager.Instance.timeCurrency).ToString();
    }
}
