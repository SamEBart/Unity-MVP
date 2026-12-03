
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private InputAction interactInput;

    public Camera playerCamera;
    public float interactDistance = 3f;

    private void Start()
    {
        interactInput = InputSystem.actions.FindAction("Interact");

        if (interactInput == null)
        {
            Debug.LogError("Interact action could not be found!");
        }
    }

    private void Update()
    {
        if (playerCamera == null || interactInput == null)
            return;

        if (interactInput.WasPressedThisFrame())
        {
            Ray ray = playerCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                Door door = hit.collider.GetComponentInParent<Door>();
                LockObject obj = hit.collider.GetComponentInParent<LockObject>();

                if (door != null)
                {
                    door.Open();
                }

                if (obj != null)
                {
                    obj.Use();
                }
            }
        }
    }
}
