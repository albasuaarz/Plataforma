using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Diablo : GameElement
{
    public float speedY = 8f;
    public eDiabloState state = eDiabloState.StandStill;
    public int stateChangePeriod = 2;

    public float activationThreshold = 10;
    public bool activated;
    
    private Vector2 mDirection = Vector2.right;
    private float mTimeInState = 0;
    private float mTimeInCurDirection = 0;
    private float mInitialPosY;
    
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        mInitialPosY = transform.position.y;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (Mathf.Abs(GameManager.Instance.DistanceToPlayerInX(transform)) < activationThreshold)
        {
            activated = true;
        }

        UpdateState();
        UpdateAnimator();
        UpdateDirection();
        UpdateVelocity();
        UpdateGraphics();
    }

    private void UpdateState()
    {
        mTimeInState += Time.deltaTime;

        if (!activated)
        {
            state = eDiabloState.StandStill;
            return;
        }

        switch (state)
        {
            case eDiabloState.StandStill:
                if (mTimeInState > stateChangePeriod)
                {
                    state = GameManager.Instance.flipCoin() ? eDiabloState.Flying : eDiabloState.Walking;
                    mTimeInState = 0;
                }
                break;
            case eDiabloState.Flying:
                if ((mTimeInState > stateChangePeriod) && (transform.position.y < mInitialPosY + 0.5f))
                {
                    state = GameManager.Instance.flipCoin() ? eDiabloState.Walking : eDiabloState.StandStill;
                    mTimeInState = 0;
                }
                break;
            case eDiabloState.Walking:
                if (mTimeInState > stateChangePeriod)
                {
                    state = GameManager.Instance.flipCoin() ? eDiabloState.Flying : eDiabloState.StandStill;
                    mTimeInState = 0;
                }
                break;
        }
    }

    private void UpdateAnimator()
    {
        switch (state)
        {
            case eDiabloState.StandStill:
                mAnimator.Play("DiabloStand");
                break;
            case eDiabloState.Flying:
                mAnimator.Play("DiabloFly");
                break;
            case eDiabloState.Walking:
                mAnimator.Play("DiabloWalk");
                break;
        }
    }

    private void UpdateGraphics()
    {
        // Siempre mira al Player
        //mLookDir.LookLeft = GameManager.Instance.DistanceToPlayerInX(transform) < 0;
    }

    private void UpdateVelocity()
    {
        switch (state)
        {
            case eDiabloState.StandStill:
                mRigidBody.linearVelocity = Vector2.zero;
                transform.position = new Vector3(transform.position.x, mInitialPosY, transform.position.z);
                break;
            case eDiabloState.Flying:
                mRigidBody.linearVelocity = mDirection * speedY;
                break;
            case eDiabloState.Walking:
                mRigidBody.linearVelocity = mDirection * speedX;
                transform.position = new Vector3(transform.position.x, mInitialPosY, transform.position.z);
                break;
        }
    }

    private void UpdateDirection()
    {
        mTimeInCurDirection += Time.deltaTime;
        Vector2 dirToPlayer = mLookDir.LookLeft ? Vector2.left : Vector2.right;
        
        switch (state)
        {
            case eDiabloState.StandStill:
                mDirection = Vector2.zero;
                break;
            case eDiabloState.Flying:
                if (mTimeInCurDirection < 1)
                {
                    // Inicio del ciclo -> hacia arriba
                    mDirection = Vector2.up;
                }
                else if (mTimeInState < 3)
                {
                    if (mTimeInCurDirection >= 1)
                    {
                        // Mitad del ciclo -> aleatorio cada segundo
                        mDirection = GameManager.Instance.flipCoin() ? dirToPlayer : Vector2.zero;
                        mTimeInCurDirection = 0;
                    }
                }
                else
                {
                    // Final del ciclo -> hacia abajo
                    mDirection = Vector2.down;
                }
                break;
            case eDiabloState.Walking:
                if (mTimeInCurDirection >= 1)
                {
                    mDirection = GameManager.Instance.flipCoin() ? dirToPlayer : Vector2.zero;
                    mTimeInCurDirection = 0;
                }
                break;
        }
    }

    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXDeathFire(transform.position);
        base.Destroy();
    }

}
