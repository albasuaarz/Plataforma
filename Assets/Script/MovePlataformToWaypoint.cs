
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovePlataformToWaypoint : MonoBehaviour
{
    public enum PathMode
    {
        PingPong,
        Closed
    }

    public enum StartDirection
    {
        Forward,
        Reverse
    }

    private Rigidbody2D _rigidbody2D;

    private Vector2 _startPosition;
    private Vector2 currentPosition;

    public Vector2 Velocity { get; private set; }

    [Header("Trayectoria")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float speed = 2f;

    [SerializeField] private PathMode pathMode = PathMode.PingPong;
    [SerializeField] private StartDirection startDirection = StartDirection.Forward;

    [Header("Comportamiento")]
    public bool sticky = true;

    private int currentWaypoint = 0;
    private bool isMovingForward = true;
    private bool isMoving = true;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();

        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        _startPosition = _rigidbody2D.position;

        // Situar el primer waypoint en la posición inicial
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            waypoints[0].position = _startPosition;
        }
    }

    private void Start()
    {
        if (waypoints == null || waypoints.Length <= 1)
        {
            isMoving = false;
            return;
        }

        // Comprobar que todos los waypoints estén asignados
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                isMoving = false;
                return;
            }
        }

        isMoving = true;

        // Establecer dirección inicial
        if (startDirection == StartDirection.Forward)
        {
            currentWaypoint = 1;
            isMovingForward = true;
        }
        else
        {
            currentWaypoint = waypoints.Length - 1;
            isMovingForward = false;
        }
    }

    private void FixedUpdate()
    {
        if (!isMoving || waypoints.Length <= 1)
        {
            Velocity = Vector2.zero;
            return;
        }

        Vector2 previousPosition = _rigidbody2D.position;

        // Calcular nueva posición
        currentPosition = Vector2.MoveTowards(
            previousPosition,
            waypoints[currentWaypoint].position,
            speed * Time.fixedDeltaTime
        );

        // Calcular velocidad de la plataforma
        Vector2 movement = currentPosition - previousPosition;

        Velocity = movement / Time.fixedDeltaTime;

        // Mover únicamente la plataforma
        _rigidbody2D.MovePosition(currentPosition);

        // Comprobar si ha llegado al waypoint
        if (Vector2.Distance(currentPosition, waypoints[currentWaypoint].position) < 0.01f)
        {
            if (pathMode == PathMode.PingPong)
            {
                if (isMovingForward)
                {
                    currentWaypoint++;

                    if (currentWaypoint >= waypoints.Length)
                    {
                        currentWaypoint = waypoints.Length - 2;
                        isMovingForward = false;
                    }
                }
                else
                {
                    currentWaypoint--;

                    if (currentWaypoint < 0)
                    {
                        currentWaypoint = 1;
                        isMovingForward = true;
                    }
                }
            }
            else
            {
                if (isMovingForward)
                {
                    currentWaypoint++;

                    if (currentWaypoint >= waypoints.Length)
                        currentWaypoint = 0;
                }
                else
                {
                    currentWaypoint--;

                    if (currentWaypoint < 0)
                        currentWaypoint = waypoints.Length - 1;
                }
            }
        }
    }

    // -------------------------------------------------
    // GIZMOS
    // -------------------------------------------------

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawWireSphere(waypoints[i].position, 0.1f);

            if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }

        // Cerrar visualmente el recorrido
        if (pathMode == PathMode.Closed && waypoints.Length > 1
            && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
        {
            Gizmos.DrawLine(
                waypoints[waypoints.Length - 1].position,
                waypoints[0].position
            );
        }
    }
}
