
using UnityEngine;

public class MonsterKillBehaviour : MonoBehaviour
{
    [Header("Kill Settings")]
    public bool instantKill = true;

    private bool hasKilledPlayer = false;

    void OnEnable()
    {
        hasKilledPlayer = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryKillPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryKillPlayer(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryKillPlayer(collision.collider);
    }

    private void TryKillPlayer(Collider other)
    {
        if (!instantKill)
            return;

        if (hasKilledPlayer)
            return;

        if (other == null)
            return;

        PlayerDeathBehaviour playerDeath =
            other.GetComponentInParent<PlayerDeathBehaviour>();

        if (playerDeath == null)
            return;

        if (!playerDeath.CompareTag("Player"))
            return;

        hasKilledPlayer = true;

        Debug.Log(
            "Monster caught the Player! Instant Kill!"
        );

        playerDeath.Die();
    }

    public void ResetKill()
    {
        hasKilledPlayer = false;
    }
}
