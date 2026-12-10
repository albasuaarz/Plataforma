using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(LookDirection))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class GameElement : MonoBehaviour
{
    protected Animator mAnimator;
    protected LookDirection mLookDir;
    protected Rigidbody2D mRigidBody;
    protected SpriteRenderer mRender;
    
    public float speedX = 5f;
    public bool alwaysLookToPlayer = false;
    public bool destroyWhenNotVisible = false;
    public int numberOfHitsToDie = 1;

    public bool isVisible
    {
        get { return mRender.isVisible;  }
    }
    public bool hasBeenVisible;
    
    protected virtual void Awake()
    {            
        mAnimator = this.GetComponent<Animator>();        
        mLookDir = this.GetComponent<LookDirection>();
        mRigidBody = this.GetComponent<Rigidbody2D>();
        mRender = this.GetComponent<SpriteRenderer>();
    }

    protected virtual void Start()
    {
       
    }

    protected virtual void Update()
    {
        if (alwaysLookToPlayer)
        {
            mLookDir.LookLeft = GameManager.Instance.DistanceToPlayerInX(transform) < 0;
        }

        if (isVisible)
        {
            hasBeenVisible = true;
        }
        // Elimina los elementos al salir de la pantalla
        if (destroyWhenNotVisible && !mRender.isVisible && hasBeenVisible)
        {
            this.Destroy();
        }    
    }

    protected virtual void Destroy()
    {
        GameObject.Destroy(this.gameObject);
    }
    
    public virtual void HitByPlayerShot()
    {
        numberOfHitsToDie--;

        if (numberOfHitsToDie <= 0)
        {
            this.Destroy();
        }
    }

    // For DEBUG only: draw all the colliders of this object
    [SerializeField] private bool drawColliders = false;

    // OnDrawGizmos se llama tanto en modo editor como en modo juego
    protected virtual void OnDrawGizmos()
    {
        if (drawColliders)
        {
            DrawColliderGizmos();
        }
    }

    // Dibuja todos los Collider2D del objeto: cian si están activos, gris si están desactivados
    protected void DrawColliderGizmos()
    {
        Color previousColor = Gizmos.color;
        Matrix4x4 previousMatrix = Gizmos.matrix;

        foreach (Collider2D collider in GetComponents<Collider2D>())
        {
            Gizmos.color = collider.enabled ? Color.cyan : Color.gray;
            Gizmos.matrix = previousMatrix;

            switch (collider)
            {
                case BoxCollider2D box:
                    // Con la matriz del transform se respetan posición, rotación y escala
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawWireCube(box.offset, box.size);
                    break;

                case CircleCollider2D circle:
                    Vector3 lossyScale = transform.lossyScale;
                    float radius = circle.radius * Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y));
                    DrawWireCircle(transform.TransformPoint(circle.offset), radius);
                    break;

                case PolygonCollider2D polygon:
                    for (int p = 0; p < polygon.pathCount; p++)
                    {
                        DrawClosedPath(polygon.GetPath(p), polygon.offset);
                    }
                    break;

                case EdgeCollider2D edge:
                    Vector2[] points = edge.points;
                    for (int i = 0; i < points.Length - 1; i++)
                    {
                        Gizmos.DrawLine(transform.TransformPoint(points[i] + edge.offset),
                                        transform.TransformPoint(points[i + 1] + edge.offset));
                    }
                    break;

                default:
                    // Resto de tipos (Capsule, Composite...): se dibujan sus bounds
                    Gizmos.DrawWireCube(collider.bounds.center, collider.bounds.size);
                    break;
            }
        }

        Gizmos.color = previousColor;
        Gizmos.matrix = previousMatrix;
    }

    private void DrawWireCircle(Vector3 center, float radius, int segments = 32)
    {
        Vector3 previousPoint = center + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float angle = i * 2f * Mathf.PI / segments;
            Vector3 point = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            Gizmos.DrawLine(previousPoint, point);
            previousPoint = point;
        }
    }

    private void DrawClosedPath(Vector2[] path, Vector2 offset)
    {
        for (int i = 0; i < path.Length; i++)
        {
            Vector2 from = path[i] + offset;
            Vector2 to = path[(i + 1) % path.Length] + offset;
            Gizmos.DrawLine(transform.TransformPoint(from), transform.TransformPoint(to));
        }
    }
}
