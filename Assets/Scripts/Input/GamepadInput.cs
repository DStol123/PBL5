using UnityEngine;

public class GamepadInput : MonoBehaviour
{
    [SerializeField] private CameraMovement cameraMovement;
    [SerializeField] private bool inUse;

    private Vector3 moveInput;
    private Vector3 lookInput;

    private void Update()
    {
        // Skip when neither a gamepad nor an XR controller is bound, so other input sources aren't overwritten.
        if (!inUse || ControllerActions.Move.controls.Count == 0) return;

        ReadInput();
        ApplyInput();
    }

    private void ReadInput()
    {
        Vector2 leftStickInput = ControllerActions.Move.ReadValue<Vector2>();

        float verticalInput = ControllerActions.Vertical.ReadValue<float>();

        moveInput = new Vector3(
            leftStickInput.x,
            verticalInput,
            leftStickInput.y);


        Vector2 rightStickInput = ControllerActions.Look.ReadValue<Vector2>();

        float rollInput = ControllerActions.Roll.ReadValue<float>();

        lookInput = new Vector3(
            -rightStickInput.y,
            rightStickInput.x,
            -rollInput
            );
    }

    private void ApplyInput()
    {
        //Debug.Log("Applying Gamepad Input: " + moveInput + " + " + lookInput);
        cameraMovement.Acceleration = moveInput;
        cameraMovement.AngularVelocity = lookInput;
    }

    public bool InUse
    {
        get { return inUse; }
        set { inUse = value; }
    }
}
