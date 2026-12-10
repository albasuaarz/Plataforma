using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ZombieSpawnPoint : MonoBehaviour
{
    public GameObject prefabZombie;
    public float spawnPeriodSecs = 10;
    public float activationThresHoldM = 30;

    private float mTimeToNextSpawn;    

    private AudioSource mAudioSource;
    private void Awake()
    {
        mAudioSource = this.GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        mTimeToNextSpawn = spawnPeriodSecs;    
    }

    // Update is called once per frame
    void Update()
    {
        float distToPlayer = Mathf.Abs(GameManager.Instance.DistanceToPlayerInX(this.transform));
        if (distToPlayer < activationThresHoldM)
        {
            mTimeToNextSpawn -= Time.deltaTime;
            if (mTimeToNextSpawn <= 0)
            {
                SpawnZombie(distToPlayer < 10);
                mTimeToNextSpawn = spawnPeriodSecs + Random.Range(-5f, 1f);
            }
        }
    }

    private void SpawnZombie(bool pPlaySound)
    {
        GameObject gameObject = GameObject.Instantiate(prefabZombie, transform.position, Quaternion.identity);

        if (Random.Range(0, 100) <= 15)
        {
            gameObject.GetComponent<Zombie>().pickupType = (ePickupType)Random.Range(0, 6);
        }
        
        LookDirection lookDirection = gameObject.GetComponent<LookDirection>();
        lookDirection.LookLeft = GameManager.Instance.DistanceToPlayerInX(transform) < 0;

        if (pPlaySound)
        {
            mAudioSource.Play();
        }
    }
}
