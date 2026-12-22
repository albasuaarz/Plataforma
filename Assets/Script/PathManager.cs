using System.Collections.Generic;
using UnityEngine;

// Trayectoria definida por una lista de waypoints (Transforms) colocados en el editor.
// No guarda estado de recorrido: trabaja con índices, así que varias plataformas
// pueden compartir el mismo PathManager.
// Debe estar en su propio GameObject (no como hijo de la plataforma que lo recorre).
public class PathManager : MonoBehaviour
{
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private bool closed;   // true: del último waypoint se vuelve al primero

    public int Count => waypoints.Count;
    public bool Closed => closed;

    // Posición en el mundo del waypoint "index"
    public Vector2 GetPoint(int index) => waypoints[index].position;

    public bool HasNext(int index) => closed || index < Count - 1;
    public bool HasPrevious(int index) => closed || index > 0;

    // Siguiente / anterior: en un path cerrado da la vuelta; en uno abierto se queda en el extremo
    public int Next(int index) => closed ? (index + 1) % Count : Mathf.Min(index + 1, Count - 1);
    public int Previous(int index) => closed ? (index - 1 + Count) % Count : Mathf.Max(index - 1, 0);

    public bool CanStep(int index, bool forward) => forward ? HasNext(index) : HasPrevious(index);
    public int Step(int index, bool forward) => forward ? Next(index) : Previous(index);

    // Ayuda del editor: rellena la lista con los hijos directos, en orden
    [ContextMenu("Rellenar con hijos")]
    private void FillWithChildren()
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, "Rellenar waypoints con hijos");
#endif
        waypoints.Clear();
        foreach (Transform child in transform)
        {
            waypoints.Add(child);
        }
    }

    // Gizmo: líneas entre waypoints consecutivos (y cierre si es un bucle)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawWireSphere(waypoints[i].position, 0.1f);

            bool isLast = i == waypoints.Count - 1;
            if (isLast && !closed) continue;

            Transform next = waypoints[isLast ? 0 : i + 1];
            if (next != null)
            {
                Gizmos.DrawLine(waypoints[i].position, next.position);
            }
        }
    }
}