using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Zombie : GameElement
{
    private BoxCollider2D mCollider;
    private float mTimeLiving;
    private float mGravityScaleOriginalValue;

    public eZombieState state = eZombieState.Appear;
    public float maxTimeLiving = 5;
    public AudioClip audioHit;
    public ePickupType pickupType = ePickupType.None;
    public SpriteRenderer pickupIcon;

    protected override void Awake()
    {
        base.Awake();
        mCollider = this.GetComponent<BoxCollider2D>();
    }

    protected override void Start()
    {
        base.Start();
        mTimeLiving = 0;
        mGravityScaleOriginalValue = mRigidBody.gravityScale;
        // Deshabilita que el Zombie pueda matar mientras sale de la tierra
        mCollider.enabled = false;

        pickupIcon.enabled = pickupType != ePickupType.None;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        // Update living time
        mTimeLiving += Time.deltaTime;
        if (mTimeLiving > maxTimeLiving)
        {
            state = eZombieState.Disappear;
        }

        // Update Animator
        //mAnimator.Play(state.ToString()); // sirve si solo hay que cambiar la animación
        switch (state)
        {
            case eZombieState.Appear:
                mAnimator.Play("Appear");
                mRigidBody.linearVelocity = Vector2.zero;
                mRigidBody.gravityScale = 0;
                break;
            case eZombieState.Walk:
                mAnimator.Play("Walk");
                mRigidBody.linearVelocity = new Vector2(mLookDir.LookLeft ? -speedX : speedX, mRigidBody.linearVelocity.y);
                mRigidBody.gravityScale = mGravityScaleOriginalValue;
                break;
            case eZombieState.Disappear:
                mAnimator.Play("Disappear");
                mRigidBody.linearVelocity = Vector2.zero;
                mRigidBody.gravityScale = 0;
                break;
            default:
                break;
        }
    }

    public void OnStartAnimationFinished()
    {
        state = eZombieState.Walk;
        mCollider.enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByZombie();
            this.Destroy();
        }
    }
    
    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXSplash(transform.position);
        AudioSource.PlayClipAtPoint(audioHit, transform.position, 0.5f);

        if (pickupType != ePickupType.None)
        {
            GameManager.Instance.currentLevel.SpawnTrasureBox(pickupType, transform.position);
        }
            
        base.Destroy();
    }
}
