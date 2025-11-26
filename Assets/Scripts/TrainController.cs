using UnityEngine;
using System.Collections;

public class TrainController : MonoBehaviour
{
    [Header("Train Settings")]
    public float speed = 2f;
    public bool isMoving = false;
    public Transform startPoint;
    public Transform endPoint;

    private RailSegment currentRail;
    private bool reachedDestination = false;

    void Start()
    {
        // Находим стартовую точку автоматически
        if (startPoint == null)
            startPoint = GameObject.FindGameObjectWithTag("StartPoint").transform;

        if (endPoint == null)
            endPoint = GameObject.FindGameObjectWithTag("EndPoint").transform;

        transform.position = startPoint.position;

        // Находим начальный рельс
        currentRail = FindStartRail();
    }

    void Update()
    {
        if (!isMoving || reachedDestination || !GameManager.Instance.gameRunning) return;

        MoveAlongRails();
    }

    void MoveAlongRails()
    {
        if (currentRail == null)
        {
            GameManager.Instance.TrainCrashed();
            return;
        }

        // Движение к конечной точке текущего рельса
        transform.position = Vector3.MoveTowards(
            transform.position,
            currentRail.endPoint.position,
            speed * Time.deltaTime
        );

        // Поворот поезда в направлении движения
        if (currentRail.endPoint.position != transform.position)
        {
            Vector3 direction = (currentRail.endPoint.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Проверка достижения точки
        if (Vector3.Distance(transform.position, currentRail.endPoint.position) < 0.1f)
        {
            // Проверяем, достигли ли мы финиша
            if (currentRail.endPoint == endPoint)
            {
                reachedDestination = true;
                GameManager.Instance.TrainReachedStation();
                return;
            }

            // Получаем следующий сегмент
            RailSegment nextRail = currentRail.GetNextSegment();

            if (nextRail == null || nextRail == currentRail)
            {
                // Тупик - поражение
                GameManager.Instance.TrainCrashed();
                return;
            }

            currentRail = nextRail;
        }
    }

    RailSegment FindStartRail()
    {
        // Ищем рельс, который начинается со стартовой точки
        RailSegment[] allRails = FindObjectsOfType<RailSegment>();
        foreach (RailSegment rail in allRails)
        {
            if (rail.startPoint == startPoint)
                return rail;
        }
        return null;
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle") || other.CompareTag("Train"))
        {
            GameManager.Instance.TrainCrashed();
        }
    }
}