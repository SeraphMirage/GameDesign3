
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShipRepairUIBehaviour : MonoBehaviour
{
    [Header("Ship Status Display")]
    public TMP_Text deckStatusText;

    [Header("Deck Buttons")]
    public Button topDeckButton;
    public Button bottomDeckButton;

    [Header("Top Deck Repair Names (Optional)")]
    public string[] topDeckRepairIds;
    public string[] topDeckRepairNames;

    [Header("Bottom Deck Repair Names (Optional)")]
    public string[] bottomDeckRepairIds;
    public string[] bottomDeckRepairNames;

    private string hoveredDeck = "";

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        SetupHoverButtons();
        UpdateShipStatus();
    }

    // ------------------------------------
    // UPDATE
    // ------------------------------------

    void Update()
    {
        UpdateShipStatus();
    }

    // ------------------------------------
    // BUTTON HOVER SETUP
    // ------------------------------------

    void SetupHoverButtons()
    {
        SetupButton(topDeckButton, "Top Deck");
        SetupButton(bottomDeckButton, "Bottom Deck");
    }

    void SetupButton(Button button, string deck)
    {
        if (button == null)
            return;

        ShipRepairHoverTarget hover =
            button.GetComponent<ShipRepairHoverTarget>();

        if (hover == null)
        {
            hover = button.gameObject
                .AddComponent<ShipRepairHoverTarget>();
        }

        hover.Setup(this, deck);
    }

    // ------------------------------------
    // HOVER EVENTS
    // ------------------------------------

    public void SetHoveredDeck(string deck)
    {
        hoveredDeck = deck;
        UpdateShipStatus();
    }

    public void ClearHoveredDeck(string deck)
    {
        if (hoveredDeck == deck)
        {
            hoveredDeck = "";
            UpdateShipStatus();
        }
    }

    // ------------------------------------
    // GET REGISTERED REPAIRS
    // ------------------------------------

    string[] GetRequiredRepairs(string deck)
    {
        DeckStatusManager manager =
            DeckStatusManager.Instance;

        if (manager == null)
            return null;

        if (deck == "Top Deck")
            return manager.topDeckRepairIds;

        if (deck == "Bottom Deck" ||
            deck == "LabDeck2")
            return manager.bottomDeckRepairIds;

        return null;
    }

    // ------------------------------------
    // COUNT UNIQUE REPAIRS
    // ------------------------------------

    List<string> GetUniqueRepairs(string deck)
    {
        List<string> result =
            new List<string>();

        string[] repairIds =
            GetRequiredRepairs(deck);

        if (repairIds == null)
            return result;

        HashSet<string> usedIds =
            new HashSet<string>();

        foreach (string id in repairIds)
        {
            if (string.IsNullOrWhiteSpace(id))
                continue;

            if (usedIds.Add(id))
                result.Add(id);
        }

        return result;
    }

    int CountBroken(string deck)
    {
        int broken = 0;

        foreach (string id in GetUniqueRepairs(deck))
        {
            if (!ShipRepairState.IsFixed(id))
                broken++;
        }

        return broken;
    }

    // ------------------------------------
    // UPDATE DISPLAY
    // ------------------------------------

    public void UpdateShipStatus()
    {
        if (deckStatusText == null)
            return;

        deckStatusText.richText = true;

        if (DeckStatusManager.Instance == null)
        {
            deckStatusText.text =
                "<color=yellow>" +
                "SHIP STATUS UNAVAILABLE\n" +
                "DeckStatusManager missing." +
                "</color>";

            return;
        }

        if (hoveredDeck == "Top Deck")
        {
            ShowDeckDetails("Top Deck");
        }
        else if (hoveredDeck == "Bottom Deck")
        {
            ShowDeckDetails("Bottom Deck");
        }
        else
        {
            ShowOverview();
        }
    }

    // ------------------------------------
    // SHIP OVERVIEW
    // ------------------------------------

    void ShowOverview()
    {
        int topBroken =
            CountBroken("Top Deck");

        int bottomBroken =
            CountBroken("Bottom Deck");

        deckStatusText.text =
            "<b>SHIP SYSTEM STATUS</b>\n\n" +
            "<b>TOP DECK</b>\n" +
            GetShortStatus("Top Deck", topBroken) +
            "\n\n" +
            "<b>BOTTOM DECK</b>\n" +
            GetShortStatus("Bottom Deck", bottomBroken) +
            "\n\n" +
            "<color=yellow>" +
            "Hover over a deck to view repairs." +
            "</color>";
    }

    // ------------------------------------
    // SHORT STATUS MESSAGE
    // ------------------------------------

    string GetShortStatus(string deck, int broken)
    {
        int total =
            GetUniqueRepairs(deck).Count;

        if (total == 0)
        {
            return
                "<color=yellow>" +
                "NO REPAIRS REGISTERED" +
                "</color>";
        }

        if (broken == 0)
        {
            return
                "<color=green>" +
                "ALL SYSTEMS OPERATIONAL" +
                "</color>";
        }

        string word =
            broken == 1 ? "SYSTEM" : "SYSTEMS";

        return
            "<color=red>" +
            broken + " " + word +
            " BROKEN</color>";
    }

    // ------------------------------------
    // HOVERED DECK DETAILS
    // ------------------------------------

    void ShowDeckDetails(string deck)
    {
        List<string> ids =
            GetUniqueRepairs(deck);

        int broken =
            CountBroken(deck);

        int fixedCount =
            ids.Count - broken;

        string result =
            "<b>" + deck.ToUpper() + "</b>\n\n";

        result +=
            "REPAIRED: " +
            fixedCount +
            " / " +
            ids.Count +
            "\n\n";

        if (ids.Count == 0)
        {
            result +=
                "<color=yellow>" +
                "NO REPAIRS REGISTERED" +
                "</color>\n";
        }
        else if (broken == 0)
        {
            result +=
                "<color=green>" +
                "ALL SYSTEMS OPERATIONAL" +
                "</color>\n";
        }
        else
        {
            result +=
                "<color=red>WARNING: " +
                broken +
                " SYSTEMS BROKEN</color>\n\n";

            foreach (string id in ids)
            {
                if (ShipRepairState.IsFixed(id))
                    continue;

                string repairName =
                    GetRepairName(deck, id);

                result +=
                    "<color=yellow>• </color>" +
                    repairName +
                    "\n";
            }
        }

        result +=
            "\n" +
            GetMonsterStatus(deck);

        deckStatusText.text = result;
    }

    // ------------------------------------
    // OPTIONAL REPAIR NAMES
    // ------------------------------------

    string GetRepairName(string deck, string id)
    {
        string[] ids =
            deck == "Top Deck"
            ? topDeckRepairIds
            : bottomDeckRepairIds;

        string[] names =
            deck == "Top Deck"
            ? topDeckRepairNames
            : bottomDeckRepairNames;

        if (ids != null && names != null)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                if (ids[i] == id &&
                    i < names.Length &&
                    !string.IsNullOrWhiteSpace(names[i]))
                {
                    return names[i];
                }
            }
        }

        return id.Replace("_", " ");
    }

    // ------------------------------------
    // MONSTER WARNING
    // ------------------------------------

    string GetMonsterStatus(string deck)
    {
        DeckStatusManager manager =
            DeckStatusManager.Instance;

        if (manager == null)
        {
            return
                "<color=yellow>" +
                "MONSTER LOCATION UNKNOWN" +
                "</color>";
        }

        if (manager.IsMonsterOnDeck(deck))
        {
            return
                "<color=red>" +
                "WARNING: MONSTER DETECTED" +
                "</color>";
        }

        return
            "<color=green>" +
            "NO MONSTER DETECTED" +
            "</color>";
    }
}

// ------------------------------------
// BUTTON HOVER DETECTION
// ------------------------------------

public class ShipRepairHoverTarget :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private ShipRepairUIBehaviour repairUI;
    private string deckName;

    public void Setup(
        ShipRepairUIBehaviour ui,
        string deck)
    {
        repairUI = ui;
        deckName = deck;
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (repairUI != null)
        {
            repairUI.SetHoveredDeck(deckName);
        }
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        if (repairUI != null)
        {
            repairUI.ClearHoveredDeck(deckName);
        }
    }
}
