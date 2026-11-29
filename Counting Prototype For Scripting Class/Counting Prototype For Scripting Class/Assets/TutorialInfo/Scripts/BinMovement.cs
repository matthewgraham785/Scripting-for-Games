using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BinMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float minZ = -3f;
    [SerializeField] private float maxZ = 3f;

    private Rigidbody binBody;
    private float moveDirection;

    private void Awake()
    {
        binBody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        moveDirection = 0f;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.rightArrowKey.isPressed)
        {
            moveDirection += 1f;
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            moveDirection -= 1f;
        }
    }

    private void FixedUpdate()
    {
        if (moveDirection == 0f)
        {
            return;
        }

        Vector3 nextPosition = binBody.position;
        float distance = moveDirection * moveSpeed * Time.fixedDeltaTime;
        nextPosition.z = Mathf.Clamp(nextPosition.z + distance, minZ, maxZ);

        binBody.MovePosition(nextPosition);
    }
}