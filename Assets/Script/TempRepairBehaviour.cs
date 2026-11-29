
using UnityEngine;
using System.Collections;

public class TempRepairBehaviour : MonoBehaviour
{
    [Header("Temperature System")]
    public TempControlBehaviour temperatureSystem;

    [Header("Repair Save Settings")]
    public string repairId = "Bottom_Temperature_01";

    private bool isRepairing = false;
    private bool isRepaired = false;

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        isRepaired =
            ShipRepairState.IsFixed(repairId);

        if (isRepaired && temperatureSystem != null)
        {
            temperatureSystem.RestoreSavedRepair();
        }
    }

    // ------------------------------------
    // PLAYER INTERACTION
    // ------------------------------------

    private void OnMouseDown()
    {
        if (temperatureSystem == null)
            return;

        if (isRepaired || isRepairing)
            return;

        StartCoroutine(RepairAndSave());
    }

    // ------------------------------------
    // REPAIR AND SAVE
    // ------------------------------------

    private IEnumerator RepairAndSave()
    {
        isRepairing = true;

        temperatureSystem.RepairSystem();

        // Wait for the temperature controller
        // to finish its existing repair routine.
        yield return new WaitUntil(
            () => !temperatureSystem.IsRepairing()
        );

        isRepairing = false;

        // Only save if the repair succeeded.
        if (!temperatureSystem.IsRepaired())
            yield break;

        isRepaired = true;

        ShipRepairState.SetFixed(
            repairId,
            true
        );

        Debug.Log(
            "Temperature system repaired and saved!"
        );
    }

    // ------------------------------------
    // MONSTER SABOTAGE
    // ------------------------------------

    public void BreakTemperature()
    {
        // Cancel any ongoing repair process.
        StopAllCoroutines();

        isRepairing = false;
        isRepaired = false;

        // Reset the temperature controller.
        if (temperatureSystem != null)
        {
            temperatureSystem.BreakSystem();
        }

        // Save the broken condition.
        ShipRepairState.SetFixed(
            repairId,
            false
        );

        Debug.Log(
            "Monster sabotaged temperature system!"
        );
    }
}
