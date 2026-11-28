using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    // Movement tuning (editable in Inspector)
    [SerializeField]
    private float speed = 5.0f;
    [SerializeField]
    private float turnSpeed = 5.0f;
    // Input action exposed in Inspector (WASD)
    [SerializeField]
    private InputAction MoveAction;
    // Current input value (x=left/right, y=forward/backward) kept private for internal use
    private Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    // Update is called once per frame
    void FixedUpdate()
    {
      //Read the 2d vector from the MoveAction (x: Horizontal, y: Vertical)
      moveInput = MoveAction.ReadValue<Vector2>();
      //Move forward/back along local Z using y component
      transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
      //Move around local Y (yaw) using x component
      transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime * moveInput.x); 
    }
}
