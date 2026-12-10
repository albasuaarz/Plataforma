using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingGhost : GameElement
{
    private float timeInState = 0;
    private bool moving = true;
    private bool readyToShoot = true;


    protected override void Update()
    {
        base.Update();

        mLookDir.LookLeft = true;
        
        if (!mRender.isVisible)
            return;
        
        // gestión del movimiento
        timeInState += Time.deltaTime;
        if (timeInState > 2)
        {
            if (moving && readyToShoot)
            {
                moving = false;
            }
            else
            {
                moving = true;
                if (readyToShoot)
                {
                    SpawnShoot();
                    readyToShoot = false;
                }
            }

            timeInState = 0;
        }
        
        UpdateVelocity();
        UpdateAnimator();
    }

    private void SpawnShoot()
    {
        GameManager.Instance.currentLevel.SpawnFlyingGhostShot(transform.position + new Vector3(-1f, 0f, 0f));
    }

    private void UpdateAnimator()
    {
        if (!moving)
        {
            mAnimator.Play("FlyingGhostStandStill");
        }
        else
        {
            if (readyToShoot)
            {
                mAnimator.Play("FlyingGhostMovingWithArrow");
            }
            else
            {
                mAnimator.Play("FlyingGhostMovingNoArrow");
            }
        }
    }

    private void UpdateVelocity()
    {
        if (moving)
        {
            mRigidBody.linearVelocity = new Vector2(-speedX, 0f);
        }
        else
        {
            mRigidBody.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByFlyingGhost();
            Destroy();
        }
    }

    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXDeathFire(transform.position);
        base.Destroy();
    }
}
