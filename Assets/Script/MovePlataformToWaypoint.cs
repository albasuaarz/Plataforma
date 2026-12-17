using System;
using Unity.VisualScripting;
using UnityEngine;

// Plataforma que va y vuelve en diagonal entre su posición inicial y un punto
// situado a "distance" unidades en el sentido indicado por "direction"
[RequireComponent(typeof(Rigidbody2D))]
public class MovePlataformToWaypoint : MonoBehaviour
{
    
    private Rigidbody2D _rigidbody2D;
    private Vector2 _startPosition;
    private Vector2 currentPosition;

    [SerializeField] private Transform[] waypoints;          // puntos hijo al que se dirige
    [SerializeField] private float speed = 2f;                       // velocidad en unidades/segundo
    [SerializeField] private int currentWaypoint = 0;
    [SerializeField] private bool isMovingForward = true;
    [SerializeField] private bool isMovingReverse = false;
    private bool isMoving = true;

    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        _startPosition = _rigidbody2D.position;
        waypoints[0].position = _startPosition;
        //currentPosition = waypoints[0].position;
    }

    private void Start()
    {
        if (waypoints.Length > 1)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
            Debug.LogWarning("No waypoints assigned for the platform to move.");
        }

        currentWaypoint++;
    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        if (waypoints.Length <= 1)
        {
            return; // No hay waypoints para moverse
        }

        if (isMovingReverse == true) {
            isMovingForward = false; } 
        else { 
            isMovingForward = true; 
        }

        if (isMoving) {
            if (transform.position != waypoints[currentWaypoint].position)
            {
                currentPosition = Vector2.MoveTowards(_rigidbody2D.position, waypoints[currentWaypoint].position, speed * Time.fixedDeltaTime);
                _rigidbody2D.MovePosition(currentPosition);
            }
            else { 
                if (isMovingForward) {
                    if (currentWaypoint < waypoints.Length - 1)
                    {
                        currentWaypoint++;
                    }
                    else {
                        currentWaypoint--;
                        isMovingForward = false;
                    }
                }
            }
            if (currentWaypoint <= 0)
            {
                currentWaypoint = 0;
                isMovingForward = true;
            }
            else { 
                currentWaypoint--;
            }
        }
    }

    // Gizmo: recorrido de la plataforma (en modo edición, desde la posición actual)
    void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        //Vector2 end = Application.isPlaying ? _endPosition : (Vector2)endPoint.position;

        Gizmos.color = Color.cyan;
        //Gizmos.DrawLine(start, end);
        //Gizmos.DrawWireSphere(end, 0.1f);
    }
}