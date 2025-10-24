using UnityEngine;

public class TowerSelectionManager : MonoBehaviour
{
    public static TowerSelectionManager Instance;

    public static bool inputLocked = false; 

    public TowerSlot[] allSlots;
    public Tower towerPrefab;

    void Awake() => Instance = this;

    void Update()
    {
        if (inputLocked) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            foreach (TowerSlot slot in allSlots)
            {
                if (!slot.canInteract) continue;
                float dist = Vector3.Distance(mousePos, slot.transform.position);
                if (dist <= slot.radius)
                {
                    if (slot.currentTower == null)
                    {
                        slot.isOccupied = false;
                        ConfirmUI.Instance.Show(slot); 
                    }
                    else
                    {
                        slot.isOccupied = true;
                        ConfirmUI.Instance.Show(slot, slot.currentTower);
                    }
                    break;
                }
            }
        }
    }

    public void PlaceTower(TowerSlot slot)
    {
        Tower newTower = Instantiate(towerPrefab, slot.transform.position, Quaternion.identity);
        slot.currentTower = newTower;
        slot.isOccupied = true;
    }
}
