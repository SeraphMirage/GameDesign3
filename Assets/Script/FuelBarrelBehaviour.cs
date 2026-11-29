
using UnityEngine;
using System;

public class FuelBarrelBehaviour : MonoBehaviour
{
    [Header("Barrel Identification")]
    public string barrelId = "Top_Barrel_01";

    [Header("Main Fuel Tank")]
    public FuelTankBehaviour mainTank;

    [Header("Fuel Supply")]
    public float fuelPerUse = 25f;

    [Header("Fuel Regeneration")]
    public float regenerationTime = 120f;

    [Header("Player Interaction")]
    public Transform player;
    public float interactionDistance = 3f;

    [Header("Optional Visual Indicators")]
    public GameObject fullIndicator;
    public GameObject emptyIndicator;

    private bool hasFuel = true;
    private long refillTimeTicks = 0;

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        FindPlayer();

        LoadBarrelState();

        CheckRegeneration();

        UpdateBarrelAppearance();
    }

    // ------------------------------------
    // UPDATE
    // ------------------------------------

    void Update()
    {
        CheckRegeneration();

        if (player == null)
            FindPlayer();

        if (player == null)
            return;

        if (!hasFuel)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            TryUseBarrel();
        }
    }

    // ------------------------------------
    // USE FUEL BARREL
    // ------------------------------------

    void TryUseBarrel()
    {
        if (mainTank == null)
        {
            Debug.LogWarning(
                "Fuel barrel has no main tank assigned!",
                this
            );
            return;
        }

        Camera cam = Camera.main;

        if (cam == null)
            return;

        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        RaycastHit hit;

        if (!Physics.Raycast(
            ray,
            out hit,
            interactionDistance
        ))
            return;

        FuelBarrelBehaviour target =
            hit.collider.GetComponentInParent
                <FuelBarrelBehaviour>();

        // Only use the barrel being looked at.
        if (target != this)
            return;

        float distance = Vector3.Distance(
            player.position,
            hit.point
        );

        if (distance > interactionDistance)
            return;

        if (!mainTank.NeedsRefill())
        {
            Debug.Log(
                "Main fuel tank is already full!"
            );
            return;
        }

        // Transfer one charge to the tank.
        float amountAdded =
            mainTank.AddFuel(fuelPerUse);

        // Don't empty this barrel if the
        // main tank accepted no fuel.
        if (amountAdded <= 0f)
            return;

        EmptyBarrel();

        Debug.Log(
            "Player used fuel barrel: " +
            barrelId +
            ". Transferred: " +
            amountAdded
        );
    }

    // ------------------------------------
    // EMPTY BARREL
    // ------------------------------------

    void EmptyBarrel()
    {
        hasFuel = false;

        // Save the future refill time.
        DateTime refillTime =
            DateTime.UtcNow.AddSeconds(
                Mathf.Max(0f, regenerationTime)
            );

        refillTimeTicks = refillTime.Ticks;

        SaveBarrelState();
        UpdateBarrelAppearance();

        Debug.Log(
            "Barrel empty. Regenerating: " +
            barrelId
        );
    }

    // ------------------------------------
    // REGENERATE FUEL
    // ------------------------------------

    void CheckRegeneration()
    {
        if (hasFuel)
            return;

        if (refillTimeTicks <= 0)
        {
            RefillBarrel();
            return;
        }

        if (DateTime.UtcNow.Ticks >=
            refillTimeTicks)
        {
            RefillBarrel();
        }
    }

    void RefillBarrel()
    {
        hasFuel = true;
        refillTimeTicks = 0;

        SaveBarrelState();
        UpdateBarrelAppearance();

        Debug.Log(
            "Fuel barrel regenerated: " +
            barrelId
        );
    }

    // ------------------------------------
    // PLAYER
    // ------------------------------------

    void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    // ------------------------------------
    // BARREL APPEARANCE
    // ------------------------------------

    void UpdateBarrelAppearance()
    {
        if (fullIndicator != null)
        {
            fullIndicator.SetActive(hasFuel);
        }

        if (emptyIndicator != null)
        {
            emptyIndicator.SetActive(!hasFuel);
        }
    }

    // ------------------------------------
    // BARREL STATUS
    // ------------------------------------

    public bool HasFuel()
    {
        return hasFuel;
    }

    public float GetTimeUntilRefill()
    {
        if (hasFuel)
            return 0f;

        if (refillTimeTicks <= 0)
            return 0f;

        long remainingTicks =
            refillTimeTicks -
            DateTime.UtcNow.Ticks;

        if (remainingTicks <= 0)
            return 0f;

        return (float)TimeSpan.FromTicks(
            remainingTicks
        ).TotalSeconds;
    }

    // ------------------------------------
    // SAVE
    // ------------------------------------

    void SaveBarrelState()
    {
        PlayerPrefs.SetInt(
            "FuelBarrelFull_" + barrelId,
            hasFuel ? 1 : 0
        );

        PlayerPrefs.SetString(
            "FuelBarrelTime_" + barrelId,
            refillTimeTicks.ToString()
        );

        PlayerPrefs.Save();
    }

    // ------------------------------------
    // LOAD
    // ------------------------------------

    void LoadBarrelState()
    {
        hasFuel = PlayerPrefs.GetInt(
            "FuelBarrelFull_" + barrelId,
            1
        ) == 1;

        string savedTime =
            PlayerPrefs.GetString(
                "FuelBarrelTime_" + barrelId,
                "0"
            );

        if (!long.TryParse(
            savedTime,
            out refillTimeTicks))
        {
            refillTimeTicks = 0;
        }
    }
}
