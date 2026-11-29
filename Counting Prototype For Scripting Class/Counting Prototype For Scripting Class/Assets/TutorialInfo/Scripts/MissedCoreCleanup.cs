using UnityEngine;

public class MissedCoreCleanup : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody coreBody = collision.rigidbody;

        if (coreBody != null && coreBody.CompareTag("Core"))
        {
            Destroy(coreBody.gameObject);
        }
    }
}