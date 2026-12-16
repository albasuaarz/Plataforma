using UnityEngine;

// Plataforma que va y vuelve en diagonal entre su posición inicial y un punto
// situado a "distance" unidades en el sentido indicado por "direction"
[RequireComponent(typeof(Rigidbody2D))]
public class platformDiagonal : MonoBehaviour
{
    public enum Horizontal { Left, Right }
    public enum Vertical { Up, Down }

    // Sentido de la diagonal: componente horizontal y vertical
    [System.Serializable]
    public struct Direction
    {
        public Horizontal x;
        public Vertical y;

        public Direction(Horizontal x, Vertical y) { this.x = x; this.y = y; }

        // Vector unitario por eje: (±1, ±1)
        public Vector2 ToVector2() => new Vector2(x == Horizontal.Right ? 1f : -1f,
                                                  y == Vertical.Up ? 1f : -1f);
    }

    [SerializeField] private Vector2 distance = new Vector2(3f, 3f);
    [SerializeField] private Direction direction = new Direction(Horizontal.Right, Vertical.Up); // sentido del primer trayecto
    [SerializeField] private float speed = 2f;                       // velocidad en unidades/segundo

    private Rigidbody2D _rigidbody2D;
    private Vector2 _startPosition;
    private Vector2 _endPosition;
    private Vector2 _target;          // punto hacia el que se mueve ahora

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        _startPosition = _rigidbody2D.position;
        _endPosition = _startPosition + Vector2.Scale(direction.ToVector2(), distance);
        _target = _endPosition;
    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        // MoveTowards nunca se pasa del destino
        Vector2 next = Vector2.MoveTowards(_rigidbody2D.position, _target, speed * Time.fixedDeltaTime);
        _rigidbody2D.MovePosition(next);

        // Ha llegado al destino: cambia de sentido
        if (next == _target)
        {
            _target = (_target == _endPosition) ? _startPosition : _endPosition;
        }
    }

    // Gizmo: recorrido de la plataforma (en modo edición, desde la posición actual)
    void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 end = start + Vector2.Scale(direction.ToVector2(), distance);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}
/*using UnityEngine;

// Plataforma que va y vuelve en horizontal entre su posición inicial y un punto
// situado a "distance" unidades a la izquierda o a la derecha
[RequireComponent(typeof(Rigidbody2D))]
public class MovingDiagonalPlataform : MonoBehaviour
{
    public enum DirectionX { Left, Right }
    public enum DirectionY { Up, Down }

    [SerializeField] private float distance = 3f;                    // distancia horizontal a recorrer
    [SerializeField] private DirectionX directionX = DirectionX.Right;  // sentido del primer trayecto
    [SerializeField] private DirectionY directionY = DirectionY.Up;  // sentido del segundo trayecto
    [SerializeField] private float speed = 2f;                       // velocidad en unidades/segundo

    private Rigidbody2D _rigidbody2D;
    private Vector2 _startPosition;
    private Vector2 _endPosition;
    private Vector2 _target;          // punto hacia el que se mueve ahora

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        _startPosition = _rigidbody2D.position;
        _endPosition = _startPosition + ((directionX == DirectionX.Right ? Vector2.right : Vector2.left) +
                        (directionY == DirectionY.Up ? Vector2.up : Vector2.down)) * distance;

        _target = _endPosition;
    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        // MoveTowards nunca se pasa del destino
        Vector2 next = Vector2.MoveTowards(_rigidbody2D.position, _target, speed * Time.fixedDeltaTime);
        _rigidbody2D.MovePosition(next);

        // Ha llegado al destino: cambia de sentido
        if (next == _target)
        {
            _target = (_target == _endPosition) ? _startPosition : _endPosition;
        }
    }

    // Gizmo: recorrido de la plataforma (en modo edición, desde la posición actual)
    void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 end = start + ((directionX == DirectionX.Right ? Vector2.right : Vector2.left) +
            (directionY == DirectionY.Up ? Vector2.up : Vector2.down)) * distance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}

/*
 * using UnityEngine;

// Plataforma que va y vuelve en diagonal entre su posición inicial y un punto
// situado a "distance" unidades en el sentido indicado por "direction"
public class platformDiagonal : PlatformMover
{
    public enum Horizontal { Left, Right }
    public enum Vertical { Up, Down }

    // Sentido de la diagonal: componente horizontal y vertical
    [System.Serializable]
    public struct Direction
    {
        public Horizontal x;
        public Vertical y;

        public Direction(Horizontal x, Vertical y) { this.x = x; this.y = y; }

        // Vector unitario por eje: (±1, ±1)
        public Vector2 ToVector2() => new Vector2(x == Horizontal.Right ? 1f : -1f,
                                                  y == Vertical.Up ? 1f : -1f);
    }

    [SerializeField] private Vector2 distance = new Vector2(3f, 3f);
    [SerializeField] private Direction direction = new Direction(Horizontal.Right, Vertical.Up); // sentido del primer trayecto

    private Vector2 _startPosition;
    private Vector2 _endPosition;
    private Vector2 _target;          // punto hacia el que se mueve ahora

    protected override void Awake()
    {
        base.Awake();
        _startPosition = _rigidbody2D.position;
        _endPosition = _startPosition + Vector2.Scale(direction.ToVector2(), distance);
        _target = _endPosition;
    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        // Ha llegado al destino: cambia de sentido
        if (MoveTowards(_target))
        {
            _target = (_target == _endPosition) ? _startPosition : _endPosition;
        }
    }
    
    // Gizmo: recorrido de la plataforma (en modo edición, desde la posición actual)
    void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 end = start + Vector2.Scale(direction.ToVector2(), distance);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}
 */