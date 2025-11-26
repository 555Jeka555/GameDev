using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [System.Serializable]
    public class LevelData
    {
        public Transform levelContainer;
        public float planningTime = 10f;
        public Vector3 trainStartPosition;
    }

    [Header("Level Settings")]
    public List<LevelData> levels;
    public int currentLevelIndex = 0;

    [Header("References")]
    public Transform train;
    public GameManager gameManager;

    void Start()
    {
        LoadLevel(currentLevelIndex);
    }

    public void LoadLevel(int levelIndex)
    {
        // Скрываем все уровни
        foreach (LevelData level in levels)
        {
            if (level.levelContainer != null)
                level.levelContainer.gameObject.SetActive(false);
        }

        // Показываем текущий уровень
        if (levelIndex >= 0 && levelIndex < levels.Count)
        {
            levels[levelIndex].levelContainer.gameObject.SetActive(true);
            currentLevelIndex = levelIndex;

            // Настраиваем время планирования
            gameManager.planningTime = levels[levelIndex].planningTime;

            // Позиционируем поезд
            if (train != null)
                train.position = levels[levelIndex].trainStartPosition;

            // Обновляем UI уровня
            UpdateLevelUI();
        }
    }

    public void LoadNextLevel()
    {
        int nextLevel = currentLevelIndex + 1;
        if (nextLevel < levels.Count)
        {
            LoadLevel(nextLevel);
            gameManager.StartLevel();
        }
        else
        {
            // Все уровни пройдены
            Debug.Log("Все уровни пройдены!");
            gameManager.winPanel.SetActive(true);
        }
    }

    public void RestartCurrentLevel()
    {
        LoadLevel(currentLevelIndex);
        gameManager.StartLevel();
    }

    void UpdateLevelUI()
    {
        if (gameManager.levelText != null)
            gameManager.levelText.text = $"Уровень: {currentLevelIndex + 1}";
    }
}