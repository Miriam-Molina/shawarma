
using UnityEngine;
using UnityEngine.InputSystem;
using Oculus.Interaction.Locomotion;

public class NavigationModeSwitcher : MonoBehaviour
{
    [SerializeField] private MovingSetting movingSetting;

    private bool teleportMode = false;

    private void Start()
    {
        SetMode(false);
    }

    private void Update()
    {
        // Detectar la pulsacion de la tecla C
        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            SetMode(!teleportMode);
        }
    }

    private void SetMode(bool useTeleport)
    {
        teleportMode = useTeleport;

        if (teleportMode)
        {
            movingSetting.ControllerMovement.Value =
                MovingSetting.MovementStyle.Teleport;

            Debug.Log("Modo Teleport activado");
        }
        else
        {
            movingSetting.ControllerMovement.Value =
                MovingSetting.MovementStyle.Slide;

            Debug.Log("Modo Slide activado");
        }
    }
}
