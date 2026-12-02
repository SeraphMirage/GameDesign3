
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreenBehaviour : MonoBehaviour
{
    [Header("Restart Scene")]
    public string startingScene = "LabDeck2";

    [Header("Top Deck Repair IDs")]
    public string[] topDeckRepairIds =
    {
        "RedWire",
        "BlackWire",
        "GreenWire",
        "Fuel tank"
    };

    [Header("Bottom Deck Repair IDs")]
    public string[] bottomDeckRepairIds =
    {
        "Power",
        "Bottom Deck Computer",
        "Bottom_Temperature_01",
        "LeakyPipe"
    };

    [Header("Saved Fuel Tank IDs")]
    public string[] fuelTankIds =
    {
        "Fuel tank"
    };

    public void PlayAgain()
    {
        // Reset all registered repairs.
        ResetRepairs(topDeckRepairIds);
        ResetRepairs(bottomDeckRepairIds);

        // Reset saved fuel.
        foreach (string tankId in fuelTankIds)
        {
            if (string.IsNullOrWhiteSpace(tankId))
                continue;

            PlayerPrefs.DeleteKey("FuelTank_" + tankId);
        }

        PlayerPrefs.Save();

        // Restore normal gameplay.
        Time.timeScale = 1f;

        // Let the player's gameplay scripts
        // lock the cursor again if needed.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(startingScene);
    }

    private void ResetRepairs(string[] repairIds)
    {
        if (repairIds == null)
            return;

        foreach (string id in repairIds)
        {
            if (string.IsNullOrWhiteSpace(id))
                continue;

            ShipRepairState.SetFixed(id, false);
        }
    }
}
