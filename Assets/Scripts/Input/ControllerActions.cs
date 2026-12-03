using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Input actions shared by gamepad and Meta Quest 3 (Touch Plus) controllers via OpenXR.
 * XR bindings use OpenXR usages, so any OpenXR controller profile enabled for the build
 * target (Oculus Touch, Meta Quest Touch Plus) maps onto them.
 *
 *  Action         Gamepad                       Quest 3
 *  Move           left stick                    left thumbstick
 *  Look           right stick                   right thumbstick
 *  Vertical       L shoulder (-) / R (+)        left grip (-) / right grip (+)
 *  Roll           L trigger (-) / R (+)         left trigger (-) / right trigger (+)
 *  CycleUI        button North                  Y
 *  ToggleBubbles  button West                   X
 *  GenerateCave   button South                  A
 *  Pause          Start                         Menu (left)
 *  Calibrate      -                             right thumbstick click
 */
public static class ControllerActions
{
    private const string LeftXR = "<XRController>{LeftHand}/";
    private const string RightXR = "<XRController>{RightHand}/";

    private static InputActionMap map;

    public static InputAction Move { get { Init(); return move; } }
    public static InputAction Look { get { Init(); return look; } }
    public static InputAction Vertical { get { Init(); return vertical; } }
    public static InputAction Roll { get { Init(); return roll; } }
    public static InputAction CycleUI { get { Init(); return cycleUI; } }
    public static InputAction ToggleBubbles { get { Init(); return toggleBubbles; } }
    public static InputAction GenerateCave { get { Init(); return generateCave; } }
    public static InputAction Pause { get { Init(); return pause; } }
    public static InputAction Calibrate { get { Init(); return calibrate; } }

    private static InputAction move, look, vertical, roll, cycleUI, toggleBubbles, generateCave, pause, calibrate;

    // Reset statics when entering Play mode with domain reload disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        if (map != null)
        {
            map.Disable();
            map.Dispose();
        }
        map = null;
    }

    private static void Init()
    {
        if (map != null) return;

        map = new InputActionMap("Flight");

        move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
        move.AddBinding("<Gamepad>/leftStick");
        move.AddBinding(LeftXR + "{Primary2DAxis}");

        look = map.AddAction("Look", InputActionType.Value, expectedControlLayout: "Vector2");
        look.AddBinding("<Gamepad>/rightStick");
        look.AddBinding(RightXR + "{Primary2DAxis}");

        vertical = map.AddAction("Vertical", InputActionType.Value, expectedControlLayout: "Axis");
        vertical.AddCompositeBinding("1DAxis")
            .With("Negative", "<Gamepad>/leftShoulder")
            .With("Positive", "<Gamepad>/rightShoulder");
        vertical.AddCompositeBinding("1DAxis")
            .With("Negative", LeftXR + "{Grip}")
            .With("Positive", RightXR + "{Grip}");

        roll = map.AddAction("Roll", InputActionType.Value, expectedControlLayout: "Axis");
        roll.AddCompositeBinding("1DAxis")
            .With("Negative", "<Gamepad>/leftTrigger")
            .With("Positive", "<Gamepad>/rightTrigger");
        roll.AddCompositeBinding("1DAxis")
            .With("Negative", LeftXR + "{Trigger}")
            .With("Positive", RightXR + "{Trigger}");

        cycleUI = map.AddAction("CycleUI", InputActionType.Button);
        cycleUI.AddBinding("<Gamepad>/buttonNorth");
        cycleUI.AddBinding(LeftXR + "{SecondaryButton}");

        toggleBubbles = map.AddAction("ToggleBubbles", InputActionType.Button);
        toggleBubbles.AddBinding("<Gamepad>/buttonWest");
        toggleBubbles.AddBinding(LeftXR + "{PrimaryButton}");

        generateCave = map.AddAction("GenerateCave", InputActionType.Button);
        generateCave.AddBinding("<Gamepad>/buttonSouth");
        generateCave.AddBinding(RightXR + "{PrimaryButton}");

        pause = map.AddAction("Pause", InputActionType.Button);
        pause.AddBinding("<Gamepad>/start");
        pause.AddBinding(LeftXR + "{MenuButton}");

        calibrate = map.AddAction("Calibrate", InputActionType.Button);
        calibrate.AddBinding(RightXR + "{Primary2DAxisClick}");

        map.Enable();
    }
}
