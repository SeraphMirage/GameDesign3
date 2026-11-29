
using UnityEngine;
using System.Collections;

public class WireRepairBehaviour : MonoBehaviour
{
    [Header("Repair ID")]
    public string repairId;

    [Header("Repair Settings")]
    public Transform repairedPosition;
    public float repairSpeed = 3f;

    private bool isRepaired = false;
    private bool isRepairing = false;

    private Vector3 brokenPosition;
    private Quaternion brokenRotation;

    // ------------------------------------
    // START
    // ------------------------------------

    void Awake()
    {
        // Save the original disconnected position.
        brokenPosition = transform.position;
        brokenRotation = transform.rotation;
    }

    void Start()
    {
        isRepaired = ShipRepairState.IsFixed(repairId);

        if (isRepaired && repairedPosition != null)
        {
            transform.SetPositionAndRotation(
                repairedPosition.position,
                repairedPosition.rotation
            );
        }
    }

    // ------------------------------------
    // REPAIR WIRE
    // ------------------------------------

    public void RepairWire()
    {
        if (isRepaired ||
            isRepairing ||
            repairedPosition == null)
            return;

        StartCoroutine(RepairRoutine());
    }

    private IEnumerator RepairRoutine()
    {
        isRepairing = true;

        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        Vector3 targetPosition = repairedPosition.position;
        Quaternion targetRotation = repairedPosition.rotation;

        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * repairSpeed;

            float t = Mathf.Clamp01(progress);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            transform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        transform.SetPositionAndRotation(
            targetPosition,
            targetRotation
        );

        isRepaired = true;
        isRepairing = false;

        ShipRepairState.SetFixed(repairId, true);
    }

    // ------------------------------------
    // MONSTER SABOTAGE
    // ------------------------------------

    public void BreakWire()
    {
        StopAllCoroutines();

        isRepairing = false;
        isRepaired = false;

        // Return the wire to its broken position.
        transform.SetPositionAndRotation(
            brokenPosition,
            brokenRotation
        );

        // Save the wire as broken.
        ShipRepairState.SetFixed(repairId, false);

        Debug.Log(
            "Monster broke wire: " + repairId
        );
    }
}
