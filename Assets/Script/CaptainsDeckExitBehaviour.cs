
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CaptainsDeckExitBehaviour : MonoBehaviour
{
    [Header("Top Deck Required Repairs")]
    public string[] topDeckRepairIds;

    [Header("Bottom Deck Required Repairs")]
    public string[] bottomDeckRepairIds;

    [Header("Player Interaction")]
    public float interactionDistance = 4f;

    [Header("Captain Deck UI")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    private Renderer[] doorRenderers;
    private Collider[] doorColliders;
    private bool isUnlocked;

    void Start()
    {
        // Only affect the physical door.
        doorRenderers = GetComponents<Renderer>();
        doorColliders = GetComponents<Collider>();

        isUnlocked = false;
        SetDoorVisible(true);

        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    void Update()
    {
        int total = CountTotalRepairs();
        int broken = CountBrokenRepairs();
        int fixedCount = total - broken;

        // Do not unlock if no repairs have been registered.
        if (total > 0 && broken == 0)
        {
            if (!isUnlocked)
            {
                isUnlocked = true;
                SetDoorVisible(false);

                Debug.Log("Captain Deck Door unlocked!");
            }

            HidePopup();
            return;
        }

        // Lock again if a required system becomes broken.
        if (isUnlocked)
        {
            isUnlocked = false;
            SetDoorVisible(true);
        }

        CheckPlayerAim(total, fixedCount, broken);
    }

    int CountTotalRepairs()
    {
        return GetUniqueIds().Count;
    }

    int CountBrokenRepairs()
    {
        int count = 0;

        foreach (string id in GetUniqueIds())
        {
            if (!ShipRepairState.IsFixed(id))
                count++;
        }

        return count;
    }

    HashSet<string> GetUniqueIds()
    {
        HashSet<string> ids = new HashSet<string>();

        AddIds(ids, topDeckRepairIds);
        AddIds(ids, bottomDeckRepairIds);

        return ids;
    }

    void AddIds(HashSet<string> ids, string[] source)
    {
        if (source == null)
            return;

        foreach (string id in source)
        {
            if (!string.IsNullOrWhiteSpace(id))
                ids.Add(id);
        }
    }

    void SetDoorVisible(bool visible)
    {
        foreach (Renderer r in doorRenderers)
        {
            if (r != null)
                r.enabled = visible;
        }

        foreach (Collider c in doorColliders)
        {
            if (c != null && !c.isTrigger)
                c.enabled = visible;
        }
    }

    void CheckPlayerAim(int total, int fixedCount, int broken)
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            HidePopup();
            return;
        }

        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance)
            && hit.collider.gameObject == gameObject)
        {
            ShowPopup(
                "<b>CAPTAIN'S DECK</b>\n" +
                "<color=red>ACCESS DENIED</color>\n\n" +
                "TOTAL REPAIRS: " + total + "\n" +
                "<color=green>FIXED: " + fixedCount + "</color>\n" +
                "<color=red>BROKEN: " + broken + "</color>\n\n" +
                "Complete all repairs to unlock."
            );
        }
        else
        {
            HidePopup();
        }
    }

    void ShowPopup(string message)
    {
        if (popupPanel == null || popupText == null)
            return;

        popupText.text = message;
        popupPanel.SetActive(true);
    }

    void HidePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    // ------------------------------------
    // REPAIR STATUS DEBUGGING
    // ------------------------------------

    [ContextMenu("Check All Captain Deck Repairs")]
    public void CheckAllCaptainDeckRepairs()
    {
        HashSet<string> repairIds = GetUniqueIds();

        Debug.Log(
            "CAPTAIN DECK: Tracking " +
            repairIds.Count +
            " unique repairs."
        );

        foreach (string id in repairIds)
        {
            bool isFixed =
                ShipRepairState.IsFixed(id);

            Debug.Log(
                "Repair ID: " + id +
                " | Status: " +
                (isFixed ? "FIXED" : "BROKEN")
            );
        }
    }

}
