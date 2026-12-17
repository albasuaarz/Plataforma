using UnityEngine;

// Plataforma que va y vuelve en horizontal entre su posición inicial y un punto
// situado a "distance" unidades a la izquierda o a la derecha
[RequireComponent(typeof(Rigidbody2D))]
public class MovingVerticalPlataform : MonoBehaviour
{
    public enum Direction { Up, Down }

    [SerializeField] private float distance = 3f;                    // distancia vertical a recorrer
    [SerializeField] private Direction direction = Direction.Up;  // sentido del primer trayecto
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
        _endPosition = _startPosition + (direction == Direction.Up ? Vector2.up : Vector2.down) * distance;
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
        Vector2 end = start + (direction == Direction.Up ? Vector2.up : Vector2.down) * distance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}