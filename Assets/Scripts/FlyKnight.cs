using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyKnight : GameElement
{
    private float activationTime = float.MinValue;
    protected override void Update()
    {
        base.Update();
        
        // Siempre miran hacia la izquierda
        mLookDir.LookLeft = true;

        if (mRender.isVisible)
        {
            if (activationTime < 0)
            {
                activationTime = Time.time;
            }

            mRigidBody.linearVelocity = new Vector2((mLookDir.LookLeft ? -speedX : speedX),
                Mathf.Sin((Time.time - activationTime) * 2.5f) * 9f);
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
            player.HitByFlyKnight();
            Destroy();
        }
    }

    protected override void Destroy()
    {
        GameManager.Instance.currentLevel.SpawnFXDeathFire(transform.position);
        base.Destroy();
    }
}
