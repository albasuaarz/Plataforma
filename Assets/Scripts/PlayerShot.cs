using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShot : GameElement
{
    public eWeapon shotType = eWeapon.Spear;

    [Header("Sprites")] 
    public Sprite Dagger;
    public Sprite Spear;
    public Sprite Torch;
    public Sprite Axe;
    public Sprite Shield;

    protected override void Start()
    {
        base.Start();

        switch (shotType)
        {
            case eWeapon.Axe:
                mRender.sprite = Axe;
                speedX = 30;
                mRigidBody.gravityScale = 16;
                mRigidBody.AddForce(new Vector2(mLookDir.LookLeft ? -1000 : 1000, 1000));
                break;
            case eWeapon.Dagger:
                mRender.sprite = Dagger;
                speedX = 40;
                mRigidBody.gravityScale = 0;
                break;
            case eWeapon.Shield:
                mRender.sprite = Shield;
                speedX = 25;
                mRigidBody.gravityScale = 0;
                break;
            case eWeapon.Spear:
                mRender.sprite = Spear; 
                speedX = 25;
                mRigidBody.gravityScale = 0;
                break;
            case eWeapon.Torch:
                mRender.sprite = Torch;
                speedX = 20;
                mRigidBody.gravityScale = 16;
                mRigidBody.AddForce(new Vector2(mLookDir.LookLeft ? -1000 : 1000, 1000));
                break;
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        // Si la velocidad es constante... por que no fijarla una sola vez en el Start() ??
        if ((shotType == eWeapon.Dagger) || (shotType == eWeapon.Shield) || (shotType == eWeapon.Spear))
        {
            mRigidBody.linearVelocity = new Vector2(mLookDir.LookLeft ? -speedX : speedX, 0);    
        }
        
    }
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        GameElement element = col.collider.GetComponent<GameElement>();
        if (element != null)
        {
            element.HitByPlayerShot();
        }
        
        // Las lápidas no heredan de GameElement
        Grave grave = col.collider.GetComponent<Grave>();
        if (grave != null)
        {
            grave.HitByPlayerShot();
        }
        
        // Las TreasureBox no heredan de GameElement
        TreasureBox treasureBox = col.collider.GetComponent<TreasureBox>();
        if (treasureBox != null)
        {
            treasureBox.Destroy();
        }
        
        this.Destroy();
    }

    protected override void Destroy()
    {
        GameManager.Instance.player.DestroyShot(this);
        GameManager.Instance.currentLevel.SpawnFXVanish(transform.position + new Vector3(mLookDir.LookLeft? -1 : 1, 0, 0));
        
        // No se destruye con el método por defecto porque hay que actualizar la lista de disparos que gestiona el Player
        //base.Destroy();
    }
}
