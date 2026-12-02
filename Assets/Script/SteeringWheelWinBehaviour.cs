
using UnityEngine;
using UnityEngine.SceneManagement;

public class SteeringWheelWinBehaviour : MonoBehaviour
{
    [Header("Player Interaction")]
    public float interactionDistance = 3f;

    [Header("Winning Scene")]
    public string victorySceneName = "VictoryScreen";

    void Update()
    {
        // Left Mouse Click
        if (!Input.GetMouseButtonDown(0))
            return;

        Camera cam = Camera.main;

        if (cam == null)
            return;

        // Shoot a ray from the center white dot.
        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ))
        {
            // Recognize the wheel or its child parts.
            SteeringWheelWinBehaviour wheel =
                hit.collider.GetComponentInParent
                    <SteeringWheelWinBehaviour>();

            if (wheel != this)
                return;

            Debug.Log("Player set sail! Victory!");

            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(victorySceneName);
        }
    }
}
