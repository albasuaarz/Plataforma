using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlantShot : MonoBehaviour
{
    private Rigidbody2D mRigidBody;
    private SpriteRenderer mRender;

    public Vector2 direction;
    public float speed = 20f;

    void Awake()
    {
        mRigidBody = this.GetComponent<Rigidbody2D>();
        mRender = this.GetComponent<SpriteRenderer>();
    }
    
    // Update is called once per frame
    void Update()
    {
        mRigidBody.linearVelocity = direction * speed;

        if (!mRender.isVisible)
        {
            this.Destroy();
        }
    }

    private void Destroy()
    {
        GameObject.Destroy(this.gameObject);
    }
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByPlantShot();
            this.Destroy();
        }
    }

}
