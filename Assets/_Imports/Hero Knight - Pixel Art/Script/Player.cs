using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

namespace Hero
{

    public class Player : MonoBehaviour
    {

        [SerializeField] private float speed = 5f;
        [SerializeField] private GameObject prefabFire;
        [SerializeField] private float JumpForce = 6f;
        [SerializeField] private bool isBlocking = false;
        public bool IsBlocking { get => isBlocking; set => isBlocking = value; }

        [SerializeField] private bool isOnGround = false;
        public bool IsGrounded { get => isOnGround; set => isOnGround = value; }
        [SerializeField] private BoxCollider2D groundCollider;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField] private float groundRayExtraLength = 0.1f;
        private ContactFilter2D _groundFilter;

        [SerializeField] private bool drawGizmos = true;
        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        //InputAction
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
            {
                action.Enable();
            }
        }

        private void OnDisable()
        {
            foreach (var action in AllInputAction())
            {
                action.Disable();
            }
        }

        private void OnDestroy()
        {
            foreach (var action in AllInputAction())
            {
                action.Dispose();
            }
        }

        // Update is called once per frame
        void Update()
        {
            IsOnGrounded();

            float velocityX = 0f;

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

            float velocityY = rb.linearVelocity.y;

            if (jumpAction.WasPressedThisFrame() && isOnGround)
            {
                velocityY = JumpForce;
                animator.SetTrigger("Jump");

            }

            if (attackAction.WasPressedThisFrame())
            {
                animator.SetTrigger("Attack");

            }

            if (blockAction.IsPressed())
            {
                isBlocking = true;
            }
            else
            {
                isBlocking = false;
            }

            animator.SetBool("isBlocking", isBlocking);

            rb.linearVelocity = new Vector2(velocityX, velocityY);

            animator.SetFloat("Velocity", Mathf.Abs(rb.linearVelocity.x));

        }

        private void LookAt(bool isRight)
        {
            //    spriteRenderer.flipX = !isRight;
            Vector3 scale = transform.localScale;
            transform.localScale = (isRight ? new Vector3(1, 1, 1) : new Vector3(-1, 1, 1));
        }

        private void IsOnGrounded()
        {
            Vector2 rayOrigin = groundCollider.bounds.center;
            float rayLength = groundCollider.bounds.extents.y + groundRayExtraLength;
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, rayLength, groundLayers);
            if (hit.collider != null)
            {
                isOnGround = true;
            }
            else
            {
                isOnGround = false;
            }
        }

        // OnDrawGizmos se llama tanto en modo editor como en modo juego
        private void OnDrawGizmos()
        {
            if (!drawGizmos || groundCollider == null) return;

            Gizmos.color = isOnGround ? Color.green : Color.red;

            // Collider de los pies. Matriz del transform del collider: respeta posición,
            // flip (scale.x = -1) y escala
            Gizmos.matrix = groundCollider.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(groundCollider.offset, groundCollider.size);
            Gizmos.matrix = Matrix4x4.identity;

            // Rayo de detección de suelo
            GetGroundRay(out Vector2 origin, out float length);
            Gizmos.DrawLine(origin, origin + Vector2.down * length);
        }

        private void GetGroundRay(out Vector2 origin, out float length)
        {

            origin = groundCollider.bounds.center;
            length = groundCollider.bounds.extents.y + groundRayExtraLength;
        }


        public void OnAnimationFinish()
        {
            GameObject go = GameObject.Instantiate(prefabFire);
            Fire goScript = go.GetComponent<Fire>();
            goScript.Position = fireLaunch.position;

            if (transform.localScale.x < 0)
            {
                goScript.Direction = 2 * speed * Vector2.left;
            }
            else
            {
                goScript.Direction = -2 * speed * Vector2.right;
            }
        }
    }
}
