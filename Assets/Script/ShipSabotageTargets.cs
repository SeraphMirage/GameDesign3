
using UnityEngine;
using UnityEngine.Events;

public class ShipSabotageTarget : MonoBehaviour
{
    [Header("Repair Identification")]
    public string repairId;

    [Tooltip("Top Deck or Bottom Deck")]
    public string thisDeck = "Top Deck";

    [Header("Sabotage")]
    public bool canBeSabotaged = true;

    [Header("When Monster Breaks This")]
    public UnityEvent onSabotaged;

    // ------------------------------------
    // REPAIR STATUS
    // ------------------------------------

    public bool IsRepaired()
    {
        return ShipRepairState.IsFixed(repairId);
    }

    // ------------------------------------
    // MONSTER SABOTAGE
    // ------------------------------------

    public bool Sabotage()
    {
        if (!canBeSabotaged)
            return false;

        if (string.IsNullOrEmpty(repairId))
            return false;

        // Only break completed repairs.
        if (!IsRepaired())
            return false;

        // Save the damaged condition.
        ShipRepairState.SetFixed(
            repairId,
            false
        );

        // Notify the machine to reset
        // its appearance and behavior.
        if (onSabotaged != null)
            onSabotaged.Invoke();

        Debug.Log(
            "MONSTER SABOTAGED: " +
            repairId
        );

        return true;
    }
}
