using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public float planningTime = 10f;
    public bool isPlanningPhase = true;
    public bool gameRunning = true;

    [Header("UI References")]
    public Text timerText;
    public Text levelText;
    public GameObject winPanel;
    public GameObject losePanel;

    private float currentTime;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        StartLevel();
    }

    public void StartLevel()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        gameRunning = true;
        StartPlanningPhase();
    }

    void StartPlanningPhase()
    {
        isPlanningPhase = true;
        currentTime = planningTime;
        UpdateUI();
        StartCoroutine(PlanningTimer());
    }

    IEnumerator PlanningTimer()
    {
        while (currentTime > 0 && isPlanningPhase && gameRunning)
        {
            currentTime -= Time.deltaTime;
            UpdateUI();
            yield return null;
        }

        if (isPlanningPhase && gameRunning)
            StartTrainMovement();
    }

    void StartTrainMovement()
    {
        isPlanningPhase = false;
        TrainController train = FindObjectOfType<TrainController>();
        if (train != null)
            train.StartMoving();
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = $"Время: {Mathf.CeilToInt(currentTime)}с";
    }

    public void TrainReachedStation()
    {
        if (!gameRunning) return;

        gameRunning = false;
        winPanel.SetActive(true);
    }

    public void TrainCrashed()
    {
        if (!gameRunning) return;

        gameRunning = false;
        losePanel.SetActive(true);
    }

    public void NextLevel()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
            levelManager.LoadNextLevel();
    }

    public void RestartLevel()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
            levelManager.RestartCurrentLevel();
    }
}