using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    public PlatformEffector2D climbDownEffector;
    public BoxCollider2D principalTrigger;
    public BoxCollider2D upTrigger;
    public BoxCollider2D downTrigger;
    
    // Start is called before the first frame update
    void Start()
    {
        // El autoregistro en la colección de Ladders del nivel debe hacerse en Start() (y no en Awake)
        // para garantizar que el Level ha limpiado correctamente la colección de Ladders
        if (!GameManager.Instance.currentLevel.ladders.Contains(this))
        {
            GameManager.Instance.currentLevel.ladders.Add(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
