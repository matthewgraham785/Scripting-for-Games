using UnityEngine;

public class CoreSpawner : MonoBehaviour
{
    [SerializeField] private GameObject corePrefab;
    [SerializeField] private Transform[] dropPoints;
    [SerializeField] private float dropInterval = 1.5f;

    private void Start()
    {
        InvokeRepeating(nameof(DropCore), 0.5f, dropInterval);
    }

    private void DropCore()
    {
        int index = Random.Range(0, dropPoints.Length);
        Transform dropPoint = dropPoints[index];

        Instantiate(corePrefab, dropPoint.position, Quaternion.identity);
    }
    public void StopSpawning()
    {
        CancelInvoke(nameof(DropCore));
    }
}