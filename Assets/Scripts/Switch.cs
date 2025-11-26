using UnityEngine;

public class Switch : MonoBehaviour
{
    [Header("Switch Settings")]
    public RailSegment[] possiblePaths; // Возможные пути
    public int currentPathIndex = 0;

    private SpriteRenderer spriteRenderer;
    private bool canInteract = true;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisual();

        // Подписываемся на события игры
        GameManager.Instance.StartLevel(); // Инициализация
    }

    void Update()
    {
        // Блокируем взаимодействие после фазы планирования
        canInteract = GameManager.Instance.isPlanningPhase && GameManager.Instance.gameRunning;
    }

    void OnMouseDown()
    {
        if (!canInteract) return;

        // Переключение стрелки
        currentPathIndex = (currentPathIndex + 1) % possiblePaths.Length;
        UpdateVisual();
    }

    void UpdateVisual()
    {
        // Изменение цвета для отображения состояния
        if (spriteRenderer != null)
        {
            Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow };
            spriteRenderer.color = colors[currentPathIndex % colors.Length];
        }
    }

    public RailSegment GetActivePath()
    {
        if (possiblePaths.Length == 0) return null;
        return possiblePaths[currentPathIndex];
    }
}