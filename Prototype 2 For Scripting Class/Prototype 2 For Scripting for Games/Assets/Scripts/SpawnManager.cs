using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefab;
    public InputAction spawnAction;
    private float spawnRangeX = 20;
    private float spawnRangeZ = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            //Randomly generate animal index and spawn position
            Vector3 spawnPosition = new Vector3(
                Random.Range(-spawnRangeX, spawnRangeX),
                0, spawnRangeZ);
                int animalIndex = Random.Range(0, animalPrefab.Length);
            Instantiate(animalPrefab[animalIndex], spawnPosition, animalPrefab[animalIndex].transform.rotation);
        }
        
    }
}
