
using UnityEngine;
using TMPro;

public class FuelTankBehaviour : MonoBehaviour
{
    [Header("Main Tank Identification")]
    public string tankId = "Top_FuelTank_01";

    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float startingFuel = 0f;

    [Header("Fuel Consumption")]
    public bool consumeFuel = true;
    public float fuelConsumptionRate = 0.1f;

    [Header("Monster Sabotage")]
    public float sabotageFuelLoss = 20f;
    public float leakDrainRate = 1f;

    [Header("Optional Fuel Display")]
    public TMP_Text fuelText;

    private float currentFuel;
    private bool isLeaking;
    private bool initialized;

    private float saveTimer;

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        maxFuel = Mathf.Max(1f, maxFuel);

        currentFuel = PlayerPrefs.GetFloat(
            "FuelTank_" + tankId,
            startingFuel
        );

        currentFuel = Mathf.Clamp(
            currentFuel,
            0f,
            maxFuel
        );

        isLeaking = PlayerPrefs.GetInt(
            "FuelLeak_" + tankId,
            0
        ) == 1;

        initialized = true;

        // Synchronize with the ship repair
        // and monster sabotage systems.
        ShipRepairState.SetFixed(
            tankId,
            currentFuel > 0f && !isLeaking
        );

        UpdateFuelDisplay();
    }

    // ------------------------------------
    // UPDATE
    // ------------------------------------

    void Update()
    {
        float previousFuel = currentFuel;

        // Normal ship fuel consumption.
        if (consumeFuel && currentFuel > 0f)
        {
            currentFuel -=
                Mathf.Max(0f, fuelConsumptionRate)
                * Time.deltaTime;
        }

        // Monster-damaged tank leaks faster.
        if (isLeaking && currentFuel > 0f)
        {
            currentFuel -=
                Mathf.Max(0f, leakDrainRate)
                * Time.deltaTime;
        }

        currentFuel = Mathf.Clamp(
            currentFuel,
            0f,
            maxFuel
        );

        // If the tank runs empty,
        // mark the fuel system as broken.
        if (previousFuel > 0f &&
            currentFuel <= 0f)
        {
            ShipRepairState.SetFixed(
                tankId,
                false
            );

            Debug.Log(
                "Main fuel tank is empty!"
            );
        }

        UpdateFuelDisplay();

        // Save while fuel is consumed.
        saveTimer += Time.deltaTime;

        if (saveTimer >= 2f)
        {
            saveTimer = 0f;
            SaveFuel();
        }
    }

    // ------------------------------------
    // RECEIVE FUEL FROM A BARREL
    // ------------------------------------

    public float AddFuel(float amount)
    {
        if (!initialized)
            return 0f;

        if (amount <= 0f)
            return 0f;

        float previousFuel = currentFuel;

        currentFuel = Mathf.Clamp(
            currentFuel + amount,
            0f,
            maxFuel
        );

        float amountAdded =
            currentFuel - previousFuel;

        if (amountAdded <= 0f)
            return 0f;

        // Refilling also repairs the leak.
        if (isLeaking)
        {
            isLeaking = false;

            Debug.Log(
                "Fuel leak repaired by refilling!"
            );
        }

        // Enable future monster sabotage.
        ShipRepairState.SetFixed(
            tankId,
            true
        );

        UpdateFuelDisplay();
        SaveFuel();

        Debug.Log(
            "Main fuel tank received " +
            amountAdded +
            " fuel. Current fuel: " +
            currentFuel
        );

        return amountAdded;
    }

    // ------------------------------------
    // MONSTER SABOTAGE
    // ------------------------------------

    public void SabotageTank()
    {
        if (!initialized || isLeaking)
            return;

        isLeaking = true;

        // Monster destroys some fuel.
        currentFuel = Mathf.Clamp(
            currentFuel -
            Mathf.Max(0f, sabotageFuelLoss),
            0f,
            maxFuel
        );

        ShipRepairState.SetFixed(
            tankId,
            false
        );

        UpdateFuelDisplay();
        SaveFuel();

        Debug.Log(
            "MONSTER SABOTAGED MAIN FUEL TANK!"
        );
    }

    // ------------------------------------
    // FUEL DRAIN
    // ------------------------------------

    public void DrainFuel(float amount)
    {
        float previousFuel = currentFuel;

        currentFuel = Mathf.Clamp(
            currentFuel - Mathf.Max(0f, amount),
            0f,
            maxFuel
        );

        if (previousFuel > 0f &&
            currentFuel <= 0f)
        {
            ShipRepairState.SetFixed(
                tankId,
                false
            );
        }

        UpdateFuelDisplay();
        SaveFuel();
    }

    // ------------------------------------
    // FUEL INFORMATION
    // ------------------------------------

    public float GetCurrentFuel()
    {
        return currentFuel;
    }

    public float GetFuelPercentage()
    {
        return (currentFuel / maxFuel) * 100f;
    }

    public bool NeedsRefill()
    {
        return currentFuel < maxFuel;
    }

    public bool IsLeaking()
    {
        return isLeaking;
    }

    // ------------------------------------
    // OPTIONAL DISPLAY
    // ------------------------------------

    void UpdateFuelDisplay()
    {
        if (fuelText == null)
            return;

        int percentage =
            Mathf.RoundToInt(
                GetFuelPercentage()
            );

        if (isLeaking)
        {
            fuelText.text =
                "FUEL LEAK!\nFUEL: " +
                percentage + "%";
        }
        else if (percentage <= 25)
        {
            fuelText.text =
                "LOW FUEL!\nFUEL: " +
                percentage + "%";
        }
        else
        {
            fuelText.text =
                "FUEL: " +
                percentage + "%";
        }
    }

    // ------------------------------------
    // SAVE FUEL
    // ------------------------------------

    void SaveFuel()
    {
        if (!initialized)
            return;

        PlayerPrefs.SetFloat(
            "FuelTank_" + tankId,
            currentFuel
        );

        PlayerPrefs.SetInt(
            "FuelLeak_" + tankId,
            isLeaking ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    // ------------------------------------
    // CLEANUP
    // ------------------------------------

    void OnDisable()
    {
        if (Application.isPlaying)
        {
            SaveFuel();
        }
    }
}
