
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hero
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private GameObject prefabFire;
        [SerializeField] private float JumpForce = 6f;
        [SerializeField] private CircleCollider2D attackCollider;
        [SerializeField] private float pushForce = 5f;

        [Header("Bloqueo")]
        [SerializeField] private bool isBlocking = false;
        public bool IsBlocking { get => isBlocking; set => isBlocking = value; }

        [Header("Detección del suelo")]
        [SerializeField] private bool isOnGround = false;
        public bool IsGrounded { get => isOnGround; set => isOnGround = value; }

        [SerializeField] private BoxCollider2D groundCollider;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField] private float groundRayExtraLength = 0.1f;
        [SerializeField] private float jumpIgnoreDuration = 0.1f;

        private ContactFilter2D _groundFilter;
        private RaycastHit2D[] _groundHits = new RaycastHit2D[5];

        private MovePlataformToWaypoint _groundPlatform;
        private float _jumpIgnoreTimer;

        [SerializeField] private bool drawGizmos = true;

        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        // InputActions
        private InputAction leftAction;
        private InputAction rightAction;
        private InputAction jumpAction;
        private InputAction attackAction;
        private InputAction blockAction;
        private InputAction fireAction;

        private Transform fireLaunch;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            fireLaunch = transform.GetChild(0);

            isBlocking = false;

            _groundFilter = new ContactFilter2D();
            _groundFilter.useTriggers = false;
            _groundFilter.SetLayerMask(groundLayers);

            CreateInputActions();
        }

        private void CreateInputActions()
        {
            leftAction = new InputAction("Left", InputActionType.Button);
            leftAction.AddBinding("<Keyboard>/a");

            rightAction = new InputAction("Right", InputActionType.Button);
            rightAction.AddBinding("<Keyboard>/d");

            jumpAction = new InputAction("Jump", InputActionType.Button);
            jumpAction.AddBinding("<Keyboard>/space");

            attackAction = new InputAction("Attack", InputActionType.Button);
            attackAction.AddBinding("<Mouse>/leftButton");

            blockAction = new InputAction("Block", InputActionType.Button);
            blockAction.AddBinding("<Keyboard>/f");

            fireAction = new InputAction("Fire", InputActionType.Button);
            fireAction.AddBinding("<Mouse>/rightButton");
        }

        private IEnumerable<InputAction> AllInputAction()
        {
            yield return leftAction;
            yield return rightAction;
            yield return jumpAction;
            yield return attackAction;
            yield return blockAction;
            yield return fireAction;
        }

        private void OnEnable()
        {
            foreach (var action in AllInputAction())
                action.Enable();
        }

        private void OnDisable()
        {
            foreach (var action in AllInputAction())
                action.Disable();
        }

        private void OnDestroy()
        {
            foreach (var action in AllInputAction())
                action.Dispose();
        }

        private void Update()
        {
            if (_jumpIgnoreTimer > 0f)
                _jumpIgnoreTimer -= Time.deltaTime;

            IsGroundedCheck();

            float velocityX = 0f;
            float velocityY = rb.linearVelocity.y;

            // Movimiento horizontal
            if (leftAction.IsPressed())
            {
                velocityX = -speed;
                LookAt(false);
            }
            else if (rightAction.IsPressed())
            {
                velocityX = speed;
                LookAt(true);
            }

            // Salto
            if (jumpAction.WasPressedThisFrame() && isOnGround)
            {
                velocityY = JumpForce;

                _jumpIgnoreTimer = jumpIgnoreDuration;
                _groundPlatform = null;

                animator.SetTrigger("Jump");
            }
            else if (_groundPlatform != null && isOnGround)
            {
                
                // Acompañar el movimiento vertical de la plataforma
                velocityY = _groundPlatform.Velocity.y;

                // Acompañar el movimiento horizontal si es Sticky
                if (_groundPlatform.sticky)
                {
                    velocityX += _groundPlatform.Velocity.x;
                }
                
            }

            // Ataque
            if (attackAction.WasPressedThisFrame())
                animator.SetTrigger("Attack");

            // Bloqueo
            isBlocking = blockAction.IsPressed();
            animator.SetBool("isBlocking", isBlocking);

            // Aplicar velocidad
            rb.linearVelocity = new Vector2(velocityX, velocityY);

            // Animación de movimiento
            float animationVelocity = 0f;

            if (leftAction.IsPressed() || rightAction.IsPressed())
            {
                animationVelocity = speed;
            }

            animator.SetFloat("Velocity", animationVelocity);
        }

        private void LookAt(bool isRight)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (isRight ? 1 : -1);
            transform.localScale = scale;
        }

        // -------------------------------------------------
        // DETECCIÓN DEL SUELO
        // -------------------------------------------------

        private bool IsGroundedCheck()
        {
            isOnGround = false;
            _groundPlatform = null;

            if (groundCollider == null)
                return false;

            if (_jumpIgnoreTimer > 0f)
                return false;

            GetGroundRay(out Vector2 origin, out float length);

            int count = Physics2D.Raycast(
                origin,
                Vector2.down,
                _groundFilter,
                _groundHits,
                length
            );

            for (int i = 0; i < count; i++)
            {
                if (_groundHits[i].rigidbody == rb)
                    continue;

                isOnGround = true;

                // Buscar la plataforma móvil en el collider o en sus padres
                if (_groundHits[i].fraction > 0f)
                {
                    _groundPlatform =
                        _groundHits[i].collider.GetComponentInParent<MovePlataformToWaypoint>();
                }

                break;
            }

            return isOnGround;
        }

        private void GetGroundRay(out Vector2 origin, out float length)
        {
            origin = groundCollider.bounds.center;
            length = groundCollider.bounds.extents.y + groundRayExtraLength;
        }

        // -------------------------------------------------
        // GIZMOS
        // -------------------------------------------------

        private void OnDrawGizmos()
        {
            if (!drawGizmos || groundCollider == null)
                return;

            Gizmos.color = isOnGround ? Color.green : Color.red;

            Gizmos.matrix = groundCollider.transform.localToWorldMatrix;

            Gizmos.DrawWireCube(
                groundCollider.offset,
                groundCollider.size
            );

            Gizmos.matrix = Matrix4x4.identity;

            GetGroundRay(out Vector2 origin, out float length);

            Gizmos.DrawLine(
                origin,
                origin + Vector2.down * length
            );
        }

        // -------------------------------------------------
        // DISPARO
        // -------------------------------------------------

        public void OnAnimationFinish()
        {
            GameObject go = Instantiate(prefabFire);

            Fire goScript = go.GetComponent<Fire>();

            goScript.Position = fireLaunch.position;

            if (transform.localScale.x < 0)
                goScript.Direction = 2 * speed * Vector2.left;
            else
                goScript.Direction = 2 * speed * Vector2.right;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (attackCollider.enabled && other.IsTouching(attackCollider))
            {
                Debug.Log(other.name);
                Debug.Log("Attack hit!");
                if (other.GetComponent<Patrol>() != null)
                {
                    Debug.Log("Attack hit Patrol!");
                    Patrol hitable = other.GetComponent<Patrol>();
                    if (hitable != null)
                    {
                        Vector3 pushDirection = (other.transform.position - transform.position).normalized;
                        hitable.Hit(pushDirection * pushForce);
                    }
                }
               else if (other.GetComponent<FollowPlayer>() != null)
                {
                    Debug.Log("Attack hit Ghost!");
                    FollowPlayer hitable = other.GetComponent<FollowPlayer>();
                    if (hitable != null)
                    {
                        Vector3 pushDirection = (other.transform.position - transform.position).normalized;
                        hitable.Hit(pushDirection * pushForce);
                    }
                }
            }
        }
    }
}
