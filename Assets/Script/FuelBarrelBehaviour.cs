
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

    [Header("Optional Visual Indicators")]
    public GameObject fullIndicator;
    public GameObject emptyIndicator;

    [Header("Audio")]
    public AudioSource fuelTransferSound;

    private bool hasFuel = true;

    void Start()
    {
        UpdateBarrelAppearance();
    }

    public void TryUseBarrel()
    {
        if (!hasFuel)
            return;

        if (mainTank == null)
        {
            Debug.LogWarning(
                "Fuel barrel has no main tank assigned!",
                this
            );

            return;
        }

        if (!mainTank.NeedsRefill())
            return;

        float amountAdded =
            mainTank.AddFuel(fuelPerUse);

        if (amountAdded <= 0f)
            return;

        // Play fuel transfer sound
        if (fuelTransferSound != null)
        {
            fuelTransferSound.Play();
        }

        hasFuel = false;

        UpdateBarrelAppearance();

        Debug.Log(
            "Fuel barrel used: " + barrelId
        );
    }

    private void UpdateBarrelAppearance()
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

    public bool HasFuel()
    {
        return hasFuel;
    }
}
