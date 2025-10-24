using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfirmUI : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI messageText;
    public Button yesButton;
    public Button cancelButton;

    private TowerSlot currentSlot;
    private Tower currentTower;
    private bool isUpgradeMode;

    public static ConfirmUI Instance;
    public TMP_Text costText;

    void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(TowerSlot slot, Tower tower = null)
    {
        TowerSelectionManager.inputLocked = true;

        currentSlot = slot;
        currentTower = tower;
        isUpgradeMode = tower != null;

        int cost;

        if (isUpgradeMode)
        {
            cost = currentTower.GetNextUpgradeCost();
            messageText.text = $"Upgrade this tower?\nCost: {cost}";
        }
        else
        {
            Tower selectedPrefab = TowerSelectionManager.Instance.towerPrefab;
            cost = selectedPrefab != null ? selectedPrefab.upgradeCost : 0;
            messageText.text = $"Place tower here?\nCost: {cost}";
        }

        if (GameManager.Instance != null && GameManager.Instance.timeCurrency < cost)
            yesButton.interactable = false;
        else
            yesButton.interactable = true;

        transform.position = Camera.main.WorldToScreenPoint(slot.transform.position);

        yesButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();

        if (isUpgradeMode)
            yesButton.onClick.AddListener(ConfirmUpgrade);
        else
            yesButton.onClick.AddListener(ConfirmPlace);

        cancelButton.onClick.AddListener(Hide);
        ShowPanel();
    }

    void ConfirmPlace()
    {
        TowerSelectionManager.Instance.PlaceTower(currentSlot);
        Hide();
    }

    void ConfirmUpgrade()
    {
        if (currentTower != null)
            currentTower.Upgrade();

        Hide();
    }

    void ShowPanel()
    {
        TowerSelectionManager.inputLocked = true;
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        TowerSelectionManager.inputLocked = false;
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

}
