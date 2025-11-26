using UnityEngine;

public class RailSegment : MonoBehaviour
{
    [Header("Rail Points")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Connections")]
    public RailSegment[] possibleConnections; // Возможные следующие сегменты

    void Start()
    {
        // Автоматически находим точки если не заданы
        if (startPoint == null || endPoint == null)
        {
            Transform[] points = GetComponentsInChildren<Transform>();
            if (points.Length >= 3) // including self
            {
                startPoint = points[1];
                endPoint = points[2];
            }
        }
    }

    public RailSegment GetNextSegment()
    {
        if (possibleConnections.Length == 0) return null;

        // Ищем рельс, который начинается с нашей конечной точки
        foreach (RailSegment connection in possibleConnections)
        {
            if (connection != null && connection.startPoint != null &&
                Vector3.Distance(endPoint.position, connection.startPoint.position) < 0.5f)
            {
                return connection;
            }
        }

        return null;
    }

    void OnDrawGizmos()
    {
        if (startPoint != null && endPoint != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(startPoint.position, endPoint.position);

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startPoint.position, 0.1f);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(endPoint.position, 0.1f);
        }
    }
}