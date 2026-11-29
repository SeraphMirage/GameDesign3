
using UnityEngine;

[RequireComponent(typeof(MonsterBehaviour))]
public class MonsterSabotageBehaviour : MonoBehaviour
{
    [Header("Sabotage Settings")]
    public float sabotageDistance = 2f;
    public float sabotageCooldown = 60f;
    public float initialDelay = 15f;

    [Header("Monster Behavior")]
    public bool sabotageOnlyWhilePatrolling = true;

    private MonsterBehaviour monster;
    private float nextSabotageTime;
    private float checkTimer;

    // ------------------------------------
    // START
    // ------------------------------------

    void Start()
    {
        monster = GetComponent<MonsterBehaviour>();

        nextSabotageTime =
            Time.time + initialDelay;
    }

    // ------------------------------------
    // UPDATE
    // ------------------------------------

    void Update()
    {
        if (monster == null)
            return;

        if (!monster.IsMonsterPresent())
            return;

        if (sabotageOnlyWhilePatrolling &&
            !monster.IsPatrolling())
            return;

        if (Time.time < nextSabotageTime)
            return;

        // Check once per second.
        checkTimer += Time.deltaTime;

        if (checkTimer < 1f)
            return;

        checkTimer = 0f;

        TrySabotageNearbySystem();
    }

    // ------------------------------------
    // FIND NEARBY MACHINERY
    // ------------------------------------

    void TrySabotageNearbySystem()
    {
        ShipSabotageTarget[] targets =
            FindObjectsByType<ShipSabotageTarget>(
                FindObjectsSortMode.None
            );

        ShipSabotageTarget closestTarget = null;

        float closestDistance =
            sabotageDistance;

        foreach (ShipSabotageTarget target in targets)
        {
            if (target == null)
                continue;

            if (target.thisDeck != monster.thisDeck)
                continue;

            if (!target.IsRepaired())
                continue;

            float distance =
                Vector3.Distance(
                    transform.position,
                    target.transform.position
                );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestTarget = target;
            }
        }

        if (closestTarget == null)
            return;

        if (closestTarget.Sabotage())
        {
            nextSabotageTime =
                Time.time + sabotageCooldown;

            Debug.Log(
                "Monster broke a ship system on " +
                monster.thisDeck
            );
        }
    }
}
