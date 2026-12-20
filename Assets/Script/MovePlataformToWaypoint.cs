using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovePlataformToWaypoint : MonoBehaviour
{
    public enum PathMode
    { 
        PingPong, Closed 
    }

    public enum StartDirection
    {
        Forward, Reverse
    }

    private Rigidbody2D _rigidbody2D;
    private Collider2D _platformCollider;
    private Rigidbody2D _playerRb;

    private Vector2 _startPosition;
    private Vector2 currentPosition;

    [SerializeField] private Transform[] waypoints; //Lista de puntos
    [SerializeField] private float speed = 2f;
    [SerializeField] private PathMode pathMode = PathMode.PingPong; 
    [SerializeField] private StartDirection startDirection = StartDirection.Forward;
    [SerializeField] private bool sticky = true;
    private bool playerOnPlataform = false;
    private int currentWaypoint = 0;
    private bool isMovingForward = true;
    private bool isMoving = true;

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _platformCollider = GetComponent<Collider2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        _startPosition = _rigidbody2D.position;

        // situamos el primer waypoint como posición inicial de la plataforma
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

        //haremos una comprobación para ver si faltan waypoints entre numeros (por ejemplo el 1 al 3 y falta el 2)
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                isMoving = false;
                return;
            }
        }

        isMoving = true;

        // nos movemos según la dirección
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

    void FixedUpdate()
    {
        if (!isMoving || waypoints.Length <= 1)
        {
            return;
        }

        Vector2 previousPosition = _rigidbody2D.position;

        // Calcular la nueva posición de la plataforma
        currentPosition = Vector2.MoveTowards(
            previousPosition,
            waypoints[currentWaypoint].position,
            speed * Time.fixedDeltaTime
        );

        Vector2 movement = currentPosition - previousPosition;

        // sticky
        if (sticky && playerOnPlataform && _playerRb != null)
        {
            _playerRb.position += Vector2.right * movement.x;
        }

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
                    {
                        currentWaypoint = 0;
                    }
                }
                else
                {
                    currentWaypoint--;

                    if (currentWaypoint < 0)
                    {
                        currentWaypoint = waypoints.Length - 1;
                    }
                }
            }
        }
    }

    // detectamos al jugador en la plataforma
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Comprobar que el jugador está encima de la plataforma
            if (collision.collider.bounds.min.y >= _platformCollider.bounds.max.y - 0.15f)
            {
                _playerRb = collision.rigidbody;
                playerOnPlataform = _playerRb != null;
            }
        }
    }

    // borramos la detección del jugador sobre la plataforma si lo abandona
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerOnPlataform = false;
            _playerRb = null;
        }
    }

    // Gizmo: visualización de la trayectoria
    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        Gizmos.color = Color.cyan;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                continue;
            }

            Gizmos.DrawWireSphere(waypoints[i].position, 0.1f);

            if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }

        // Cerrar visualmente el recorrido en modo Closed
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
