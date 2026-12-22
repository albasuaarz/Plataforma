using System.Xml.Linq;
using UnityEngine;

// Plataforma que recorre los waypoints de un PathManager.
// Path abierto: va y vuelve (ping-pong). Path cerrado: da vueltas.
// El PathManager no debe ser hijo de la plataforma, o sus waypoints se moverían con ella.
public class platformPathFollower : MonoBehaviour
{
    [SerializeField] private PathManager path;                       // trayectoria a seguir
    [SerializeField] private int startIndex = 0;                     // primer waypoint hacia el que va
    [SerializeField] private bool forward = true;                    // sentido inicial (true: next, false: previous)

    private int _targetIndex;         // waypoint hacia el que se mueve ahora

    public bool Forward => forward;

     void Awake()
    {

        if (path == null || path.Count < 2)
        {
            Debug.LogError($"{name}: platformPathFollower necesita un PathManager con al menos 2 waypoints", this);
            enabled = false;
            return;
        }

        _targetIndex = Mathf.Clamp(startIndex, 0, path.Count - 1);
    }

    // Movimiento físico: en FixedUpdate y con MovePosition (Rigidbody Kinematic)
    void FixedUpdate()
    {
        // Ha llegado al waypoint: pasa al siguiente (o invierte el sentido en el extremo de un path abierto)
        /*if (MoveTowards(path.GetPoint(_targetIndex)))
        {
            if (!path.CanStep(_targetIndex, forward))
            {
                forward = !forward;
            }
            _targetIndex = path.Step(_targetIndex, forward);
         }*/
    }

}