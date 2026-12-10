using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant : GameElement
{
    public GameObject plantShotPrefab;
    public float shotsPeriodSecs = 4f;
    public AudioClip audioHit;
    
    private float mTimeToNextShot;
    
    protected override void Awake()
    {   base.Awake();
    }
    
    // Start is called before the first frame update
    protected override void Start()
    {
        mTimeToNextShot = shotsPeriodSecs;
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (mRender.isVisible)
        {
            mTimeToNextShot -= Time.deltaTime;
            if (mTimeToNextShot <= 0)
            {
                SpawnPlatShot();
                mTimeToNextShot = shotsPeriodSecs;
            }
        }
        base.Update();
    }

    private void SpawnPlatShot()
    {
        GameObject gameObject = GameObject.Instantiate(plantShotPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        PlantShot shot = gameObject.GetComponent<PlantShot>();
        shot.direction = (GameManager.Instance.player.transform.position + new Vector3(0, 1, 0) - transform.position).normalized;

    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByPlant();
            this.Destroy();
        }
    }

    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXDeathFire(transform.position);
        AudioSource.PlayClipAtPoint(audioHit, transform.position, 0.5f);
        base.Destroy();
    }
}
