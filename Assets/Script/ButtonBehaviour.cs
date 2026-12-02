using UnityEngine;
using System.Collections;

public class ButtonBehaviour : MonoBehaviour
{
    [Header("Repair ID")]
    public string repairId = "Power";

    [Header("Materials")]
    public Material redMaterial;
    public Material greenMaterial;

    [Header("Systems")]
    public FlickerBehaviour[] powerZones;
    public ScreedOffBehaviour[] screenZones;
    public GameObject[] objectsToActivate;

    [Header("Audio")]
    public AudioSource powerOnSound;
    public float powerOnDelay = 0.5f;

    private bool isRestoring = false;
    private Renderer objectRenderer;
    private bool isFixed;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();

        isFixed = ShipRepairState.IsFixed(repairId);

        UpdateAppearance();

        if (isFixed)
        {
            RestoreSystems();
        }
    }

    public void PressButton()
    {
        if (isFixed || isRestoring)
            return;

        StartCoroutine(RestorePowerRoutine());
    }

    private IEnumerator RestorePowerRoutine()
    {
        isRestoring = true;

        if (powerOnSound != null)
        {
            powerOnSound.Play();
        }

        yield return new WaitForSeconds(powerOnDelay);

        isFixed = true;

        RestoreSystems();
        UpdateAppearance();

        ShipRepairState.SetFixed(repairId, true);

        isRestoring = false;

        Debug.Log("Repair fixed: " + repairId);
    }

    void UpdateAppearance()
    {
        if (objectRenderer == null)
            return;

        if (isFixed && greenMaterial != null)
        {
            objectRenderer.material = greenMaterial;
        }
        else if (!isFixed && redMaterial != null)
        {
            objectRenderer.material = redMaterial;
        }
    }

    void RestoreSystems()
    {
        foreach (FlickerBehaviour zone in powerZones)
        {
            if (zone != null)
                zone.RestorePower();
        }

        foreach (ScreedOffBehaviour zone in screenZones)
        {
            if (zone != null)
                zone.TurnScreensOn();
        }

        foreach (GameObject obj in objectsToActivate)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}