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

    void Start()
    {
        isRepaired = ShipRepairState.IsFixed(repairId);

        if (isRepaired && temperatureSystem != null)
        {
            temperatureSystem.RestoreSavedRepair();
        }
    }

    private void OnMouseDown()
    {
        if (temperatureSystem == null)
            return;

        if (isRepaired || isRepairing)
            return;

        StartCoroutine(RepairAndSave());
    }

    private IEnumerator RepairAndSave()
    {
        isRepairing = true;

        temperatureSystem.RepairSystem();

        yield return new WaitUntil(
            () => !temperatureSystem.IsRepairing()
        );

        isRepairing = false;

        if (!temperatureSystem.IsRepaired())
            yield break;

        isRepaired = true;

        ShipRepairState.SetFixed(repairId, true);

        Debug.Log("Repair fixed: " + repairId);
    }
}