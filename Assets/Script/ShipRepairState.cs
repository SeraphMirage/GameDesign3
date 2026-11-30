
using System.Collections.Generic;
using UnityEngine;

public static class ShipRepairState
{
    private static Dictionary<string, bool> repairStates =
        new Dictionary<string, bool>();

    // Reset when entering Play Mode
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        repairStates.Clear();
    }

    public static bool IsFixed(string repairId)
    {
        if (string.IsNullOrEmpty(repairId))
            return false;

        return repairStates.TryGetValue(
            repairId, out bool isFixed) && isFixed;
    }

    public static void SetFixed(
        string repairId, bool fixedStatus)
    {
        if (string.IsNullOrEmpty(repairId))
        {
            Debug.LogWarning(
                "A repair object has no Repair ID!");
            return;
        }

        repairStates[repairId] = fixedStatus;

        Debug.Log(
            repairId + " is now " +
            (fixedStatus ? "FIXED" : "BROKEN")
        );
    }

    public static int CountBroken(string[] repairIds)
    {
        if (repairIds == null)
            return 0;

        int brokenCount = 0;

        foreach (string repairId in repairIds)
        {
            if (!string.IsNullOrEmpty(repairId) &&
                !IsFixed(repairId))
            {
                brokenCount++;
            }
        }

        return brokenCount;
    }

    public static void ResetRepair(string repairId)
    {
        if (string.IsNullOrEmpty(repairId))
            return;

        repairStates.Remove(repairId);
    }

    public static void ResetAllRepairs()
    {
        repairStates.Clear();
    }
}
