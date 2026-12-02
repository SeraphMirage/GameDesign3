
using UnityEngine;
using System.Collections.Generic;

public class DeckStatusManager : MonoBehaviour
{
    public static DeckStatusManager Instance;

    [Header("Monster Tracking")]
    public string monsterDeck = "Top Deck";
    public float deckChangeInterval = 25f;

    [Header("Deck Change Status")]
    public bool deckChangePending = false;

    [Header("Top Deck Required Repairs")]
    public string[] topDeckRepairIds =
    {
        "RedWire",
        "BlackWire",
        "GreenWire",
        "Fuel Tank"
    };

    [Header("Bottom Deck Required Repairs")]
    public string[] bottomDeckRepairIds =
    {
        "PowerButton",
        "Bottom Deck Computer",
        "Bottom_Temperature_01",
        "LeakingPipe"
    };

    private float timer;

    private Dictionary<string, bool> deckStatus =
        new Dictionary<string, bool>();

    private readonly string[] availableDecks =
    {
        "Top Deck",
        "Bottom Deck"
    };

    private Dictionary<string, int> lastSpawnIndices =
        new Dictionary<string, int>();

    private Dictionary<string, MonsterBehaviour>
        loadedMonsters =
        new Dictionary<string, MonsterBehaviour>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        deckStatus["Top Deck"] = true;
        deckStatus["Bottom Deck"] = true;
    }

    void Start()
    {
        Debug.Log(
            "Monster currently on: " + monsterDeck
        );
    }

    void Update()
    {
        if (deckChangePending)
        {
            if (!HasLoadedMonsterOnCurrentDeck())
            {
                CompleteDeckChange();
            }

            return;
        }

        timer += Time.deltaTime;

        if (timer >= deckChangeInterval)
        {
            RequestDeckChange();
        }
    }

    // ------------------------------------
    // MONSTER REGISTRATION
    // ------------------------------------

    public void RegisterMonster(
        string deckName,
        MonsterBehaviour monster)
    {
        if (monster == null)
            return;

        loadedMonsters[deckName] = monster;
    }

    public void UnregisterMonster(
        string deckName,
        MonsterBehaviour monster)
    {
        if (loadedMonsters.TryGetValue(
            deckName,
            out MonsterBehaviour registered))
        {
            if (registered == monster)
            {
                loadedMonsters.Remove(deckName);
            }
        }
    }

    bool HasLoadedMonsterOnCurrentDeck()
    {
        if (loadedMonsters.TryGetValue(
            monsterDeck,
            out MonsterBehaviour monster))
        {
            return monster != null &&
                   monster.isActiveAndEnabled;
        }

        return false;
    }

    // ------------------------------------
    // MONSTER DECK CHANGING
    // ------------------------------------

    public void RequestDeckChange()
    {
        if (deckChangePending)
            return;

        deckChangePending = true;

        Debug.Log(
            "Deck change pending. " +
            "Monster will finish its activity."
        );

        if (!HasLoadedMonsterOnCurrentDeck())
        {
            CompleteDeckChange();
        }
    }

    public bool IsDeckChangePending()
    {
        return deckChangePending;
    }

    public void CompleteDeckChange()
    {
        if (!deckChangePending)
            return;

        string oldDeck = monsterDeck;

        List<string> choices =
            new List<string>();

        foreach (string deck in availableDecks)
        {
            if (deck != monsterDeck)
            {
                choices.Add(deck);
            }
        }

        if (choices.Count == 0)
        {
            deckChangePending = false;
            timer = 0f;
            return;
        }

        monsterDeck =
            choices[Random.Range(0, choices.Count)];

        deckChangePending = false;
        timer = 0f;

        Debug.Log(
            "Monster finished activity and moved " +
            "from " + oldDeck +
            " to " + monsterDeck
        );
    }

    public void MoveMonsterToAnotherDeck()
    {
        RequestDeckChange();
    }

    public bool IsMonsterOnDeck(string deckName)
    {
        return monsterDeck == deckName;
    }

    public string GetMonsterDeck()
    {
        return monsterDeck;
    }

    // ------------------------------------
    // RANDOM SPAWN TRACKING
    // ------------------------------------

    public int GetRandomSpawnIndex(
        string deckName,
        int spawnCount)
    {
        if (spawnCount <= 0)
            return -1;

        int lastIndex = -1;

        lastSpawnIndices.TryGetValue(
            deckName,
            out lastIndex
        );

        int randomIndex =
            Random.Range(0, spawnCount);

        if (spawnCount > 1 &&
            randomIndex == lastIndex)
        {
            randomIndex =
                (randomIndex + Random.Range(
                    1,
                    spawnCount
                )) % spawnCount;
        }

        lastSpawnIndices[deckName] =
            randomIndex;

        return randomIndex;
    }

    // ------------------------------------
    // ORIGINAL DECK STATUS
    // ------------------------------------

    public bool IsDeckWorking(string deckName)
    {
        if (deckStatus.ContainsKey(deckName))
            return deckStatus[deckName];

        return true;
    }

    public void SetDeckStatus(
        string deckName,
        bool working)
    {
        deckStatus[deckName] = working;
    }

    // ------------------------------------
    // REPAIR TRACKING
    // ------------------------------------

    private string[] GetRepairIds(string deckName)
    {
        if (deckName == "Top Deck")
            return topDeckRepairIds;

        if (deckName == "Bottom Deck" ||
            deckName == "LabDeck2")
            return bottomDeckRepairIds;

        return null;
    }

    public int GetTotalRepairCount(string deckName)
    {
        string[] ids = GetRepairIds(deckName);

        if (ids == null)
            return 0;

        HashSet<string> uniqueIds =
            new HashSet<string>();

        foreach (string id in ids)
        {
            if (!string.IsNullOrWhiteSpace(id))
                uniqueIds.Add(id);
        }

        return uniqueIds.Count;
    }

    public int GetBrokenRepairCount(string deckName)
    {
        string[] ids = GetRepairIds(deckName);

        if (ids == null)
            return 0;

        HashSet<string> uniqueIds =
            new HashSet<string>();

        foreach (string id in ids)
        {
            if (!string.IsNullOrWhiteSpace(id))
                uniqueIds.Add(id);
        }

        int broken = 0;

        foreach (string id in uniqueIds)
        {
            if (!ShipRepairState.IsFixed(id))
            {
                broken++;
            }
        }

        return broken;
    }

    public int GetFixedRepairCount(string deckName)
    {
        return GetTotalRepairCount(deckName) -
               GetBrokenRepairCount(deckName);
    }

    public bool AreAllRepairsFixed(string deckName)
    {
        return GetTotalRepairCount(deckName) > 0 &&
               GetBrokenRepairCount(deckName) == 0;
    }
}
