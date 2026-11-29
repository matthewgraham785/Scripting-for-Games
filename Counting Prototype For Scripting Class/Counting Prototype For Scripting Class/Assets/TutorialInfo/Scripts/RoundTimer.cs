using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RoundTimer : MonoBehaviour
{
    [SerializeField] private Text timerText;
    [SerializeField] private CoreSpawner coreSpawner;
    [SerializeField] private Counter counter;
    [SerializeField] private float roundDuration = 30f;
    [SerializeField] private GameObject restartButton;

    private float timeRemaining;

    private void Start()
    {
        timeRemaining = roundDuration;
        UpdateTimerText();
        restartButton.SetActive(false);
    }

    private void Update()
    {
        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        UpdateTimerText();

        if (timeRemaining <= 0f)
        {
            counter.enabled = false;
            coreSpawner.StopSpawning();
            restartButton.SetActive(true);
            enabled = false;
        }
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = $"Time: {seconds}";
    }
    public void RestartRound()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}