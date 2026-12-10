using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    private float mInitialPosX;
    private int direction = 1;

    [HideInInspector]
    public Rigidbody2D mRigidBody;
    public BoxCollider2D triggerDetector;
    public float speedX = 5f;
    public float rangeM = 5f;
    

    private void Awake()
    {
        mRigidBody = this.GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        mInitialPosX = transform.position.x;
        
        // El autoregistro en la colección de MovingPlatforms del nivel debe hacerse en Start() (y no en Awake)
        // para garantizar que el Level ha limpiado correctamente la colección de Ladders
        if (!GameManager.Instance.currentLevel.movingPlatforms.Contains(this))
        {
            GameManager.Instance.currentLevel.movingPlatforms.Add(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        mRigidBody.linearVelocity = new Vector2(direction * speedX, 0f);

        float dif = transform.position.x - mInitialPosX;
        if (dif > rangeM)
        {
            direction = -1;
        }
        if (dif < -rangeM)
        {
            direction = 1;
        }
    }

}
