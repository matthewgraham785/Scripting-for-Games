using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera firstCamera;
    [SerializeField] private Camera secondCamera;

    private bool usingFirstCamera = true;

    private void Start()
    {
        ApplyCameraSelection();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            usingFirstCamera = !usingFirstCamera;
            ApplyCameraSelection();
        }
    }

    private void ApplyCameraSelection()
    {
        firstCamera.gameObject.SetActive(usingFirstCamera);
        secondCamera.gameObject.SetActive(!usingFirstCamera);
    }
}