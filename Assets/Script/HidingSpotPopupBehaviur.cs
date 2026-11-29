using UnityEngine;
using TMPro;

public class HidingSpotPopupBehaviour : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Popup UI")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    [Header("Detection")]
    public float checkDistance = 2f;

    void Start()
    {
        FindPlayer();
        HidePopup();
    }

    void Update()
    {
        if (player == null)
            FindPlayer();

        if (player == null)
        {
            HidePopup();
            return;
        }

        // If player is currently hidden,
        // always show exit message.
        if (HidingSpotBehaviour.IsPlayerHidden(player))
        {
            ShowPopup(
                "HIDING\n" +
                "PRESS E TO EXIT"
            );
            return;
        }

        CheckForHidingSpot();
    }

    void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    void CheckForHidingSpot()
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

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            checkDistance
        ))
        {
            HidingSpotBehaviour hidingSpot =
                hit.collider.GetComponentInParent
                <HidingSpotBehaviour>();

            if (hidingSpot != null)
            {
                float distance = Vector3.Distance(
                    player.position,
                    hidingSpot.transform.position
                );

                if (distance <= hidingSpot.interactionDistance)
                {
                    ShowPopup(
                        "HIDING SPOT\n" +
                        "PRESS E TO HIDE"
                    );
                    return;
                }
            }
        }

        HidePopup();
    }

    void ShowPopup(string message)
    {
        if (popupPanel == null || popupText == null)
            return;

        popupPanel.SetActive(true);
        popupText.text = message;
    }

    void HidePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }
}