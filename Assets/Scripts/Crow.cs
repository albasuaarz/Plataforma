using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Crow : GameElement
{
    private CircleCollider2D mCollider;
    private bool isFlying;
    private bool mDestroyWhenNotVisible;
    
    public double ActivationThreshold = 30;
    public AudioClip audioHit;
    

    protected override void Awake()
    {
        base.Awake();
        mCollider = this.GetComponent<CircleCollider2D>();
        // "Memoriza" el estado del flag asignado desde el Inspector 
        mDestroyWhenNotVisible = destroyWhenNotVisible;
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        mAnimator.Play("RavenIdle");
        // Si no se hace de aquí el SET del flag, se eliminarían todos los cuervos que comienzan
        // fuera de la visión de cámara inicial 
        destroyWhenNotVisible = false;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        if (isFlying)
        {
            mAnimator.Play("RavenFly");
            mRigidBody.linearVelocity = new Vector2(mLookDir.LookLeft ? -speedX : speedX, Mathf.Sin(Time.time) * 1.6f);
            destroyWhenNotVisible = mDestroyWhenNotVisible;
        }
        else
        {
            // La animación inicial solo se ejecuta una vez (así que la ponemos solo al inicio)
            //mAnimator.Play("RavenIdle");
            mRigidBody.linearVelocity = Vector2.zero;
            mLookDir.LookLeft = GameManager.Instance.DistanceToPlayerInX(transform) < 0;
            isFlying = Math.Abs(GameManager.Instance.DistanceToPlayerInX(transform)) < ActivationThreshold;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByCrow();
            this.Destroy();
        }
    }
    
    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXSplash(transform.position);
        AudioSource.PlayClipAtPoint(audioHit, transform.position, 0.5f);
        base.Destroy();
    }
}
