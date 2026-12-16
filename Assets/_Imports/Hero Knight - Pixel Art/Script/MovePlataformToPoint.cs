using UnityEngine;

// Plataforma que va y vuelve en diagonal entre su posición inicial y un punto
// situado a "distance" unidades en el sentido indicado por "direction"
[RequireComponent(typeof(Rigidbody2D))]
public class MovePlataformToPoint : MonoBehaviour
{
    
    [SerializeField] private float speed = 2f;                       // velocidad en unidades/segundo

    private Rigidbody2D _rigidbody2D;
    private Vector2 _startPosition;
    private Vector2 _endPosition;
    [SerializeField] private Transform endPoint;          // punto hijo al que se dirige
    private Vector2 posicionHijo;

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        endPoint = transform.GetChild(0);
        _startPosition = _rigidbody2D.position;
        posicionHijo = endPoint.position;
        _endPosition = posicionHijo;

    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        // MoveTowards nunca se pasa del destino
        Vector2 next = Vector2.MoveTowards(_rigidbody2D.position, posicionHijo, speed * Time.fixedDeltaTime);
        _rigidbody2D.MovePosition(next);

        // Ha llegado al destino: cambia de sentido
        if (next == posicionHijo)
        {
            posicionHijo = (posicionHijo == _endPosition) ? _startPosition : _endPosition;
        }
    }

    // Gizmo: recorrido de la plataforma (en modo edición, desde la posición actual)
    void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 end = Application.isPlaying ? _endPosition : (Vector2)endPoint.position;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}