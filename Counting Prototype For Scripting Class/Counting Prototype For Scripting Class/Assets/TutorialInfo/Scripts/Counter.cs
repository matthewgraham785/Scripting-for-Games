using UnityEngine;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    public Text CounterText;

    private int count;

    private void Start()
    {
        UpdateCounterText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }
        Rigidbody coreBody = other.attachedRigidbody;

        if (coreBody == null || !coreBody.CompareTag("Core"))
        {
            return;
        }

        GameObject core = coreBody.gameObject;

        if (!core.activeInHierarchy)
        {
            return;
        }

        core.SetActive(false);
        count++;
        UpdateCounterText();
        Destroy(core);
    }

    private void UpdateCounterText()
    {
        CounterText.text = $"Cores collected: {count}";
    }
}