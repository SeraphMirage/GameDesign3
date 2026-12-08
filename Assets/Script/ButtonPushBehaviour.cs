using UnityEngine;

public class ButtonPushBehaviour : MonoBehaviour
{
      public Camera playerCamera;
    public float interactDistance = 3f;

    private void Update()
    {
        if (playerCamera == null)
        {
            CursorBehaviour.IsHoveringInteractable = false;
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        bool hitSomething = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactDistance
        );

        // UPDATE CROSSHAIR COLOR
        CursorBehaviour.IsHoveringInteractable =
            hitSomething && IsInteractable(hit.collider);

        // ONLY INTERACT WHEN CLICKED
        if (!Input.GetMouseButtonDown(0)) return;
        if (!hitSomething) return;

        // POWER BUTTON
        ButtonBehaviour powerButton =
            hit.collider.GetComponentInParent<ButtonBehaviour>();

        if (powerButton != null)
        {
            powerButton.PressButton();
            return;
        }

        // TEMPERATURE BUTTON
        TempControlBehaviour tempButton =
            hit.collider.GetComponentInParent<TempControlBehaviour>();

        if (tempButton != null)
        {
            tempButton.RepairSystem();
            return;
        }

        // COMPUTER INTERACTION
        ComputerInteractionBehaviour computer =
            hit.collider.GetComponentInParent<ComputerInteractionBehaviour>();

        if (computer != null)
        {
            computer.EnterComputer();
            return;
        }

        // VALVE INTERACTION
        CWRotationBevahiour valve =
            hit.collider.GetComponentInParent<CWRotationBevahiour>();

        if (valve != null)
        {
            valve.RotateClockwise();
            return;
        }

        // HINGE INTERACTION
        HingeBehaviour hinge =
            hit.collider.GetComponentInParent<HingeBehaviour>();

        if (hinge != null)
        {
            hinge.RotateHinge();
            return;
        }

        // WIRE REPAIR
        WireRepairBehaviour wire =
            hit.collider.GetComponentInParent<WireRepairBehaviour>();

        if (wire != null)
        {
            wire.RepairWire();
            return;
        }

        // FUEL BARREL
        FuelBarrelBehaviour barrel =
            hit.collider.GetComponentInParent<FuelBarrelBehaviour>();

        if (barrel != null)
        {
            barrel.TryUseBarrel();
            return;
        }

        // WIN
        WinBehaviour steeringWheel =
            hit.collider.GetComponentInParent<WinBehaviour>();

        if (steeringWheel != null)
        {
            steeringWheel.TryWin();
            return;
        }
    }

    private bool IsInteractable(Collider target)
    {
        return
            target.GetComponentInParent<ButtonBehaviour>() != null ||
            target.GetComponentInParent<TempControlBehaviour>() != null ||
            target.GetComponentInParent<ComputerInteractionBehaviour>() != null ||
            target.GetComponentInParent<CWRotationBevahiour>() != null ||
            target.GetComponentInParent<HingeBehaviour>() != null ||
            target.GetComponentInParent<WireRepairBehaviour>() != null ||
            target.GetComponentInParent<FuelBarrelBehaviour>() != null ||
            target.GetComponentInParent<WinBehaviour>() != null;
    }
}
