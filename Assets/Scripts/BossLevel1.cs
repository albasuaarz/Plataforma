using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossLevel1 : GameElement
{
    public eBossLevel1State state = eBossLevel1State.StandStill;
    public float jumpForceNewtons = 1500f;
    public AudioClip audioDeath;
    public AudioClip audioHit;

    private float mTimeInState = 0;
    private float mInitialPosY = 0;

    protected override void Start()
    {
        base.Start();
        mInitialPosY = transform.position.y;
    }

    protected override void Update()
    {
        base.Update();

        if (!mRender.isVisible)
        {
            return;
        }

        UpdateState();
        UpdateAnimator();
        UpdateVelocity();
    }

    private void UpdateVelocity()
    {
        switch (state)
        {
            case eBossLevel1State.StandStill:
                mRigidBody.linearVelocity = Vector2.zero;
                break;
            case eBossLevel1State.Walk:
                mRigidBody.linearVelocity = new Vector2((mLookDir.LookLeft ? -speedX : speedX), 0f);
                break;
            case eBossLevel1State.Jump:
                mRigidBody.linearVelocity = new Vector2((mLookDir.LookLeft ? -speedX/2 : speedX/2), mRigidBody.linearVelocity.y);
                break;
        }
    }

    private void UpdateAnimator()
    {
        switch (state)
        {
            case eBossLevel1State.StandStill:
                mAnimator.Play("BossStandStill");
                break;
            case eBossLevel1State.Walk:
                mAnimator.Play("BossWalk");
                break;
            case eBossLevel1State.Jump:
                mAnimator.Play("BossJump");
                break;
        }
    }
    
    private void UpdateState()
    {
        mTimeInState += Time.deltaTime;

        if (mTimeInState > 1)
        {
            switch (state)
            {
                case eBossLevel1State.StandStill:
                    if (GameManager.Instance.flipCoin())
                    {
                        Walk();   
                    }
                    else
                    {
                        Jump();
                    }
                    break;
                case eBossLevel1State.Walk:
                    if (GameManager.Instance.flipCoin())
                    {
                        Stop();   
                    }
                    else
                    {
                        Jump();
                    }
                    break;
                case eBossLevel1State.Jump:
                    if (transform.position.y < mInitialPosY + 0.2)
                        Stop();
                    break;
            }
        }
    }

    private void Stop()
    {
        state = eBossLevel1State.StandStill;
        mTimeInState = 0;
    }

    private void Jump()
    {
        state = eBossLevel1State.Jump;
        mRigidBody.AddForce(new Vector2(0f, jumpForceNewtons));
        mTimeInState = 0;
    }

    private void Walk()
    {
        state = eBossLevel1State.Walk;
        mTimeInState = 0;
    }
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByBoss();
            this.Destroy();
        }
    }

    public override void HitByPlayerShot()
    {
        base.HitByPlayerShot();
        
        AudioSource.PlayClipAtPoint(audioHit, transform.position, 1f);
    }
    
    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXSplash(transform.position);
        GameManager.Instance.currentLevel.StopBackgroundMusic();
        AudioSource.PlayClipAtPoint(audioDeath, transform.position, 0.75f);
     
        base.Destroy();
    }
}
