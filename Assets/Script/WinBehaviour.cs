using UnityEngine;
using UnityEngine.SceneManagement;

public class WinBehaviour : MonoBehaviour
{

    [Header("Required Repairs")]
    public string[] requiredRepairIds;

    [Header("Victory Settings")]
    public string victorySceneName = "WinScene";

    private bool gameWon = false;

    public void TryWin()
    {
        if (gameWon)
            return;

        if (requiredRepairIds == null ||
            requiredRepairIds.Length == 0)
        {
            Debug.LogWarning("No repair objectives assigned!");
            return;
        }

        foreach (string repairId in requiredRepairIds)
        {
            if (string.IsNullOrEmpty(repairId))
            {
                Debug.LogWarning("Missing Repair ID!");
                return;
            }

            if (!ShipRepairState.IsFixed(repairId))
            {
                Debug.Log("Cannot leave. Repair required: "
                    + repairId);
                return;
            }
        }

        gameWon = true;

        Debug.Log("All systems repaired. Game won!");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(victorySceneName);
    }
}
