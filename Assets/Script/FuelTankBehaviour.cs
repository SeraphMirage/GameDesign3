
using UnityEngine;
using TMPro;

public class FuelTankBehaviour : MonoBehaviour
{
    [Header("Main Tank Identification")]
    public string tankId = "Top_FuelTank_01";

    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float startingFuel = 0f;

    [Header("Optional Fuel Display")]
    public TMP_Text fuelText;

    private float currentFuel;
    private bool initialized;

    void Start()
    {
        maxFuel = Mathf.Max(1f, maxFuel);

        currentFuel = Mathf.Clamp(
            startingFuel, 0f, maxFuel
        );

        initialized = true;

        UpdateRepairState();
        UpdateFuelDisplay();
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

        Debug.Log("Current fuel: " + currentFuel);

        return amountAdded;
    }

    private void UpdateRepairState()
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

    private void UpdateFuelDisplay()
    {
        if (fuelText == null)
            return;

        int percentage = Mathf.RoundToInt(
            GetFuelPercentage()
        );

        if (currentFuel >= maxFuel)
        {
            fuelText.text =
                "FUEL: 100%\nSYSTEM ONLINE";
        }
        else if (percentage <= 25)
        {
            fuelText.text =
                "LOW FUEL!\nFUEL: " + percentage + "%";
        }
        else
        {
            fuelText.text =
                "FUEL: " + percentage + "%";
        }
    }
}
