using UnityEngine;

// Base de las plataformas móviles: Rigidbody Kinematic movido con MovePosition.
// Publica su velocidad y si el jugador se queda pegado (sticky) o resbala sobre ella.
[RequireComponent(typeof(Rigidbody2D))]
public abstract class PlatformMover : MonoBehaviour
{
    [SerializeField] protected float speed = 2f;   // velocidad en unidades/segundo
    [SerializeField] private bool sticky = true;   // true: el jugador se mueve con ella; false: resbala

    protected Rigidbody2D _rigidbody2D;

    // Velocidad del último paso físico (la usa el jugador para acompañar a la plataforma)
    public Vector2 Velocity { get; private set; }
    public bool Sticky => sticky;

    protected virtual void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
    }

    // Avanza hacia "target" (llamar desde FixedUpdate). Devuelve true al llegar.
    // MoveTowards nunca se pasa del destino
    protected bool MoveTowards(Vector2 target)
    {
        Vector2 current = _rigidbody2D.position;
        Vector2 next = Vector2.MoveTowards(current, target, speed * Time.fixedDeltaTime);
        Velocity = (next - current) / Time.fixedDeltaTime;
        _rigidbody2D.MovePosition(next);
        return next == target;
    }

    protected virtual void OnDisable()
    {
        Velocity = Vector2.zero;
    }
}