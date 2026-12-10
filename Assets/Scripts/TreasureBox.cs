using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureBox : MonoBehaviour
{
    public ePickupType type = ePickupType.None;
    
    public void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnPickup(type, transform.position);
        GameObject.Destroy(this.gameObject);
    }
}
