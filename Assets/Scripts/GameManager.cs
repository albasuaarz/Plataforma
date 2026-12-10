using UnityEngine;

// Singleton: la instancia es el componente colocado en el GameObject "GameManager" de la escena.
// No se busca con FindObject... ni se crea automáticamente.
[DefaultExecutionOrder(-1000)]   // su Awake se ejecuta antes que el de Player/Level, que ya usan Instance
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Player player;
    public Level currentLevel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Hay más de un GameManager en la escena; se destruye el duplicado.", this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Por si se activa "Enter Play Mode Options" sin recargar el dominio
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    public float DistanceToPlayerInX(Transform pTransform)
    {
        return player.transform.position.x - pTransform.position.x;
    }

    public bool flipCoin()
    {
        return Random.Range(0f, 1f) > 0.5f;
    }
}
