using NUnit;
using UnityEngine;
using UnityEngine.Serialization;

// Enemigo que sigue al jugador en horizontal y (opcionalmente) en vertical
// Rigidbody2D dinámico: por defecto solo se controla la velocidad X; la Y la gestiona la física (gravedad, suelo). Opcionalmente se controlan ambas
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;     // objetivo a seguir (asignar desde la escena)
    [SerializeField] protected float speed = 2f;   // velocidad en unidades/segundo
    [SerializeField, Min(0f)] private float detectionRadius = 5f; // solo persigue si el player está dentro de este círculo
    [SerializeField] private bool followY = false; // true: controla también la Y (sin gravedad, p. ej. enemigos voladores)
    [SerializeField] private bool lookLeft = true;  // hacia dónde mira el sprite original; en runtime, hacia dónde mira ahora
    [SerializeField] private float hitStunTime = 0.3f;   // tiempo tras un golpe en que no se controla la velocidad
    private float _hitTimer;
    private const float ArriveThreshold = 0.01f;

    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;

    protected void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            Debug.LogError($"{name}: FollowPlayer sin player asignado", this);
            enabled = false;
            return;
        }

        // Si controla la Y, la gravedad no debe intervenir
        if (followY)
        {
            _rigidbody2D.gravityScale = 0f;
        }
    }

    // Movimiento físico: en FixedUpdate y modificando la velocidad (Rigidbody Dynamic)
    void FixedUpdate()
    {
        Vector2 current = _rigidbody2D.position;
        Vector2 target = player.position;

        // Retroceso tras un golpe: la física manda, no se toca la velocidad
        if (_hitTimer > 0f)
        {
            _hitTimer -= Time.fixedDeltaTime;
            return;
        }

        // Fuera del radio de detección: se detiene (en Y solo si la controla él; si no, sigue la gravedad)
        if (!IsPlayerInRange(current, target))
        {
            _rigidbody2D.linearVelocity = followY ? Vector2.zero : new Vector2(0f, _rigidbody2D.linearVelocity.y);
            return;
        }

        float dx = target.x - current.x;
        // Solo se gira si aún no ha llegado (evita parpadeo al estar encima del player)
        if (Mathf.Abs(dx) >= ArriveThreshold)
        {
            SetLookLeft(dx < 0f);
        }

        if (followY)
        {
            // X e Y: se limita el módulo del vector, así la velocidad es constante también en diagonal
            Vector2 delta = target - current;
            _rigidbody2D.linearVelocity = Vector2.ClampMagnitude(delta / Time.fixedDeltaTime, speed);
        }
        else
        {
            // Solo X, limitada para no pasarse del player; se conserva la Y (la controla la gravedad)
            float vx = Mathf.Clamp(dx / Time.fixedDeltaTime, -speed, speed);
            _rigidbody2D.linearVelocity = new Vector2(vx, _rigidbody2D.linearVelocity.y);
        }
    }

    // true si el player está dentro del círculo de radio detectionRadius centrado en el enemigo
    // (se comparan distancias al cuadrado para evitar la raíz)
    private bool IsPlayerInRange(Vector2 enemy, Vector2 target)
    {
        return (target - enemy).sqrMagnitude <= detectionRadius * detectionRadius;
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


    // Gizmo: radio de detección y recorrido horizontal y vertical entre el enemigo y el player
    void OnDrawGizmos()
    {
            Vector2 enemy = transform.position;

            // Círculo de detección: rojo si el player está dentro, amarillo si no
            bool inRange = player != null && IsPlayerInRange(enemy, player.position);
            Gizmos.color = inRange ? Color.red : Color.yellow;
            Gizmos.DrawWireSphere(enemy, detectionRadius);

            if (player == null) return;

            Vector2 target = player.position;
            // Tramo horizontal (hasta la X del player, a la altura del enemigo)
            Vector2 corner = new Vector2(target.x, enemy.y);
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(enemy, corner);
            // Tramo vertical (solo se recorre si followY)
            Gizmos.color = followY ? Color.cyan : Color.gray;
            Gizmos.DrawLine(corner, target);
            Gizmos.DrawWireSphere(target, 0.1f);
        }
    }