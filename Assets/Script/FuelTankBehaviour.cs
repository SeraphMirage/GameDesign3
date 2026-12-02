using UnityEngine;
using TMPro;

public class FuelTankBehaviour : MonoBehaviour
{
    [Header("Main Tank Identification")]
    public string tankId = "Fuel tank";

    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float startingFuel = 0f;

    [Header("Fuel Consumption")]
    public bool consumeFuel = true;
    public float fuelConsumptionRate = 0.1f;

    [Header("Optional Fuel Display")]
    public TMP_Text fuelText;

    private float currentFuel;
    private float saveTimer;
    private bool initialized;

    void Start()
    {

        maxFuel = Mathf.Max(1f, maxFuel);

        // TEMPORARY: Clear fuel saved from old playtests.
        PlayerPrefs.DeleteKey("FuelTank_" + tankId);

        currentFuel = PlayerPrefs.GetFloat(
            "FuelTank_" + tankId,
            startingFuel
        );

        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);

        initialized = true;

        UpdateRepairState();
        UpdateFuelDisplay();
    }

    void Update()
    {
        if (!initialized)
            return;

        float previousFuel = currentFuel;

        if (consumeFuel && currentFuel > 0f)
        {
            currentFuel -=
                Mathf.Max(0f, fuelConsumptionRate) *
                Time.deltaTime;
        }

        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);

        if (Mathf.Abs(previousFuel - currentFuel) > 0.001f)
        {
            UpdateRepairState();
            UpdateFuelDisplay();
        }

        saveTimer += Time.deltaTime;

        if (saveTimer >= 2f)
        {
            saveTimer = 0f;
            SaveFuel();
        }
    }

    public float AddFuel(float amount)
    {
        if (!initialized || amount <= 0f)
            return 0f;

        float previousFuel = currentFuel;

        currentFuel = Mathf.Clamp(
            currentFuel + amount,
            0f,
            maxFuel
        );

        float amountAdded = currentFuel - previousFuel;

        UpdateRepairState();
        UpdateFuelDisplay();
        SaveFuel();

        Debug.Log("Repair updated: " + tankId + " | Fuel: " + currentFuel);

        return amountAdded;
    }

    void UpdateRepairState()
    {
        ShipRepairState.SetFixed(
            tankId,
            currentFuel >= maxFuel
        );
    }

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

    void UpdateFuelDisplay()
    {
        if (fuelText == null)
            return;

        int percentage =
            Mathf.RoundToInt(GetFuelPercentage());

        if (currentFuel >= maxFuel)
        {
            fuelText.text = "FUEL: 100%\nSYSTEM ONLINE";
        }
        else if (percentage <= 25)
        {
            fuelText.text = "LOW FUEL!\nFUEL: " + percentage + "%";
        }
        else
        {
            fuelText.text = "FUEL: " + percentage + "%";
        }
    }

    void SaveFuel()
    {
        PlayerPrefs.SetFloat(
            "FuelTank_" + tankId,
            currentFuel
        );

        PlayerPrefs.Save();
    }

    void OnDisable()
    {
        if (Application.isPlaying)
        {
            SaveFuel();
        }
    }
}