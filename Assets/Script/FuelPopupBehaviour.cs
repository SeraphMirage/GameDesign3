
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

        float fuel = mainTank.GetCurrentFuel();
        float percentage = mainTank.GetFuelPercentage();

        string text =
            "<b>MAIN FUEL TANK</b>\n\n" +
            "Fuel Level: " +
            Mathf.FloorToInt(percentage) +
            "%\n" +
            "Fuel Amount: " +
            fuel.ToString("F1") +
            " / " +
            mainTank.maxFuel.ToString("F1") +
            "\n\n";

        if (!mainTank.NeedsRefill())
        {
            text +=
                "<color=green>TANK FULL</color>\n" +
                "Fuel system operational.";
        }
        else if (percentage <= 25f)
        {
            text +=
                "<color=yellow>LOW FUEL!</color>\n" +
                "Locate fuel barrels.";
        }
        else
        {
            text +=
                "<color=yellow>REFILL REQUIRED</color>\n" +
                "Locate remaining fuel barrels.";
        }

        ShowPopup(text);
    }

    // ------------------------------------
    // BARREL INFO
    // ------------------------------------

    void ShowBarrelInfo(FuelBarrelBehaviour barrel)
    {
        string text =
            "<b>FUEL BARREL</b>\n\n";

        if (barrel.HasFuel())
        {
            text +=
                "<color=#83B99C>FUEL AVAILABLE</color>\n" +
                "Fuel Amount: " +
                barrel.fuelPerUse.ToString("F0") +
                " units.\n\n";

            if (mainTank != null &&
                !mainTank.NeedsRefill())
            {
                text +=
                    "<color=#D6C69A>MAIN TANK FULL</color>";
            }
            else
            {
                text +=
                    "<color=#D6C69A>LEFT CLICK</color> " +
                    "to transfer fuel.";
            }
        }
        else
        {
            text +=
                "<color=#C76B65>BARREL EMPTY</color>\n\n" +
                "Fuel already transferred.";
        }

        if (mainTank != null)
        {
            text +=
                "\n\nMain Tank Fuel: " +
                Mathf.FloorToInt(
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
