using UnityEngine;
using UnityEngine.Serialization;

// Enemigo que va y vuelve en horizontal entre su X inicial y la X de targetPoint.
// Rigidbody2D dinámico: solo se controla la velocidad X; la Y la gestiona la física (gravedad, suelo).
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Patrol : MonoBehaviour
{
    [SerializeField] private Transform startPoint;                  // su X marca el extremo del primer trayecto
    [SerializeField] private Transform endPoint;                  // su X marca el extremo del primer trayecto
    [SerializeField] protected float speed = 2f;   // velocidad en unidades/segundo
    [SerializeField] private bool lookLeft = true;  // hacia dónde mira el sprite original; en runtime, hacia dónde mira ahora
    [SerializeField] private float hitStunTime = 0.3f;   // tiempo tras un golpe en que no se controla la velocidad
    private float _hitTimer;

    private const float ArriveThreshold = 0.01f;

    private float _startX;
    private float _endX;
    private float _targetX;           // X hacia la que se mueve ahora
    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;

    protected void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (startPoint == null)
        {
            // crea un nuevo GameObject vacío (hermano de éste) en la posición actual
            GameObject go = new GameObject("StartPoint");
            go.transform.position = transform.position;
            go.transform.SetParent(transform.parent);
            startPoint = go.transform;
        }
        if (endPoint == null)
        {
            Debug.LogError($"{name}: Patrol sin endPoint asignado", this);
            enabled = false;
            return;
        }

        _startX = startPoint.position.x;
        _endX = endPoint.position.x;
        _targetX = _startX;
        // La orientación se ajusta en MoveTowards (si ya está en el destino, conserva la del sprite)
    }

    // Movimiento físico: en FixedUpdate y modificando la velocidad (Rigidbody Dynamic)
    void FixedUpdate()
    {
        // El origen y destino pueden cambiar en runtime
        _startX = startPoint.position.x;
        _endX = endPoint.position.x;

        // Retroceso tras un golpe: la física manda, no se toca la velocidad
        if (_hitTimer > 0f)
        {
            _hitTimer -= Time.fixedDeltaTime;
            return;
        }

        // Ha llegado al destino: cambia de sentido
        if (MoveTowards(_targetX))
        {
            _targetX = (_targetX == _endX) ? _startX : _endX;
        }
    }

    // Avanza en horizontal hacia "targetX" (llamar desde FixedUpdate). Devuelve true al llegar.
    // La velocidad se limita para no pasarse del destino en este paso
    protected bool MoveTowards(float targetX)
    {
        float dx = targetX - _rigidbody2D.position.x;
        // Solo se gira si aún no ha llegado (evita parpadeo en los extremos)
        if (Mathf.Abs(dx) >= ArriveThreshold)
        {
            SetLookLeft(dx < 0f);
        }
        float vx = Mathf.Clamp(dx / Time.fixedDeltaTime, -speed, speed);
        // Se conserva la velocidad Y: la gravedad la controla
        _rigidbody2D.linearVelocity = new Vector2(vx, _rigidbody2D.linearVelocity.y);
        return Mathf.Abs(dx) < ArriveThreshold;
    }

    // Gira el sprite si la dirección pedida no coincide con la actual.
    // Invierte flipX, así funciona sea cual sea la orientación original del sprite
    private void SetLookLeft(bool left)
    {
        if (lookLeft == left) return;
        lookLeft = left;
        _spriteRenderer.flipX = !_spriteRenderer.flipX;
    }

    public void Hit(Vector2 force)
    {
        // Anula la velocidad propia para que el retroceso no dependa de hacia dónde caminaba
        _rigidbody2D.linearVelocity = Vector2.zero;
        // Empuja el objeto "hacia atrás"
        _rigidbody2D.AddForce(force, ForceMode2D.Impulse);
        // Durante hitStunTime, FixedUpdate no sobrescribe la velocidad
        _hitTimer = hitStunTime;
    }

    // Gizmo: recorrido horizontal de la patrulla, a la altura actual del enemigo
    void OnDrawGizmos()
    {
        if (endPoint == null) return;

        float startX = Application.isPlaying ? _startX : startPoint.position.x;
        float endX = Application.isPlaying ? _endX : endPoint.position.x;
        float y = transform.position.y;
        Vector2 start = new Vector2(startX, y); ;
        Vector2 end = new Vector2(endX, y);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector2(startX, y), end);
        Gizmos.DrawWireSphere(start, 0.1f);
        Gizmos.DrawWireSphere(end, 0.1f);
    }
}