using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public float timeReamaing = 120;
    
    public GameObject prefabDeathFire;
    public GameObject prefabSplash;
    public GameObject prefabVanish;
    public GameObject prefabDragon;
    public GameObject prefabDragonShot;
    public GameObject prefabFlyingGhostShot;
    public GameObject prefabPickup;
    public GameObject prefabTrasureBox;

    public List<Ladder> ladders = new List<Ladder>();
    public List<MovingPlatform> movingPlatforms = new List<MovingPlatform>();
    
    private AudioSource mAudioSource;
    
    void Awake()
    {
        GameManager.Instance.currentLevel = this;

        mAudioSource = this.GetComponent<AudioSource>();
        
        // Limpia las colecciones de Ladders y MovingPlatforms (antes de que se autoregistren desde sus métodos Start())
        ladders.Clear();
        movingPlatforms.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        timeReamaing -= Time.deltaTime;
        if (timeReamaing < 0)
            GameManager.Instance.player.dieArthurDie();
    }

    
    
    public void SpawnFXDeathFire(Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabDeathFire, pPosition, Quaternion.identity);
    }
    
    public void SpawnFXSplash(Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabSplash, pPosition, Quaternion.identity);
    }
    
    public void SpawnFXVanish(Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabVanish, pPosition, Quaternion.identity);
    }

    public void SpawnDragon(Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabDragon, pPosition + new Vector3(0f, 1.3f,0f), Quaternion.identity);
    }

    public void SpawnDragonShot(Vector3 pPosition, bool pLookLeft)
    {
        GameObject gameObject = GameObject.Instantiate(prefabDragonShot, pPosition, Quaternion.identity);
        gameObject.GetComponent<LookDirection>().LookLeft = pLookLeft;
    }
    
    public void SpawnFlyingGhostShot(Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabFlyingGhostShot, pPosition, Quaternion.identity);
        gameObject.GetComponent<LookDirection>().LookLeft = true;
    }

    public void SpawnPickup(ePickupType type, Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabPickup, pPosition, Quaternion.identity);
        gameObject.GetComponent<Pickup>().type = type;
        gameObject.transform.position = pPosition;
    }

    
    public void SpawnTrasureBox(ePickupType type, Vector3 pPosition)
    {
        GameObject gameObject = GameObject.Instantiate(prefabTrasureBox, pPosition, Quaternion.identity);
        gameObject.GetComponent<TreasureBox>().type = type;
        gameObject.transform.position = pPosition;
    }
    
    public string getRemainingTimeFormatted()
    {
        System.TimeSpan time = System.TimeSpan.FromSeconds(timeReamaing);
        return time.ToString(@"mm\:ss");
    }

    public void StopBackgroundMusic()
    {
        mAudioSource.Stop();
    }


}
