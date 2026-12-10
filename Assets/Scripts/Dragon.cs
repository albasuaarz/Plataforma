using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dragon : MonoBehaviour
{
    LookDirection mLookDir;

    private void Awake()
    {
        mLookDir = this.GetComponent<LookDirection>();
    }

    private void Start()
    {
        mLookDir.LookLeft = GameManager.Instance.DistanceToPlayerInX(transform) < 0;
    }

    public void SpawnDragonShot()
    {
        GameManager.Instance.currentLevel.SpawnDragonShot(transform.position, mLookDir.LookLeft);
    }
}
