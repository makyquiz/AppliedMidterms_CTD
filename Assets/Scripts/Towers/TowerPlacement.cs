using UnityEngine;
using UnityEngine.EventSystems;

public class TowerPlacement : MonoBehaviour
{
    public Tower towerPrefab;
    public Transform[] placementPoints;

    void Update()
    {
        if (TowerSelectionManager.inputLocked) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            Transform nearest = null;
            float minDist = Mathf.Infinity;

            foreach (var point in placementPoints)
            {
                float dist = Vector3.Distance(mousePos, point.position);
                if (dist < minDist && point.childCount == 0) 
                {
                    minDist = dist;
                    nearest = point;
                }
            }

            if (nearest != null)
            {
                Tower newTower = Instantiate(towerPrefab, nearest.position, Quaternion.identity);
                newTower.transform.parent = nearest;
            }
        }
    }
}
