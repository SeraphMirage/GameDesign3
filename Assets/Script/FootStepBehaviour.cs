using UnityEngine;

public class FootStepBehaviour : MonoBehaviour
{
    public Rigidbody playerRigidbody;
    public AudioSource footstepSource;

    public float minimumSpeed = 0.5f;

    private void Update()
    {
        if (playerRigidbody == null ||
            footstepSource == null)
            return;

        Vector3 velocity = playerRigidbody.linearVelocity;
        velocity.y = 0f;

        bool hasMovementInput =
            Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
            Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;

        bool isMoving =
            hasMovementInput &&
            velocity.magnitude > minimumSpeed;

        if (isMoving)
        {
            if (!footstepSource.isPlaying)
                footstepSource.Play();
        }
        else
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
        }
    }
}
