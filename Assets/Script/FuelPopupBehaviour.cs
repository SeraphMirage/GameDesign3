
using UnityEngine;
using TMPro;

public class FuelPopupBehaviour : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Main Fuel Tank")]
    public FuelTankBehaviour mainTank;

    [Header("Fuel Barrels")]
    public FuelBarrelBehaviour[] fuelBarrels;

    [Header("Popup UI")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    [Header("Detection")]
    public float interactionDistance = 3f;

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        FindPlayer();
        HidePopup();
    }

    // ------------------------------------
    // UPDATE
    // ------------------------------------

    void Update()
    {
        if (player == null)
            FindPlayer();

        if (player == null)
        {
            HidePopup();
            return;
        }

        CheckPlayerAim();
    }

    // ------------------------------------
    // FIND PLAYER
    // ------------------------------------

    void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // ------------------------------------
    // CHECK CENTER DOT AIM
    // ------------------------------------

    void CheckPlayerAim()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            HidePopup();
            return;
        }

        // Ray starts from the exact center
        // of the player's camera.
        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit hit;

        if (!Physics.Raycast(
            ray,
            out hit,
            interactionDistance
        ))
        {
            HidePopup();
            return;
        }

        // Only show when the player is
        // close enough to the hit object.
        if (Vector3.Distance(
            player.position,
            hit.point
        ) > interactionDistance)
        {
            HidePopup();
            return;
        }

        // ------------------------------------
        // CHECK FUEL BARREL
        // ------------------------------------

        FuelBarrelBehaviour barrel =
            hit.collider.GetComponentInParent
                <FuelBarrelBehaviour>();

        if (barrel != null &&
            IsRegisteredBarrel(barrel))
        {
            ShowBarrelInfo(barrel);
            return;
        }

        // ------------------------------------
        // CHECK MAIN FUEL TANK
        // ------------------------------------

        FuelTankBehaviour tank =
            hit.collider.GetComponentInParent
                <FuelTankBehaviour>();

        if (tank != null && tank == mainTank)
        {
            ShowMainTankInfo();
            return;
        }

        // Looking at something else.
        HidePopup();
    }

    // ------------------------------------
    // VERIFY REGISTERED BARREL
    // ------------------------------------

    bool IsRegisteredBarrel(
        FuelBarrelBehaviour barrel)
    {
        if (fuelBarrels == null)
            return false;

        foreach (FuelBarrelBehaviour registered
            in fuelBarrels)
        {
            if (registered == barrel)
                return true;
        }

        return false;
    }

    // ------------------------------------
    // MAIN TANK INFO
    // ------------------------------------

    void ShowMainTankInfo()
    {
        if (mainTank == null)
        {
            HidePopup();
            return;
        }

        float fuel =
            mainTank.GetCurrentFuel();

        float percentage =
            mainTank.GetFuelPercentage();

        string text =
            "<b>MAIN FUEL TANK</b>\n\n" +
            "Fuel Remaining: " +
            Mathf.CeilToInt(percentage) +
            "%\n" +
            "Fuel Amount: " +
            fuel.ToString("F1") +
            " / " +
            mainTank.maxFuel.ToString("F1") +
            "\n\n";

        if (mainTank.IsLeaking())
        {
            text +=
                "<color=red>WARNING: FUEL LEAK!</color>\n" +
                "Refill required!";
        }
        else if (percentage <= 25f)
        {
            text +=
                "<color=yellow>LOW FUEL!</color>\n" +
                "Find a fuel barrel.";
        }
        else if (!mainTank.NeedsRefill())
        {
            text +=
                "<color=green>TANK FULL</color>";
        }
        else
        {
            text +=
                "<color=green>FUEL SYSTEM ACTIVE</color>";
        }

        ShowPopup(text);
    }

    // ------------------------------------
    // BARREL INFO
    // ------------------------------------

    void ShowBarrelInfo(
        FuelBarrelBehaviour barrel)
    {
        string text =
            "<b>FUEL BARREL</b>\n";

        if (barrel.HasFuel())
        {
            text +=
                "<color=green>FUEL AVAILABLE</color>\n" +
                "One fuel charge ready.\n";

            if (mainTank != null &&
                !mainTank.NeedsRefill())
            {
                text +=
                    "<color=yellow>MAIN TANK FULL</color>";
            }
            else
            {
                text +=
                    "<color=yellow>LEFT CLICK</color> " +
                    "to transfer fuel.";
            }
        }
        else
        {
            float remaining =
                barrel.GetTimeUntilRefill();

            int totalSeconds =
                Mathf.CeilToInt(remaining);

            int minutes =
                totalSeconds / 60;

            int seconds =
                totalSeconds % 60;

            text +=
                "<color=red>BARREL EMPTY</color>\n\n" +
                "Refill available in:\n" +
                "<color=yellow>" +
                minutes.ToString("00") +
                ":" +
                seconds.ToString("00") +
                "</color>";
        }

        if (mainTank != null)
        {
            text +=
                "\nMain Tank Fuel: " +
                Mathf.CeilToInt(
                    mainTank.GetFuelPercentage()
                ) +
                "%";
        }

        ShowPopup(text);
    }

    // ------------------------------------
    // SHOW POPUP
    // ------------------------------------

    void ShowPopup(string message)
    {
        if (popupPanel == null ||
            popupText == null)
            return;

        if (!popupPanel.activeSelf)
        {
            popupPanel.SetActive(true);
        }

        popupText.text = message;
    }

    // ------------------------------------
    // HIDE POPUP
    // ------------------------------------

    void HidePopup()
    {
        if (popupPanel != null &&
            popupPanel.activeSelf)
        {
            popupPanel.SetActive(false);
        }
    }
}
