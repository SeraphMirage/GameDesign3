using UnityEngine;

public class ButtonPushBehaviour : MonoBehaviour
{
    public Camera playerCamera;
    public float interactDistance = 3f;

    private void Update()
    {
        if (playerCamera == null) return;

        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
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

            //FUEL BARREL
            FuelBarrelBehaviour barrel = hit.collider.GetComponentInParent<FuelBarrelBehaviour>();

            if (barrel != null)
            {
                barrel.TryUseBarrel();
                return;
            }
            //WIN 
            WinBehaviour steeringWheel = hit.collider.GetComponentInParent<WinBehaviour>();

            if (steeringWheel != null)
            {
                steeringWheel.TryWin();
                return;
            }

        }
    }
}
