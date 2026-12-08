
using TMPro;
using UnityEngine;
using System.Collections;

public class TempControlBehaviour : MonoBehaviour
{
    [Header("Temperature Display")]
    public TMP_Text temperatureText;
    public TMP_Text statusText;

    [Header("Repair Settings")]
    public float repairDelay = 3f;

    [Header("Audio")]
    public AudioSource repairSound;

    private bool isRepairing = false;
    private bool isRepaired = false;

    void Start()
    {
        UpdateDisplay();
    }

    private void Awake()
    {
        Debug.Log("TempControlBehaviour is active on: " + gameObject.name);
    }

    public bool IsRepairing()
    {
        return isRepairing;
    }

    public bool IsRepaired()
    {
        return isRepaired;
    }

    public void RepairSystem()
    {
        if (isRepaired || isRepairing)
            return;

        StartCoroutine(RepairRoutine());
    }

    private IEnumerator RepairRoutine()
    {
        isRepairing = true;

        if (repairSound != null)
        {
            repairSound.Play();
        }

        yield return new WaitForSeconds(
            repairDelay
        );

        isRepaired = true;
        isRepairing = false;

        UpdateDisplay();
    }

    public void RestoreSavedRepair()
    {
        StopAllCoroutines();

        isRepairing = false;
        isRepaired = true;

        UpdateDisplay();
    }


    public void BreakSystem()
    {
        StopAllCoroutines();

        if (repairSound != null)
        {
            repairSound.Stop();
        }

        isRepairing = false;
        isRepaired = false;

        UpdateDisplay();

        Debug.Log(
            "Temperature system broken by monster!"
        );
    }

    void UpdateDisplay()
    {
        if (isRepaired)
        {
            if (temperatureText != null)
            {
                temperatureText.text = "2°C";
            }

            if (statusText != null)
            {
                statusText.text = "SYSTEM ONLINE";
            }
        }
        else
        {
            if (temperatureText != null)
            {
                temperatureText.text = "+18°C";
            }

            if (statusText != null)
            {
                statusText.text = "SYSTEM FAILURE";
            }
        }
    }
}
