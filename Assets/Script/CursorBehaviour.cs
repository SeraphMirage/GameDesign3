using UnityEngine;

public class CursorBehaviour : MonoBehaviour
{
    public static bool IsHoveringInteractable = false;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnGUI()
    {
        float size = 60f;

        GUIStyle crosshairStyle = new GUIStyle(GUI.skin.label);

        crosshairStyle.fontSize = 32;
        crosshairStyle.alignment = TextAnchor.MiddleCenter;

        crosshairStyle.normal.textColor =
            IsHoveringInteractable ? Color.green : Color.white;

        float x = (Screen.width - size) / 2;
        float y = (Screen.height - size) / 2;

        GUI.Label(
            new Rect(x, y, size, size),
            "+",
            crosshairStyle
        );
    }
}
