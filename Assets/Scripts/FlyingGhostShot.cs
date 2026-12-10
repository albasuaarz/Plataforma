using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingGhostShot : GameElement
{
    protected override void Update()
    {
        base.Update();
        mRigidBody.linearVelocity = new Vector2((mLookDir.LookLeft ? -speedX : speedX), 0f);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        Player player = col.collider.GetComponent<Player>();
        if (player != null)
        {
            player.HitByGhostShot();
            Destroy();
        }
    }
}
